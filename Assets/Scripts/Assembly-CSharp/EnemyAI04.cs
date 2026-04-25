using UnityEngine;

public class EnemyAI04 : RGEController
{
	public int damage = 3;

	private bool can_hit = true;

	public bool dead_event;

	public float later_time = 1.5f;

	public GameObject dead_obj;

	public GameObject hit_object;

	private void Awake()
	{
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
		shadow_lock = base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>();
	}

	private void Start()
	{
		the_maker = base.transform.parent.parent.GetComponent<EnemyMaker>();
		AddDelegate();
		if (the_maker.the_room.process == 1)
		{
			awake = true;
		}
		if (awake)
		{
			FixedRotation();
			Scout();
		}
	}

	private void Update()
	{
		if (!dead)
		{
			seach_time += Time.deltaTime;
			if (seach_time >= 0.05f)
			{
				FixedRotation();
				seach_time = 0f;
			}
		}
	}

	private void FixedUpdate()
	{
		if (awake)
		{
			if (inertial_vel > 1f)
			{
				rigibody.velocity = move_direction.normalized * role_attribute.speed * (1f + role_attribute.speed_rate) + force_direction.normalized * inertial_vel;
				inertial_vel *= friction;
			}
			else if (dead)
			{
				awake = false;
				rigibody.velocity = new Vector2(0f, 0f);
				base.transform.Find("collider").GetComponent<CircleCollider2D>().enabled = false;
				base.enabled = false;
			}
			else
			{
				rigibody.velocity = move_direction.normalized * role_attribute.speed * (1f + role_attribute.speed_rate);
			}
		}
	}

	public override void Scout()
	{
		has_target = false;
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 20f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_P"));
		if (array.Length > 0)
		{
			min_distance = 100f;
			for (int i = 0; i < array.Length; i++)
			{
				float num = Vector2.Distance(array[i].transform.position, base.transform.position);
				Vector2 vector = base.transform.position;
				Vector2 vector2 = array[i].transform.position;
				vector.y += 0.5f;
				vector2.y += 0.5f;
				if (num < min_distance)
				{
					min_distance = num;
					target_obj = array[i].transform;
					has_target = true;
				}
			}
		}
		if (Random.Range(0, 10) < ai_level)
		{
			move_direction = new Vector2(0f, 0f);
			float time = Random.Range(0.5f * scout_rate, scout_rate);
			Invoke("EndCycle", time);
		}
		else
		{
			RunReflection();
		}
	}

	private void RunReflection()
	{
		if (has_target)
		{
			target_point = target_obj.position;
			int num = Random.Range(0, 10);
			move_direction = (target_point - (Vector2)base.transform.position).normalized;
			if (num < 2)
			{
				if (num > 0)
				{
					move_direction = new Vector2(0f - move_direction.y, move_direction.x);
				}
				else
				{
					move_direction = new Vector2(move_direction.y, 0f - move_direction.x);
				}
			}
			anim.SetBool("run", true);
			CreateSmoke();
			float time = Random.Range(0.5f * scout_rate, scout_rate);
			Invoke("EndCycle", time);
		}
		else
		{
			float x = Random.Range(-1f, 1f);
			float y = Random.Range(-1f, 1f);
			move_direction = new Vector2(x, y).normalized;
			anim.SetBool("run", true);
			CreateSmoke();
			float time2 = Random.Range(0.5f * scout_rate, scout_rate);
			Invoke("EndCycle", time2);
		}
	}

	private void FixedRotation()
	{
		Vector2 vector = new Vector2(0f, 0f);
		vector = ((!has_target) ? (target_point - (Vector2)base.transform.position) : ((Vector2)target_obj.position - (Vector2)base.transform.position));
		if ((vector.x > 0f && facing == -1) || (vector.x < 0f && facing == 1))
		{
			facing *= -1;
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
	}

	public override void ChildDead()
	{
		if (dead_event)
		{
			Invoke("DeadEvent", later_time);
		}
	}

	private void DeadEvent()
	{
		GameObject gameObject = Object.Instantiate(dead_obj);
		gameObject.transform.position = base.transform.position;
		gameObject.GetComponent<OffensiveInterface>().SetSourceObject(base.gameObject);
	}

	public override void OnGameStateChange(int game_state)
	{
		switch (game_state)
		{
		case 1:
			if (the_maker.the_room.process == 1)
			{
				awake = true;
				FixedRotation();
				Scout();
			}
			break;
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		if (other.gameObject.tag.Equals("Body_P") && can_hit)
		{
			other.gameObject.GetComponent<RGController>().GetHurt(damage, base.gameObject);
			other.gameObject.GetComponent<RGController>().GetForce(move_direction, damage * 3);
			flag = true;
		}
		else if (other.gameObject.tag.Equals("Pet") && can_hit)
		{
			other.gameObject.GetComponent<RGPetController>().GetHurt(damage);
			other.gameObject.GetComponent<RGPetController>().GetForce(move_direction, damage * 3);
			flag = true;
		}
		if (can_hit && flag)
		{
			GameObject gameObject = Object.Instantiate(hit_object);
			gameObject.transform.position = other.transform.position;
			can_hit = false;
			Invoke("TurnCanHit", 1.5f);
		}
	}

	private void TurnCanHit()
	{
		can_hit = true;
	}
}
