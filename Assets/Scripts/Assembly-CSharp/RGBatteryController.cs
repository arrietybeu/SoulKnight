using UnityEngine;

public class RGBatteryController : RGPetController
{
	private bool dead;

	public bool intensify;

	public GameObject missile;

	private Transform hand_tf;

	[HideInInspector]
	public PetHand hand;

	[HideInInspector]
	public float fixed_angle;

	public float shoot_time = 2f;

	private SpriteRenderer shadow_lock;

	private bool shooting;

	public AudioClip audio_clip;

	private void Awake()
	{
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		hand_tf = base.transform.Find("img/h1");
		hand = hand_tf.GetComponent<PetHand>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
		shadow_lock = base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>();
	}

	private void Start()
	{
		AddDelegate();
		Invoke("Dead", 10f);
		if (awake)
		{
			Scout();
		}
	}

	private void FixedUpdate()
	{
		if (awake && !dead)
		{
			FixedRotation();
		}
	}

	public override void Scout()
	{
		has_target = false;
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 20f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
		if (array.Length > 0)
		{
			min_distance = 100f;
			for (int i = 0; i < array.Length; i++)
			{
				float num = Vector2.Distance(array[i].transform.position, base.transform.position);
				Vector2 end = base.transform.position;
				Vector2 start = array[i].transform.position;
				end.y += 0.5f;
				start.y += 0.5f;
				if (num < min_distance && !Physics2D.Linecast(start, end, 1 << LayerMask.NameToLayer("Wall")))
				{
					min_distance = num;
					target_obj = array[i].transform;
					has_target = true;
				}
			}
		}
		RunReflection();
	}

	private void RunReflection()
	{
		if (has_target && can_atk)
		{
			ShootReflection();
		}
		Invoke("EndCycle", scout_rate);
	}

	private void ShootReflection()
	{
		if (can_atk && !shooting)
		{
			can_atk = false;
			shooting = true;
			rigibody.velocity = Vector2.zero;
			hand.SetAttack(true);
			Invoke("StopShooting", shoot_time);
			if (intensify)
			{
				CreateRocket();
			}
		}
		EndCycle();
	}

	private void StopShooting()
	{
		CancelInvoke("StopShooting");
		shooting = false;
		hand.SetAttack(false);
		Invoke("TurnToCanAtk", atk_cd);
	}

	private void CreateRocket()
	{
		if (has_target)
		{
			GameObject gameObject = Object.Instantiate(missile);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(master_tf.gameObject, 4, 12f, false, 0f);
			gameObject.transform.parent = MapManager.GetInstance().room_tf;
			gameObject.transform.position = hand_tf.position;
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			if (facing > 0)
			{
				gameObject.transform.localEulerAngles = new Vector3(0f, 0f, hand_tf.eulerAngles.z);
			}
			else
			{
				gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 180f - hand_tf.eulerAngles.z);
			}
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
		}
		if (shooting)
		{
			Invoke("CreateRocket", 0.8f);
		}
	}

	private void EndCycle()
	{
		move_direction = Vector2.zero;
		Scout();
	}

	public override void GetHurt(int damage)
	{
		if (!dead)
		{
			RGGameManager.GetInstance().ShowTextHurt(base.transform, damage, 2f, base.gameObject.name);
			role_attribute.hp -= damage;
			body_render.material.EnableKeyword("HIT_ON");
			anim.SetTrigger("hit");
			if (role_attribute.hp <= 0)
			{
				role_attribute.hp = 0;
				Dead();
			}
			else
			{
				StartHitTrigger(0.5f);
			}
		}
	}

	public void Dead()
	{
		anim.SetTrigger("dead");
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		dead = true;
		CancelInvoke();
		base.transform.Find("img/body").GetComponent<SpriteRenderer>().sortingOrder = 0;
		master_tf.GetComponent<RGController>().RoleSkillEnd();
		shadow_lock.enabled = false;
	}

	private void FixedRotation()
	{
		Vector2 vector = new Vector2(0f, 0f);
		if (!has_target)
		{
			return;
		}
		vector = (Vector2)target_obj.position - (Vector2)base.transform.position;
		if ((vector.x > 0f && facing == -1) || (vector.x < 0f && facing == 1))
		{
			facing *= -1;
			hand.SetWeaponFacing(facing);
			Vector3 eulerAngles = base.transform.eulerAngles;
			if (facing < 0)
			{
				eulerAngles.y = 180f;
			}
			else
			{
				eulerAngles.y = 0f;
			}
			base.transform.eulerAngles = eulerAngles;
		}
		fixed_angle = Vector2.Angle(vector, new Vector2(facing, 0f));
		if (vector.y < 0f)
		{
			fixed_angle = 0f - fixed_angle;
		}
		hand_tf.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
	}
}
