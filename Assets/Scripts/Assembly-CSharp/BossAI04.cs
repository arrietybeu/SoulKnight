using UnityEngine;

public class BossAI04 : RGEController
{
	public Sprite boss_img;

	public string boss_name = string.Empty;

	public Color bg_color;

	public AudioClip bgm_clip;

	public GameObject boss_info_obj;

	[HideInInspector]
	public BossInfo boss_info;

	public Sprite angry_body;

	public Sprite angry_hand;

	public Sprite body_dead;

	private SpriteRenderer h1_render;

	private SpriteRenderer h2_render;

	public AudioClip[] boss_clip;

	public GameObject bullet01;

	public GameObject bullet02;

	public GameObject bullet03;

	public GameObject bullet04;

	public GameObject bullet05;

	private GameObject the_bullet;

	private Transform head;

	private Transform h1;

	private Transform h2;

	private Transform point_1;

	private Transform point_2;

	private int atk2_index;

	private bool in_atk2;

	private bool angry;

	private int atk_index;

	private void Awake()
	{
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
		shadow_lock = base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>();
		head = base.transform.Find("img/head");
		h1 = base.transform.Find("img/h1");
		h2 = base.transform.Find("img/h2");
		h1_render = base.transform.Find("img/h1/weapon").GetComponent<SpriteRenderer>();
		h2_render = base.transform.Find("img/h2/weapon").GetComponent<SpriteRenderer>();
		point_1 = base.transform.Find("img/h1/weapon/point_1");
		point_2 = base.transform.Find("img/h2/weapon/point_1");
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
	}

