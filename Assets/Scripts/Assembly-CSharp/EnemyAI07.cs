using UnityEngine;

public class EnemyAI07 : RGEController
{
	public bool need_tap = true;

	private bool in_atk1;

	public GameObject bullet01;

	public AudioClip atk1_cilp;

	public AudioClip atk2_clip;

	private Transform point_1;

	private void Awake()
	{
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		hand_tf = base.transform.Find("img/h1");
		hand = hand_tf.GetComponent<RGEHand>();
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
		shadow_lock = base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>();
		point_1 = base.transform.Find("img/h1/weapon/point_1");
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
			int num = Random.Range(5, 10);
			int num2 = Random.Range(0, 10);
			float num3 = Vector2.Distance(target_point, base.transform.position);
			move_direction = (target_point - (Vector2)base.transform.position).normalized;
			if (num2 > 5)
			{
				if (num2 < 8)
				{
					move_direction = new Vector2(0f - move_direction.y, move_direction.x);
				}
				else
				{
					move_direction = new Vector2(move_direction.y, 0f - move_direction.x);
				}
			}
			else if ((float)num > num3)
			{
				move_direction = -move_direction;
			}
			anim.SetBool("run", true);
			CreateSmoke();
			if (Random.Range(0, 10) < 8 && can_shoot)
			{
				ShootReflection();
			}
			else
			{
				Invoke("EndCycle", Random.Range(0.5f * scout_rate, scout_rate));
			}
		}
		else
		{
			move_direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
			anim.SetBool("run", true);
			CreateSmoke();
			Invoke("EndCycle", Random.Range(0.5f * scout_rate, scout_rate));
		}
	}

	public override void GetHurt(int damage, GameObject source_object)
	{
		if (awake && !dead && !in_atk1)
		{
			role_attribute.hp -= damage;
			RGGameManager.GetInstance().ShowTextHurt(base.transform, damage, 2f, base.gameObject.name);
			if (source_object != null && source_object.GetComponent<RGController>() != null)
			{
				source_object.GetComponent<RGController>().HurtSomeOne();
			}
			if (role_attribute.hp <= 0)
			{
				role_attribute.hp = 0;
				friction = 0.95f;
				Dead(source_object);
			}
			body_render.material = Resources.Load("Material/character_hit") as Material;
			Invoke("HitBack", 0.05f);
		}
	}

	private void ShootReflection()
	{
		int num = Random.Range(0, 100);
		can_shoot = false;
		Invoke("TurnCanShoot", shoot_cd);
		if (num < 30)
		{
			anim.SetTrigger("atk_1");
		}
		else if (num < 70)
		{
			anim.SetTrigger("atk_2");
		}
		else
		{
			anim.SetTrigger("atk_3");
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
		if (weapon_lock_target)
		{
			hand_tf.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
		}
	}

	public override void OnGameStateChange(int game_state)
	{
		switch (game_state)
		{
		case 1:
			if (the_maker.the_room.process == 1)
			{
				awake = true;
				Scout();
			}
			break;
		}
	}

	private void Atk1()
	{
		in_atk1 = true;
		move_direction = Vector2.zero;
	}

	private void EndAtk1()
	{
		in_atk1 = false;
		EndCycle();
	}

	private void Atk2()
	{
		in_atk1 = true;
		Vector2 normalized = (target_point - (Vector2)base.transform.position).normalized;
		rigibody.velocity = Vector2.zero;
		GetForce(normalized, 16f);
		friction = 1f;
		RGMusicManager.GetInstance().PlayEffect(atk1_cilp);
	}

	private void EndAtk2()
	{
		in_atk1 = false;
		friction = 0.6f;
		EndCycle();
	}

	private void Atk3()
	{
		for (int i = -9; i < 9; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet01);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 3, 10f, false, 3f);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = point_1.position;
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, i * 20);
		}
		RGMusicManager.GetInstance().PlayEffect(atk2_clip);
		EndCycle();
	}
}
