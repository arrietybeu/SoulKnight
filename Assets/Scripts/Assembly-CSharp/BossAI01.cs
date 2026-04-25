using System;
using UnityEngine;

public class BossAI01 : RGEController
{
	public Sprite boss_img;

	public string boss_name = string.Empty;

	public Color bg_color;

	public AudioClip bgm_clip;

	public GameObject boss_info_obj;

	[HideInInspector]
	public BossInfo boss_info;

	public AudioClip[] boss_clip;

	public GameObject bullet01;

	public GameObject bullet02;

	public GameObject bullet03;

	public GameObject bullet04;

	private Transform h2;

	private Transform point_1;

	private Transform point_2;

	private bool angry;

	private void Awake()
	{
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		hand_tf = base.transform.Find("img/h1");
		body_render = base.transform.Find("img/body").GetComponent<SpriteRenderer>();
		shadow_lock = base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>();
		h2 = base.transform.Find("img/h2");
		point_1 = base.transform.Find("img/h1/weapon/point_1");
		point_2 = base.transform.Find("img/h2/shield/point_2");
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
		GameObject gameObject = UnityEngine.Object.Instantiate(boss_info_obj);
		gameObject.name = "boss_info";
		gameObject.transform.SetParent(GameObject.Find("/Canvas").transform);
		gameObject.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		boss_info = gameObject.GetComponent<BossInfo>();
		boss_info.SetUpBossInfo(boss_img, boss_name, bg_color, bgm_clip);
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
		if (UnityEngine.Random.Range(0, 10) < ai_level)
		{
			move_direction = new Vector2(0f, 0f);
			float time = UnityEngine.Random.Range(0.5f * scout_rate, scout_rate);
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
			int num = UnityEngine.Random.Range(5, 10);
			int num2 = UnityEngine.Random.Range(0, 10);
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
			float time = UnityEngine.Random.Range(0.5f * scout_rate, scout_rate);
			Invoke("ShootReflection", time);
		}
		else
		{
			float x = UnityEngine.Random.Range(-1f, 1f);
			float y = UnityEngine.Random.Range(-1f, 1f);
			move_direction = new Vector2(x, y).normalized;
			anim.SetBool("run", true);
			CreateSmoke();
			float time2 = UnityEngine.Random.Range(0.5f * scout_rate, scout_rate);
			Invoke("EndCycle", time2);
		}
	}

	private void ShootReflection()
	{
		int num = UnityEngine.Random.Range(0, 10);
		if (num < 8 && can_shoot)
		{
			int num2 = UnityEngine.Random.Range(0, 100);
			can_shoot = false;
			Invoke("TurnCanShoot", shoot_cd);
			if (num2 < 18)
			{
				anim.SetTrigger("atk_1");
				weapon_lock_target = true;
			}
			else if (num2 < 36)
			{
				weapon_lock_target = false;
				hand_tf.localEulerAngles = new Vector3(0f, 0f, 0f);
				h2.localEulerAngles = new Vector3(0f, 0f, 0f);
				anim.SetTrigger("atk_2");
			}
			else if (num2 < 55)
			{
				weapon_lock_target = false;
				hand_tf.localEulerAngles = new Vector3(0f, 0f, 0f);
				h2.localEulerAngles = new Vector3(0f, 0f, 0f);
				anim.SetTrigger("atk_3");
			}
			else
			{
				anim.SetTrigger("atk_4");
				weapon_lock_target = true;
			}
		}
		EndCycle();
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
		GameObject gameObject = UnityEngine.Object.Instantiate(RGGameManager.GetInstance().transfer_gate);
		gameObject.transform.parent = base.transform.parent;
		gameObject.transform.localPosition = new Vector3(20f, 20f, 0f);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load("Item/chest03")) as GameObject;
		gameObject2.transform.SetParent(the_maker.the_room.floor_group);
		gameObject2.transform.localPosition = new Vector3(20f, 16f, 0f);
		UnityEngine.Object.Instantiate(RGGameManager.GetInstance().effect04, gameObject2.transform.position, Quaternion.identity);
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

