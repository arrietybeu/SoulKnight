using UnityEngine;

public class RGEController : MonoBehaviour
{
	public AudioClip clip_dead;

	public bool awake = true;

	public bool temp_enemy;

	public bool destory_on_dead;

	public string enemy_id;

	public int ai_level = 3;

	public int consume = 1;

	public int e_size = 2;

	public int reward_rate = 40;

	public int[] reward_value = new int[4];

	public bool weapon_lock_target = true;

	[HideInInspector]
	public bool dead;

	public float shoot_cd = 3f;

	protected bool can_shoot = true;

	protected float inertial_vel;

	protected Vector2 force_direction;

	public float friction = 0.9f;

	protected int facing = 1;

	protected Animator anim;

	protected Rigidbody2D rigibody;

	protected SpriteRenderer body_render;

	protected Transform hand_tf;

	[HideInInspector]
	public RGEHand hand;

	[HideInInspector]
	public RoleAttribute role_attribute;

	protected Vector2 move_direction = new Vector2(0f, 0f);

	[HideInInspector]
	public bool has_target;

	[HideInInspector]
	public Transform target_obj;

	[HideInInspector]
	public bool shooting;

	[HideInInspector]
	public float fixed_angle;

	protected float min_distance = 100f;

	protected Vector2 target_point;

	protected EnemyMaker the_maker;

	public float scout_rate = 1f;

	protected SpriteRenderer shadow_lock;

	[HideInInspector]
	public bool is_lock;

	public bool intensive;

	protected bool dizzy;

	public float buff_immune = 1f;

	protected float seach_time;

	public virtual void Scout()
	{
	}

	public virtual void EndCycle()
	{
		CancelInvoke("EndCycle");
		move_direction = Vector2.zero;
		anim.SetBool("run", false);
		if (!dead)
		{
			Scout();
		}
	}

	public virtual void GetHurt(int damage, GameObject source_object)
	{
		if (awake && !dead)
		{
			role_attribute.hp -= damage;
			body_render.material = Resources.Load("Material/character_hit") as Material;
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
			Invoke("HitBack", 0.05f);
		}
	}

	public void HitBack()
	{
		body_render.material = Resources.Load("Material/character_sample") as Material;
	}

	public virtual void TurnTo(Vector2 normal)
	{
		move_direction = Vector2.Reflect(move_direction, normal);
		force_direction = Vector2.Reflect(force_direction, normal);
	}

	public virtual void Dead(GameObject source_object)
	{
		CancelInvoke();
		if (intensive)
		{
			if (Random.Range(0, 100) > 50)
			{
				MapManager.GetInstance().CreateWeapon(base.transform.position, 0);
			}
			Object.Destroy(base.transform.Find("intensive").gameObject);
		}
		anim.SetTrigger("dead");
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		dead = true;
		if (hand != null)
		{
			hand.DestroyWeapon();
		}
		if (!temp_enemy)
		{
			if (!intensive)
			{
				PlayerPrefs.SetInt("score_" + enemy_id, PlayerPrefs.GetInt("score_" + enemy_id, 0) + 1);
			}
			the_maker.EnemyDead();
			if (destory_on_dead)
			{
				Object.Destroy(base.gameObject, 4f);
			}
		}
		else
		{
			Object.Destroy(base.gameObject, 4f);
		}
		if (base.transform.Find("buff_ele") != null)
		{
			Object.Destroy(base.transform.Find("buff_ele").gameObject);
		}
		if (base.transform.Find("buff_fire") != null)
		{
			Object.Destroy(base.transform.Find("buff_fire").gameObject);
		}
		if (base.transform.Find("buff_posion") != null)
		{
			Object.Destroy(base.transform.Find("buff_posion").gameObject);
		}
		if (base.transform.Find("buff_ice") != null)
		{
			base.transform.Find("buff_ice").GetComponent<BuffIce>().BuffEnd();
		}
		base.transform.Find("img/body").GetComponent<SpriteRenderer>().sortingOrder = 0;
		if (source_object != null && source_object.GetComponent<RGController>() != null)
		{
			source_object.GetComponent<RGController>().KillSomeOne();
		}
		GetReward();
		RGMusicManager.GetInstance().PlayEffect(clip_dead);
		ChildDead();
	}

	public virtual void ChildDead()
	{
	}

	public virtual void GetReward()
	{
		int num = Random.Range(0, 100);
		int num2 = Random.Range(0, 100);
		if (num < reward_rate)
		{
			for (int i = 0; i < reward_value[3]; i++)
			{
				GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().energy);
				float x = Random.Range(-1f, 1f);
				float y = Random.Range(-1f, 1f);
				int num3 = Random.Range(5, 15);
				gameObject.GetComponent<RGCoin>().GetForce(new Vector2(x, y), num3);
				gameObject.transform.position = base.transform.position;
			}
		}
		if (num2 >= reward_rate)
		{
			return;
		}
		for (int j = 0; j < 3; j++)
		{
			for (int k = 0; k < reward_value[j]; k++)
			{
				GameObject gameObject2 = Object.Instantiate(RGGameManager.GetInstance().coin[j]);
				gameObject2.transform.position = base.transform.position;
				float x2 = Random.Range(-1f, 1f);
				float y2 = Random.Range(-1f, 1f);
				int num4 = Random.Range(5, 15);
				gameObject2.GetComponent<RGCoin>().GetForce(new Vector2(x2, y2), num4);
			}
		}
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
		awake = true;
	}

	public void BeLock()
	{
		shadow_lock.enabled = true;
		is_lock = true;
	}

	public void OffLock()
	{
		shadow_lock.enabled = false;
		is_lock = false;
	}

	public void GetForce(Vector2 value1, float value2)
	{
		force_direction = value1;
		if (value2 > 28f)
		{
			value2 = 28f;
		}
		inertial_vel = value2;
	}

	public virtual void Dizzy(float value1)
	{
		if (!dead)
		{
			dizzy = true;
			HitBack();
			CancelInvoke();
			anim.SetBool("run", false);
			move_direction = Vector2.zero;
			inertial_vel = 0f;
			rigibody.velocity = Vector2.zero;
			Invoke("EndDizzy", value1);
		}
	}

	public virtual void EndDizzy()
	{
		dizzy = false;
		can_shoot = true;
		Scout();
	}

	public void TurnCanShoot()
	{
		can_shoot = true;
	}

	public int GetFacing()
	{
		return facing;
	}

	public void CreateSmoke()
	{
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().smoke);
		gameObject.transform.position = base.transform.position;
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		if (move_direction.x < 0f)
		{
			gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
	}

	public void SetTapAtk()
	{
		anim.SetTrigger("atk");
	}

	public void InstantMove()
	{
		int index = Random.Range(0, the_maker.the_room.floor_list.Count);
		Vector2 vector = the_maker.the_room.floor_list[index];
		vector.x += the_maker.the_room.room_x_offset;
		vector.y += the_maker.the_room.room_y_offset;
		Object.Instantiate(RGGameManager.GetInstance().effect05, base.transform.position, Quaternion.identity);
		base.transform.localPosition = vector;
		Object.Instantiate(RGGameManager.GetInstance().effect04, base.transform.position, Quaternion.identity);
	}
}
