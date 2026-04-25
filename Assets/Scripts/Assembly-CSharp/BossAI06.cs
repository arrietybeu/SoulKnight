using UnityEngine;

public class BossAI06 : RGEController
{
	public Sprite boss_img;

	public string boss_name = string.Empty;

	public Color bg_color;

	public AudioClip bgm_clip;

	public GameObject boss_info_obj;

	[HideInInspector]
	public BossInfo boss_info;

	private bool angry;

	private BossAI06Child[] ball_childs;

	public AudioClip[] boss_clip;

	public GameObject ball_obj;

	public GameObject bullet01;

	public GameObject bullet02;

	public GameObject bullet03;

	public Sprite angry_body;

	public Sprite angry_circle;

	public Sprite angry_child1;

	public Sprite angry_child2;

	public Sprite body_dead;

	private Transform ball_group;

	private int atk2_value;

	private float atk2_invoke_time = 0.1f;

	private bool child_infree;

	private bool atk2_shooting;

	private bool atk3_shooting;

	private bool ball_group_rotation;

	private void Awake()
	{
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		hand_tf = base.transform.Find("img/h1");
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
		shadow_lock = base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>();
		ball_group = base.transform.Find("img/ball_group");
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
		GameObject gameObject = Object.Instantiate(boss_info_obj);
		gameObject.name = "boss_info";
		gameObject.transform.SetParent(GameObject.Find("/Canvas").transform);
		gameObject.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		boss_info = gameObject.GetComponent<BossInfo>();
		boss_info.SetUpBossInfo(boss_img, boss_name, bg_color, bgm_clip);
		ball_childs = new BossAI06Child[ball_group.childCount];
		for (int i = 0; i < ball_group.childCount; i++)
		{
			GameObject gameObject2 = Object.Instantiate(ball_obj);
			gameObject2.name = "C" + (i + 1);
			gameObject2.transform.parent = ball_group.GetChild(i);
			gameObject2.transform.localPosition = Vector3.zero;
			ball_childs[i] = gameObject2.GetComponent<BossAI06Child>();
			ball_childs[i].SetParentPoint(ball_group.GetChild(i), this);
		}
	}

	private void FixedUpdate()
	{
		if (awake)
		{
			if (dead)
			{
				awake = false;
				rigibody.velocity = new Vector2(0f, 0f);
				base.transform.Find("collider").GetComponent<CircleCollider2D>().enabled = false;
			}
			else
			{
				rigibody.velocity = move_direction.normalized * role_attribute.speed * (1f + role_attribute.speed_rate);
			}
			if (!dead)
			{
				FixedRotation();
			}
			if (!dead && ball_group_rotation)
			{
				Vector3 eulerAngles = ball_group.eulerAngles;
				eulerAngles.z += 3f;
				ball_group.eulerAngles = eulerAngles;
			}
		}
	}