	public void InAtk01()
	{
		for (int i = 0; i < 6; i++)
		{
			float num = 1f / Mathf.Cos((float)(10 * i) * ((float)Math.PI / 180f));
			GameObject gameObject = UnityEngine.Object.Instantiate(bullet01);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 5, 8f * num, false, 3f);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = point_1.position;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(bullet01);
			gameObject2.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 5, 8f * num, false, 3f);
			gameObject2.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject2.transform.position = point_1.position;
			if (facing > 0)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, point_1.eulerAngles.z - (float)((6 - i) * 10));
				gameObject2.transform.eulerAngles = new Vector3(0f, 0f, point_1.eulerAngles.z + (float)((6 - i) * 10));
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - point_1.eulerAngles.z - (float)((6 - i) * 10));
				gameObject2.transform.eulerAngles = new Vector3(0f, 0f, 180f - point_1.eulerAngles.z + (float)((6 - i) * 10));
			}
		}
		GameObject gameObject3 = UnityEngine.Object.Instantiate(bullet01);
		gameObject3.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 4, 16f, false, 3f);
		gameObject3.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject3.transform.position = point_1.position;
		gameObject3.transform.localScale = new Vector3(facing, 1f, 1f);
		if (facing > 0)
		{
			gameObject3.transform.eulerAngles = new Vector3(0f, 0f, point_1.eulerAngles.z);
		}
		else
		{
			gameObject3.transform.eulerAngles = new Vector3(0f, 0f, 180f - point_1.eulerAngles.z);
		}
		RGMusicManager.GetInstance().PlayEffect(boss_clip[2]);
	}

	public void EndAtk01()
	{
		weapon_lock_target = false;
		hand_tf.localEulerAngles = new Vector3(0f, 0f, 0f);
		h2.localEulerAngles = new Vector3(0f, 0f, 0f);
	}

	public void InAtk02()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[0]);
		for (int i = -9; i < 9; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(bullet03);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 4, 12f, false, 3f);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = point_2.position;
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, i * 20);
		}
	}

	public void InAtk03()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[1]);
		for (int i = -3; i < 3; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(bullet02);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 4, 6f, false, 3f);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = point_2.position;
			gameObject.transform.localScale = new Vector3(facing, 1f, 1f);
			if (facing > 0)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + (float)(i * 60));
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 0f - base.transform.eulerAngles.z - (float)(i * 60));
			}
		}
		if (angry)
		{
			InAtk02();
		}
	}

	public void InAtk04()
	{
		RGMusicManager.GetInstance().PlayEffect(boss_clip[2]);
		for (int i = -4; i <= 4; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(bullet04);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 3, 10f, false, 3f);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = point_1.position;
			if (facing > 0)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, hand_tf.eulerAngles.z + (float)(i * 20));
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - hand_tf.eulerAngles.z - (float)(i * 20));
			}
		}
	}

	public void EndAtk04()
	{
		weapon_lock_target = false;
		hand_tf.localEulerAngles = new Vector3(0f, 0f, 0f);
		h2.localEulerAngles = new Vector3(0f, 0f, 0f);
		int num = UnityEngine.Random.Range(0, 10);
		if (num < 6)
		{
			int num2 = UnityEngine.Random.Range(0, 10);
			if (num2 < 6)
			{
				anim.SetTrigger("atk_1");
				weapon_lock_target = true;
			}
			else
			{
				anim.SetTrigger("atk_2");
			}
		}
	}

	private void BossAngry()
	{
		angry = true;
		anim.speed = 1.2f;
		anim.SetBool("angry", true);
		anim.SetTrigger("angry_t");
		ai_level = 0;
		RGMusicManager.GetInstance().PlayEffect(boss_clip[3]);
		for (int i = 0; i < reward_value[3]; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(RGGameManager.GetInstance().energy);
			float x = UnityEngine.Random.Range(-1f, 1f);
			float y = UnityEngine.Random.Range(-1f, 1f);
			int num = UnityEngine.Random.Range(5, 15);
			gameObject.GetComponent<RGCoin>().GetForce(new Vector2(x, y), num);
			gameObject.transform.position = base.transform.position;
		}
	}
}
