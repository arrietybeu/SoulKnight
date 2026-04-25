using UnityEngine;

public class RGPetController : MonoBehaviour
{
	public bool awake = true;

	public int state;

	public int damage = 2;

	protected float inertial_vel;

	protected Vector2 force_direction;

	public float friction = 0.9f;

	protected int facing = 1;

	[HideInInspector]
	public Animator anim;

	protected Rigidbody2D rigibody;

	protected SpriteRenderer body_render;

	[HideInInspector]
	public RoleAttribute role_attribute;

	protected Vector2 move_direction = new Vector2(0f, 0f);

	[HideInInspector]
	public bool has_target;

	protected Transform target_obj;

	protected float min_distance = 100f;

	private bool replying1;

	private bool replying2;

	private float reply_time1 = 4f;

	private float reply_time2 = 2f;

	private float this_reply_time;

	public float scout_rate = 1f;

	public float atk_cd = 2f;

	protected bool can_atk = true;

	[HideInInspector]
	public Transform master_tf;

	private void Awake()
	{
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
	}

	private void Start()
	{
		if (RGGameProcess.GetInstance().buff_master_pet)
		{
			reply_time1 = 2f;
			reply_time2 = 1f;
			damage += 3;
			role_attribute.max_hp += 10;
		}
		int num = PlayerPrefs.GetInt("furniture_pet_food_level", 0);
		role_attribute.max_hp += ((num <= 3) ? num : 3) * 3;
		damage += ((num - 3 > 0) ? (num - 3) : 0);
		role_attribute.hp = role_attribute.max_hp;
		anim.SetInteger("index", RGGameProcess.GetInstance().pet_index);
		AddDelegate();
		if (awake)
		{
			Scout();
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
		}
		if (!replying1)
		{
			return;
		}
		this_reply_time += Time.deltaTime;
		if (!replying2)
		{
			if (this_reply_time >= reply_time1)
			{
				replying2 = true;
				this_reply_time = 0f;
			}
		}
		else if (this_reply_time >= reply_time2)
		{
			role_attribute.hp++;
			this_reply_time = 0f;
			if (role_attribute.hp == role_attribute.max_hp)
			{
				replying1 = false;
				base.gameObject.GetComponent<BoxCollider2D>().enabled = true;
				state = 1;
			}
		}
	}

	public virtual void Scout()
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
		FixedRotation();
		RunReflection();
	}

	private void RunReflection()
	{
		if (has_target)
		{
			if (Vector3.Distance(base.transform.position, target_obj.position) > 1f)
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
			else if (Random.Range(0, 10) < 5 && can_atk)
			{
				anim.SetTrigger("atk");
				can_atk = false;
				Invoke("TurnToCanAtk", atk_cd);
				target_obj.GetComponent<RGEController>().GetHurt(damage, master_tf.gameObject);
				target_obj.GetComponent<RGEController>().GetForce(rigibody.velocity, damage * 3);
			}
		}
		else
		{
			int num2 = Random.Range(0, 10);
			if (num2 < 8 && Vector3.Distance(base.transform.position, target_obj.position) > 2f)
			{
				move_direction = ((Vector2)target_obj.position - (Vector2)base.transform.position).normalized;
				anim.SetBool("run", true);
			}
			else
			{
				move_direction = new Vector2(0f, 0f);
			}
		}
		Invoke("EndCycle", scout_rate);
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
		Vector2 vector = (Vector2)target_obj.position - (Vector2)base.transform.position;
		if ((vector.x > 0f && facing == -1) || (vector.x < 0f && facing == 1))
		{
			facing *= -1;
			base.transform.localScale = new Vector3(facing, 1f, 1f);
		}
	}

	public void TurnToCanAtk()
	{
		can_atk = true;
	}

	public virtual void GetHurt(int damage)
	{
		RGGameManager.GetInstance().ShowTextHurt(base.transform, damage, 2f, base.gameObject.name);
		replying1 = true;
		replying2 = false;
		this_reply_time = 0f;
		role_attribute.hp -= damage;
		body_render.material.EnableKeyword("HIT_ON");
		Invoke("HitBack", 0.05f);
		if (role_attribute.hp <= 1)
		{
			role_attribute.hp = 1;
			Escape();
		}
		else
		{
			StartHitTrigger(0.5f);
		}
	}

	public virtual void StartHitTrigger(float time)
	{
		CancelInvoke("EndHitTrigger");
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		Invoke("EndHitTrigger", time);
	}

	public virtual void EndHitTrigger()
	{
		base.transform.GetComponent<BoxCollider2D>().enabled = true;
	}

	private void Escape()
	{
		state = 0;
		base.gameObject.GetComponent<BoxCollider2D>().enabled = false;
	}

	public void GetForce(Vector2 value1, float value2)
	{
		force_direction = value1;
		inertial_vel = value2;
	}

	public void AddDelegate()
	{
		RGGameManager.GetInstance().GSDelegate += OnGameStateChange;
	}

	public void RemoveDelegate()
	{
		RGGameManager.GetInstance().GSDelegate -= OnGameStateChange;
	}

	public virtual void OnGameStateChange(int game_state)
	{
		switch (game_state)
		{
		case 1:
			if (!replying1)
			{
				state = 1;
			}
			break;
		case 2:
			state = 0;
			break;
		}
	}

	public void TurnTo(Vector2 normal)
	{
		move_direction = Vector2.Reflect(move_direction, normal);
	}

	public void HitBack()
	{
		body_render.material.DisableKeyword("HIT_ON");
	}

	public void GetGray()
	{
		body_render.material.EnableKeyword("GRAY_ON");
	}

	public void GrayBack()
	{
		body_render.material.DisableKeyword("GRAY_ON");
	}

	public void SetMaster(Transform master)
	{
		master_tf = master;
	}
}
