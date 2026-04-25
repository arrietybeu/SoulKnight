using UnityEngine;

public class EnemyAI06 : RGEController
{
	public GameObject bullet;

	public GameObject dead_obj;

	public AudioClip audio_clip;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		hand_tf = base.transform.Find("img/h1");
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
		ShootReflection();
		float time = Random.Range(0.5f * scout_rate, scout_rate);
		Invoke("EndCycle", time);
	}

	private void ShootReflection()
	{
		int num = Random.Range(0, 10);
		if (num < 6 && can_shoot)
		{
			can_shoot = false;
			anim.SetTrigger("atk");
			Invoke("TurnCanShoot", shoot_cd);
		}
	}

	private void Atk()
	{
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		for (int i = -9; i < 9; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 3, 8f, false, 3f);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = hand_tf.position;
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, i * 20);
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
	}

	public override void ChildDead()
	{
		awake = false;
		base.transform.Find("collider").GetComponent<CircleCollider2D>().enabled = false;
		Invoke("DeadEvent", 1.2f);
		Object.Destroy(base.gameObject, 3f);
	}

	private void DeadEvent()
	{
		GameObject gameObject = Object.Instantiate(dead_obj);
		gameObject.GetComponent<OffensiveInterface>().SetSourceObject(base.gameObject);
		gameObject.transform.position = base.transform.position;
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

	public override void EndCycle()
	{
		CancelInvoke("EndCycle");
		move_direction = Vector2.zero;
		if (!dead)
		{
			Scout();
		}
	}

	public override void Dizzy(float value1)
	{
		if (!dead)
		{
			dizzy = true;
			CancelInvoke();
			Invoke("EndDizzy", value1);
		}
	}
}