	private void FixedUpdate()
	{
		if (!awake)
		{
			return;
		}
		if (!shooting)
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
		}
		if (!dead)
		{
			FixedRotation();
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
			int num = Random.Range(5, 10);
			int num2 = Random.Range(0, 10);
			float num3 = Vector2.Distance(target_point, base.transform.position);
			move_direction = (target_point - (Vector2)base.transform.position).normalized;
			if (num2 > 7)
			{
				if (num2 < 9)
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
		int num = Random.Range(0, 10);
		if (num < 8 && can_shoot)
		{
			int num2 = Random.Range(0, 100);
			can_shoot = false;
			if (!angry)
			{
				if (num2 < 10)
				{
					StartAtk01();
				}
				else if (num2 < 30)
				{
					if (!in_atk2)
					{
						StartAtk02();
					}
					else
					{
						StartAtk03();
					}
				}
				else if (num2 < 50)
				{
					StartAtk03();
				}
				else if (num2 < 70)
				{
					StartAtk04();
				}
				else
				{
					StartAtk05();
				}
			}
			else if (num2 < 20)
			{
				StartAtk01();
			}
			else if (num2 < 50)
			{
				if (!in_atk2)
				{
					StartAtk02();
				}
				else
				{
					StartAtk03();
				}
			}
			else if (num2 < 65)
			{
				StartAtk03();
			}
			else if (num2 < 85)
			{
				StartAtk04();
			}
			else
			{
				StartAtk05();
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
		if (((vector.x > 0f && facing == -1) || (vector.x < 0f && facing == 1)) && !shooting)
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
			h1.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
			h2.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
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
				friction = 0.95f;
				body_render.sprite = body_dead;
				shooting = false;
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
	}

	public void CreateTransferGate()
	{
		boss_info.HideHpBar();
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().transfer_gate);
		gameObject.transform.parent = base.transform.parent;
		gameObject.transform.localPosition = new Vector3(20f, 20f, 0f);
		GameObject gameObject2 = Object.Instantiate(Resources.Load("Item/chest03")) as GameObject;
		gameObject2.transform.SetParent(the_maker.the_room.floor_group);
		gameObject2.transform.localPosition = new Vector3(20f, 16f, 0f);
		Object.Instantiate(RGGameManager.GetInstance().effect04, gameObject2.transform.position, Quaternion.identity);
	}

	public override void Dizzy(float value1)
	{
		if (!dead)
		{
			CancelInvoke();
			anim.SetBool("run", false);
			move_direction = Vector2.zero;
			inertial_vel = 0f;
			rigibody.velocity = Vector2.zero;
			if (atk_index == 2)
			{
				EndAtk02();
			}
			else if (atk_index == 3)
			{
				atk_index = 0;
				anim.speed = 1f;
				anim.SetBool("atk_3", false);
				weapon_lock_target = false;
				can_shoot = true;
				h1.localEulerAngles = new Vector3(0f, 0f, 0f);
				h2.localEulerAngles = new Vector3(0f, 0f, 0f);
			}
			else if (atk_index == 4)
			{
				atk_index = 0;
				anim.speed = 1f;
				shooting = false;
				anim.SetBool("atk_4", false);
				can_shoot = true;
			}
			else if (atk_index == 5)
			{
				atk_index = 0;
				shooting = false;
				can_shoot = true;
			}
			Invoke("EndDizzy", value1);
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

	private void StartAtk01()
	{
		atk_index = 1;
		weapon_lock_target = true;
		anim.SetTrigger("atk_1");
		the_bullet = Object.Instantiate(bullet01);
		the_bullet.transform.position = h1.position;
		the_bullet.transform.parent = h1;
		the_bullet.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
		the_bullet.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		RGMusicManager.GetInstance().PlayEffect(boss_clip[1]);
	}

	public void EndAtk01()
	{
		if (angry)
		{
			the_bullet.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 5, 10f, true, 3f, 0);
		}
		else
		{
			the_bullet.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 5, 5f, false, 3f, 0);
		}
		the_bullet.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		the_bullet.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
		if (facing == -1)
		{
			the_bullet.transform.eulerAngles = new Vector3(0f, 0f, 180f - the_bullet.transform.eulerAngles.z);
		}
		the_bullet.GetComponent<RGBullet>().SetAwakeTrue();
		weapon_lock_target = false;
		can_shoot = true;
		h1.localEulerAngles = new Vector3(0f, 0f, 0f);
		h2.localEulerAngles = new Vector3(0f, 0f, 0f);
		EndCycle();
		atk_index = 0;
		RGMusicManager.GetInstance().PlayEffect(boss_clip[3]);
	}

	private void StartAtk02()
	{
		atk_index = 2;
		in_atk2 = true;
		can_shoot = true;
		atk2_index = 0;
		CreateBullet();
		EndCycle();
		float num = Random.Range(2f, 4f);
		if (angry)
		{
			num += 1f;
		}
		RGMusicManager.GetInstance().PlayEffect(boss_clip[4]);
		Invoke("EndAtk02", num);
	}

	private void CreateBullet()
	{
		GameObject gameObject = Object.Instantiate(bullet02);
		float time = 0.1f;
		if (angry)
		{
			time = 0.05f;
		}
		gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 3, 8f, false, 3f);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.transform.position = head.position;
		gameObject.transform.eulerAngles = new Vector3(0f, 0f, fixed_angle + (float)(atk2_index * 24));
		atk2_index++;
		if (in_atk2)
		{
			Invoke("CreateBullet", time);
		}
	}

	private void EndAtk02()
	{
		in_atk2 = false;
		atk_index = 0;
	}

	private void StartAtk03()
	{
		atk_index = 3;
		anim.SetBool("atk_3", true);
		if (angry)
		{
			anim.speed = 2f;
		}
		weapon_lock_target = true;
		rigibody.velocity = Vector2.zero;
		float time = Random.Range(1.5f, 3f);
		Invoke("EndAtk03", time);
	}

	public void InAtk03H1()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[0]);
		GameObject gameObject = Object.Instantiate(bullet03);
		gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 3, 12f, false, 3f);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.transform.position = h1.position;
		if (facing > 0)
		{
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
		}
		else
		{
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 180f - fixed_angle);
		}
	}

	public void InAtk03H2()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[0]);
		GameObject gameObject = Object.Instantiate(bullet03);
		gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 3, 12f, false, 3f);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.transform.position = h2.position;
		if (facing > 0)
		{
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
		}
		else
		{
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 180f - fixed_angle);
		}
	}

	private void EndAtk03()
	{
		atk_index = 0;
		anim.speed = 1f;
		anim.SetBool("atk_3", false);
		weapon_lock_target = false;
		can_shoot = true;
		h1.localEulerAngles = new Vector3(0f, 0f, 0f);
		h2.localEulerAngles = new Vector3(0f, 0f, 0f);
		EndCycle();
	}

	private void StartAtk04()
	{
		atk_index = 4;
		anim.SetBool("atk_4", true);
		if (angry)
		{
			anim.speed = 1.5f;
		}
		shooting = true;
		rigibody.velocity = Vector2.zero;
		float time = Random.Range(1.5f, 3f);
		Invoke("EndAtk04", time);
	}

	public void InAtk04()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[0]);
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().lock_target);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.GetComponent<TargetEffect>().SetTarget(bullet04, base.gameObject);
		float num = Random.Range(-4f, 4f);
		float num2 = Random.Range(-4f, 4f);
		if (has_target)
		{
			gameObject.transform.position = new Vector3(target_obj.position.x + num, target_obj.position.y + num2, 0f);
		}
		else
		{
			gameObject.transform.position = new Vector3(base.transform.position.x + num, base.transform.position.y + num2, 0f);
		}
	}

	private void EndAtk04()
	{
		atk_index = 0;
		anim.speed = 1f;
		shooting = false;
		anim.SetBool("atk_4", false);
		can_shoot = true;
		EndCycle();
	}

	private void StartAtk05()
	{
		atk_index = 5;
		anim.SetTrigger("atk_5");
		weapon_lock_target = true;
		shooting = true;
		rigibody.velocity = Vector2.zero;
		Invoke("EndAtk05", 3f);
	}

	public void InAtk05H1()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[2]);
		GameObject gameObject = Object.Instantiate(bullet05);
		gameObject.GetComponent<RGELaser>().UpdateAttribute(base.gameObject, 5, 0.05f, 3f);
		gameObject.transform.parent = point_1;
		gameObject.transform.position = point_1.position;
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
	}

	public void EndAtk05H1()
	{
		if (point_1.childCount > 0)
		{
			for (int i = 0; i < point_1.childCount; i++)
			{
				point_1.GetChild(i).GetComponent<RGELaser>().EndLaser();
			}
		}
	}

	public void InAtk05H2()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[2]);
		weapon_lock_target = false;
		GameObject gameObject = Object.Instantiate(bullet05);
		gameObject.GetComponent<RGELaser>().UpdateAttribute(base.gameObject, 5, 0.05f, 3f);
		gameObject.transform.parent = point_2;
		gameObject.transform.position = point_2.position;
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
	}

	public void EndAtk05H2()
	{
		if (point_2.childCount > 0)
		{
			for (int i = 0; i < point_2.childCount; i++)
			{
				point_2.GetChild(i).GetComponent<RGELaser>().EndLaser();
			}
		}
	}

	private void EndAtk05()
	{
		atk_index = 0;
		shooting = false;
		can_shoot = true;
		h1.localEulerAngles = new Vector3(0f, 0f, 0f);
		h2.localEulerAngles = new Vector3(0f, 0f, 0f);
		EndCycle();
	}

	private void BossAngry()
	{
		angry = true;
		anim.SetBool("angry", true);
		anim.SetTrigger("angry_t");
		h1_render.sprite = angry_hand;
		h2_render.sprite = angry_hand;
		body_render.sprite = angry_body;
		ai_level = 0;
		RGMusicManager.GetInstance().PlayEffect(boss_clip[5]);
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
