using I2.Loc;
using UnityEngine;

public class NpcMercenary01 : RGPetController
{
	private bool dead;

	private Transform hand_tf;

	[HideInInspector]
	public PetHand hand;

	[HideInInspector]
	public float fixed_angle;

	public float atk_range = 2f;

	public string talk_get_mercenary = "Yes,my Lord";

	public string[] talk_fire;

	public string[] talk_finish;

	public string talk_dead = "TAT";

	private SpriteRenderer shadow_lock;

	private void Awake()
	{
		hand_tf = base.transform.Find("img/h1");
		hand = hand_tf.GetComponent<PetHand>();
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
		shadow_lock = base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>();
	}

	private void Start()
	{
		if (RGGameProcess.GetInstance().buff_master_pet)
		{
			role_attribute.max_hp += 30;
			role_attribute.hp = role_attribute.max_hp;
		}
		AddDelegate();
		if (awake)
		{
			Scout();
			base.transform.GetComponent<Rigidbody2D>().isKinematic = false;
		}
	}

	private void FixedUpdate()
	{
		if (awake)
		{
			if (inertial_vel > 1f)
			{
				rigibody.velocity = force_direction.normalized * inertial_vel;
				inertial_vel *= friction;
			}
			else if (dead)
			{
				awake = false;
				rigibody.velocity = new Vector2(0f, 0f);
				base.transform.Find("collider").GetComponent<CircleCollider2D>().enabled = false;
			}
			else
			{
				rigibody.velocity = move_direction.normalized * role_attribute.speed * (1f + role_attribute.speed_rate);
			}
			if (Vector3.Distance(base.transform.position, master_tf.position) > 20f)
			{
				base.transform.position = master_tf.position;
			}
			else if (Vector3.Distance(base.transform.position, master_tf.position) < 2f)
			{
				move_direction = Vector2.zero;
				anim.SetBool("run", false);
			}
			FixedRotation();
			if (can_atk && has_target && Vector2.Distance(target_obj.position, base.transform.position) < atk_range)
			{
				ShootReflection();
			}
		}
	}

	public override void Scout()
	{
		has_target = false;
		target_obj = master_tf;
		if (state == 1)
		{
			RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 12f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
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
		}
		RunReflection();
	}

	private void RunReflection()
	{
		if (has_target)
		{
			if (Random.Range(0, 10) < 8)
			{
				float num = Vector2.Distance(target_obj.position, base.transform.position);
				move_direction = ((Vector2)target_obj.position - (Vector2)base.transform.position).normalized;
				if (num < 2f && has_target && Random.Range(0, 10) < 3)
				{
					move_direction = -move_direction;
				}
				anim.SetBool("run", true);
			}
			else
			{
				move_direction = new Vector2(0f, 0f);
			}
		}
		else if (Random.Range(0, 10) < 8 && Vector3.Distance(base.transform.position, target_obj.position) > 2f)
		{
			move_direction = ((Vector2)target_obj.position - (Vector2)base.transform.position).normalized;
			anim.SetBool("run", true);
		}
		else
		{
			move_direction = new Vector2(0f, 0f);
		}
		Invoke("EndCycle", scout_rate);
	}

	private void ShootReflection()
	{
		int num = Random.Range(0, 10);
		if (num < 8 && can_atk)
		{
			can_atk = false;
			hand.SetAttackTrigger();
			Invoke("TurnToCanAtk", atk_cd);
		}
		EndCycle();
	}

	private void EndCycle()
	{
		CancelInvoke("EndCycle");
		move_direction = Vector2.zero;
		anim.SetBool("run", false);
		Scout();
	}

	private void FixedRotation()
	{
		Vector2 vector = new Vector2(0f, 0f);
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

	public override void GetHurt(int damage)
	{
		if (!dead)
		{
			RGGameManager.GetInstance().ShowTextHurt(base.transform, damage, 2f, base.gameObject.name);
			role_attribute.hp -= damage;
			body_render.material.EnableKeyword("HIT_ON");
			if (role_attribute.hp <= 0)
			{
				role_attribute.hp = 0;
				Dead();
			}
			else
			{
				StartHitTrigger(0.5f);
			}
			Invoke("HitBack", 0.05f);
		}
	}

	public void Dead()
	{
		anim.SetTrigger("dead");
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		dead = true;
		CancelInvoke();
		base.transform.Find("img/body").GetComponent<SpriteRenderer>().sortingOrder = 0;
		shadow_lock.enabled = false;
		RGGameProcess.GetInstance().mercenary = "null";
		RGGameManager.GetInstance().ShowTextTalk(base.transform, talk_dead, 2.5f, 1f);
	}

	public void GetMercenary()
	{
		awake = true;
		Scout();
		base.transform.GetComponent<Rigidbody2D>().isKinematic = false;
		Invoke("TalkGetMercenary", 1f);
		RGGameProcess.GetInstance().mercenary = base.gameObject.name;
	}

	private void TalkGetMercenary()
	{
		RGGameManager.GetInstance().ShowTextTalk(base.transform, ScriptLocalization.Get(talk_get_mercenary), 2.5f, 2f);
	}

	public void GetFree()
	{
		RGGameProcess.GetInstance().mercenary = "null";
	}

	public override void OnGameStateChange(int game_state)
	{
		if (!awake)
		{
			return;
		}
		switch (game_state)
		{
		case 1:
			state = 1;
			base.transform.position = master_tf.position;
			role_attribute.speed_rate -= 0.5f;
			if (Random.Range(0, 100) < 30)
			{
				RGGameManager.GetInstance().ShowTextTalk(base.transform, ScriptLocalization.Get(talk_fire[Random.Range(0, talk_fire.Length)]), 2.5f, 2f);
			}
			break;
		case 2:
			state = 0;
			role_attribute.speed_rate += 0.5f;
			if (Random.Range(0, 100) < 30)
			{
				RGGameManager.GetInstance().ShowTextTalk(base.transform, ScriptLocalization.Get(talk_finish[Random.Range(0, talk_finish.Length)]), 2.5f, 2f);
			}
			break;
		}
	}
}