	public override void Scout()
	{
		if (dizzy)
		{
			return;
		}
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
			float time = Random.Range(0.5f * scout_rate, scout_rate);
			Invoke("ShootReflection", time);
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

	private void ShootReflection()
	{
		if (can_shoot)
		{
			int num = Random.Range(0, 100);
			can_shoot = false;
			if (num < 30)
			{
				StartAtk01();
			}
			else if (num < 70)
			{
				if (child_infree)
				{
					StartAtk01();
				}
				else
				{
					StartAtk02();
				}
			}
			else
			{
				StartAtk03();
			}
		}
		else
		{
			EndCycle();
		}
	}

	private void FixedRotation()
	{
		Vector2 vector = new Vector2(0f, 0f);
		vector = ((!has_target) ? (target_point - (Vector2)base.transform.position) : ((Vector2)target_obj.position - (Vector2)base.transform.position));
		if (vector.x > 0f && facing == -1)
		{
			facing = 1;
		}
		else if (vector.x < 0f && facing == 1)
		{
			facing = -1;
		}
		if (!atk2_shooting)
		{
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

	public override void GetHurt(int damage, GameObject source_object)
	{
		if (awake && !dead)
		{
			role_attribute.hp -= damage;
			if (1f * (float)role_attribute.hp / (float)role_attribute.max_hp < 0.5f && !angry)
			{
				BossAngry();
			}
			if (role_attribute.hp <= 0)
			{
				role_attribute.hp = 0;
				body_render.sprite = body_dead;
				friction = 0.95f;
				Dead(source_object);
			}
			body_render.material = Resources.Load("Material/character_hit") as Material;
			Invoke("HitBack", 0.05f);
			RGGameManager.GetInstance().ShowTextHurt(base.transform, damage, 3f, base.gameObject.name);
			if (source_object != null && source_object.GetComponent<RGController>() != null)
			{
				source_object.GetComponent<RGController>().HurtSomeOne();
			}
			boss_info.UpDateBossHp(role_attribute.hp, role_attribute.max_hp);
		}
	}

	public override void ChildDead()
	{
		Invoke("CreateTransferGate", 2f);
		RGMusicManager.GetInstance().StopBgm();
		Object.Destroy(ball_group.gameObject);
		for (int i = 1; i <= 5; i++)
		{
			if (RGGameManager.GetInstance().temp_objects_parent.Find("C" + i) != null)
			{
				Object.Destroy(RGGameManager.GetInstance().temp_objects_parent.Find("C" + i).gameObject);
			}
		}
	}

	public void CreateTransferGate()
	{
		boss_info.HideHpBar();
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().transfer_gate);
		gameObject.transform.parent = base.transform.parent;
		gameObject.transform.localPosition = new Vector3(20f, 20f, 0f);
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

	private void StartAtk01()
	{
		move_direction = Vector2.zero;
		anim.SetBool("run", false);
		int num = Random.Range(0, 3);
		RGMusicManager.GetInstance().PlayEffect(boss_clip[2]);
		switch (num)
		{
		case 0:
			Atk1();
			return;
		case 1:
			Atk2();
			return;
		}
		if (atk3_shooting)
		{
			Atk1();
		}
		else
		{
			Atk3();
		}
	}

	private void StartAtk02()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[1]);
		move_direction = Vector2.zero;
		anim.SetBool("run", false);
		atk2_value = Random.Range(1, 5);
		anim.SetInteger("C", atk2_value);
		atk2_shooting = true;
		Invoke("InAtk02", 0.7f);
	}

	private void InAtk02()
	{
		if (atk2_value == 1)
		{
			ball_group_rotation = true;
			atk2_invoke_time = 1f;
			int num = Random.Range(0, 100);
			if (num > 50)
			{
				ChildsCreateBullet0();
			}
			else
			{
				ChildsCreateBullet1();
			}
			Invoke("EndAtk02", 3f);
		}
		else if (atk2_value == 2)
		{
			atk2_invoke_time = -1f;
			int num2 = Random.Range(0, 100);
			if (num2 > 50)
			{
				ChildsCreateBullet0();
			}
			else
			{
				ChildsCreateBullet1();
			}
			Invoke("EndAtk02", 1f);
			ball_group.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
		}
		else if (atk2_value == 3)
		{
			ball_group_rotation = true;
			RGMusicManager.GetInstance().PlayEffect(boss_clip[3]);
			atk2_invoke_time = -1f;
			ChildsCreateBullet2();
			Invoke("EndAtk02", 3f);
		}
		else if (atk2_value == 4)
		{
			atk2_invoke_time = -1f;
			Child1CreateBullet();
			Invoke("Child2CreateBullet", 0.1f);
			Invoke("Child3CreateBullet", 0.2f);
			Invoke("Child4CreateBullet", 0.3f);
			Invoke("Child5CreateBullet", 0.4f);
			int num3 = Random.Range(0, 100);
			if (num3 > 50)
			{
				Invoke("Child1CreateBullet", 0.8f);
				Invoke("Child2CreateBullet", 0.9f);
				Invoke("Child3CreateBullet", 1f);
				Invoke("Child4CreateBullet", 1.1f);
				Invoke("Child5CreateBullet", 1.2f);
				Invoke("EndAtk02", 2.4f);
			}
			else
			{
				Invoke("EndAtk02", 1.2f);
			}
			ball_group.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
		}
	}

	private void ChildsCreateBullet0()
	{
		for (int i = 0; i < ball_childs.Length; i++)
		{
			ball_childs[i].Attack(0);
		}
		if (atk2_invoke_time > 0f && atk2_value != 0)
		{
			Invoke("ChildsCreateBullet0", atk2_invoke_time);
		}
	}

	private void ChildsCreateBullet1()
	{
		for (int i = 0; i < ball_childs.Length; i++)
		{
			ball_childs[i].Attack(1);
		}
		if (atk2_invoke_time > 0f && atk2_value != 0)
		{
			Invoke("ChildsCreateBullet1", atk2_invoke_time);
		}
	}

	private void ChildsCreateBullet2()
	{
		for (int i = 0; i < ball_childs.Length; i++)
		{
			ball_childs[i].Attack(2);
		}
	}

	private void EndAtk02()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[1]);
		atk2_shooting = false;
		ball_group_rotation = false;
		ball_group.localEulerAngles = new Vector3(0f, 0f, 0f);
		atk2_value = 0;
		anim.SetInteger("C", 0);
		Invoke("TurnCanShoot", shoot_cd);
		EndCycle();
	}

	private void StartAtk03()
	{
		child_infree = true;
		move_direction = Vector2.zero;
		anim.SetBool("run", false);
		for (int i = 0; i < ball_childs.Length; i++)
		{
			ball_childs[i].SetFreeMove();
		}
		Invoke("EndAtk03", 5f);
		Invoke("TurnCanShoot", shoot_cd);
		EndCycle();
	}

	private void EndAtk03()
	{
		child_infree = false;
		for (int i = 0; i < ball_childs.Length; i++)
		{
			ball_childs[i].BackToParent();
		}
	}

	private void Atk1()
	{
		for (int i = -9; i < 9; i++)
		{
			GameObject gameObject = ((!angry) ? Object.Instantiate(bullet01) : Object.Instantiate(bullet02));
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 4, 12f, false, 3f);
			gameObject.transform.parent = MapManager.GetInstance().room_tf;
			gameObject.transform.position = hand_tf.position;
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, i * 20);
		}
		Invoke("TurnCanShoot", shoot_cd);
		EndCycle();
	}

	private void Atk2()
	{
		GameObject gameObject = Object.Instantiate(bullet03);
		gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 4, 4f, false, 3f);
		gameObject.transform.parent = MapManager.GetInstance().room_tf;
		gameObject.transform.position = hand_tf.position;
		if (facing < 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - fixed_angle);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, fixed_angle);
		}
		Invoke("TurnCanShoot", shoot_cd);
		EndCycle();
	}

	public void Atk3()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[3]);
		atk3_shooting = true;
		Atk3CreateBullet();
		Invoke("EndAtk3", 3f);
		Invoke("TurnCanShoot", shoot_cd);
		EndCycle();
	}

	public void Atk3CreateBullet()
	{
		float num = Random.Range(0, 360);
		GameObject gameObject = Object.Instantiate(bullet01);
		if (angry)
		{
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 3, 12f, false, 3f);
		}
		else
		{
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 3, 8f, false, 3f);
		}
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.transform.position = hand_tf.position;
		if (facing > 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, fixed_angle + num);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - fixed_angle - num);
		}
		if (atk3_shooting)
		{
			Invoke("Atk3CreateBullet", 0.05f);
		}
	}

	public void EndAtk3()
	{
		atk3_shooting = false;
	}

	public override void Dizzy(float value1)
	{
		if (!dead)
		{
			dizzy = true;
			anim.SetBool("run", false);
			move_direction = Vector2.zero;
			inertial_vel = 0f;
			rigibody.velocity = Vector2.zero;
			Invoke("EndDizzy", value1);
		}
	}

	private void Child1CreateBullet()
	{
		ball_childs[0].Attack(0);
	}

	private void Child2CreateBullet()
	{
		ball_childs[1].Attack(0);
	}

	private void Child3CreateBullet()
	{
		ball_childs[2].Attack(0);
	}

	private void Child4CreateBullet()
	{
		ball_childs[3].Attack(0);
	}

	private void Child5CreateBullet()
	{
		ball_childs[4].Attack(0);
	}

	private void BossAngry()
	{
		angry = true;
		anim.speed = 1.2f;
		anim.SetBool("angry", true);
		anim.SetTrigger("angry_t");
		body_render.sprite = angry_body;
		base.transform.Find("img/circle").GetComponent<SpriteRenderer>().sprite = angry_circle;
		ball_childs[0].SetAngrySprite(angry_child1);
		ball_childs[3].SetAngrySprite(angry_child1);
		ball_childs[4].SetAngrySprite(angry_child1);
		ball_childs[1].SetAngrySprite(angry_child2);
		ball_childs[2].SetAngrySprite(angry_child2);
		ai_level = 0;
		RGMusicManager.GetInstance().PlayEffect(boss_clip[4]);
		for (int i = 0; i < reward_value[3]; i++)
		{
			GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().energy);
			float x = Random.Range(-1f, 1f);
			float y = Random.Range(-1f, 1f);
			int num = Random.Range(5, 15);
			gameObject.GetComponent<RGCoin>().GetForce(new Vector2(x, y), num);
			gameObject.transform.position = base.transform.position;
		}
	}
}
