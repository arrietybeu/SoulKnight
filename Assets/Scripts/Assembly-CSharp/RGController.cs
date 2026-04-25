using Com.LuisPedroFonseca.ProCamera2D;
using UnityEngine;

public class RGController : MonoBehaviour
{
	public AudioClip clip_skill;

	public AudioClip clip_hit;

	public bool awake = true;

	[HideInInspector]
	public Animator anim;

	protected Rigidbody2D rigibody;

	[HideInInspector]
	public RGHand hand;

	[HideInInspector]
	public RoleAttribute role_attribute;

	[HideInInspector]
	public Transform target_obj;

	[HideInInspector]
	public float fixed_angle;

	public int c_index;

	public int c_level;

	public float friction = 0.9f;

	protected bool in_skill;

	public float skill_time = 8f;

	protected float this_skill_time = 8f;

	private Transform item_tf;

	private float inertial_vel;

	private Vector2 force_direction;

	private bool start_reload;

	private float armor_time;

	private bool can_hurt = true;

	private Transform camera_focus;

	private float seach_time;

	private static Quaternion RotLeft = Quaternion.Euler(0f, 180f, 0f);

	private static Quaternion RotRight = Quaternion.Euler(0f, 0f, 0f);

	private MovementInput movementInput;

	private RaycastHit2D[] hit_cache = new RaycastHit2D[50];

	public bool in_item
	{
		get
		{
			return item_tf != null;
		}
	}

	public Vector2 move_dir { get; private set; }

	public int facing
	{
		get
		{
			return (!(Quaternion.Angle(RotLeft, base.transform.rotation) <= 0.1f)) ? 1 : (-1);
		}
		set
		{
			base.transform.rotation = ((value != 1) ? RotLeft : RotRight);
		}
	}

	[HideInInspector]
	public bool has_target
	{
		get
		{
			return target_obj != null;
		}
	}

	protected void AwakeController()
	{
		rigibody = base.gameObject.GetComponent<Rigidbody2D>();
		anim = base.transform.GetComponent<Animator>();
		role_attribute = base.gameObject.GetComponent<RoleAttribute>();
		hand = base.transform.Find("img/h1").GetComponent<RGHand>();
		camera_focus = base.transform.Find("img/focus");
		this_skill_time = skill_time;
	}

	public virtual void SetUpChar()
	{
		if (RGGameProcess.GetInstance().buff_hp_max)
		{
			role_attribute.max_hp += 4;
		}
		if (RGGameProcess.GetInstance().GetPlayerHp() >= 0)
		{
			role_attribute.hp = RGGameProcess.GetInstance().GetPlayerHp();
		}
		if (RGGameProcess.GetInstance().GetPlayerEnergy() >= 0)
		{
			role_attribute.energy = RGGameProcess.GetInstance().GetPlayerEnergy();
		}
		c_level = RGSaveManager.GetInstance().char_list[c_index].level;
		if (c_level > 0)
		{
			role_attribute.max_hp++;
			if (c_level > 1)
			{
				role_attribute.max_armor++;
				if (c_level > 2)
				{
					role_attribute.max_energy += 20;
					if (c_level > 3)
					{
						skill_time -= 2f;
					}
				}
			}
		}
		role_attribute.speed += (float)PlayerPrefs.GetInt("furniture_plant_level", 0) * 0.2f;
		role_attribute.critical += PlayerPrefs.GetInt("furniture_book_level", 0);
		role_attribute.armor = role_attribute.max_armor;
		hand.SetUpWeapon(RGGameProcess.GetInstance().GetWeapon1(), RGGameProcess.GetInstance().GetWeapon2(), this);
		base.transform.Find("shadow_lock").GetComponent<SpriteRenderer>().enabled = true;
		UpdateStateBar();
		AddDelegate();
		ProCamera2D.Instance.AddCameraTarget(camera_focus.GetChild(0), 1f, 1f, 0f, new Vector2(0f, 0.5f));
	}

	public virtual void GetHurt(int damage, GameObject source_object)
	{
		if (awake && can_hurt)
		{
			RGGameManager.GetInstance().ShowTextHurt(base.transform, damage, 2f, base.gameObject.name);
			RGMusicManager.GetInstance().PlayEffect(clip_hit);
			start_reload = false;
			armor_time = 0f;
			base.transform.Find("img/body").GetComponent<SpriteRenderer>().material.EnableKeyword("HIT_ON");
			anim.SetTrigger("hit");
			if (damage < 2)
			{
				ProCamera2DShake.Instance.ShakeUsingPreset("s_shake");
			}
			else if (damage < 3)
			{
				ProCamera2DShake.Instance.ShakeUsingPreset("m_shake");
			}
			else
			{
				ProCamera2DShake.Instance.ShakeUsingPreset("l_shake");
			}
			if (role_attribute.armor > 0)
			{
				HurtArmor(damage, source_object);
			}
			else
			{
				HurtHp(damage, source_object);
			}
		}
	}

	public void HitBack()
	{
		base.transform.Find("img/body").GetComponent<SpriteRenderer>().material.DisableKeyword("HIT_ON");
	}

	public void GetGray()
	{
		base.transform.Find("img/body").GetComponent<SpriteRenderer>().material.EnableKeyword("GRAY_ON");
	}

	public void GrayBack()
	{
		base.transform.Find("img/body").GetComponent<SpriteRenderer>().material.DisableKeyword("GRAY_ON");
	}

	public virtual void HurtArmor(int damage, GameObject source_object)
	{
		role_attribute.armor -= damage;
		if (role_attribute.armor < 0)
		{
			if (!RGGameProcess.GetInstance().buff_armor)
			{
				HurtHp(-role_attribute.armor, source_object);
			}
			role_attribute.armor = 0;
		}
		else
		{
			StartHitTrigger(0.5f);
		}
		if (role_attribute.armor == 0)
		{
			GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect06, base.transform.position, Quaternion.identity) as GameObject;
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			if (RGGameProcess.GetInstance().buff_blast)
			{
				GameObject gameObject2 = Object.Instantiate(RGGameManager.GetInstance().blast, base.transform.position, Quaternion.identity) as GameObject;
				gameObject2.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			}
		}
		RGGameManager.GetInstance().UpdateArmorBar(role_attribute.armor, role_attribute.max_armor);
	}

	public virtual void HurtHp(int damage, GameObject source_object)
	{
		role_attribute.hp -= damage;
		if (role_attribute.hp <= 0)
		{
			role_attribute.hp = 0;
			Dead(source_object);
		}
		else
		{
			StartHitTrigger(0.5f);
		}
		RGGameManager.GetInstance().UpdateHpBar(role_attribute.hp, role_attribute.max_hp);
	}

	public void Dead(GameObject source_object)
	{
		PlayerPrefs.SetString("has_save_date", "false");
		CancelInvoke();
		awake = false;
		hand.StopWeapon();
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		anim.SetTrigger("dead");
		Invoke("Resurrection", 2f);
		DeadChild();
	}

	protected virtual void DeadChild()
	{
	}

	protected virtual void SetVelocity()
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
				rigibody.velocity = move_dir.normalized * role_attribute.speed * (1f + role_attribute.speed_rate) * movementInput.weight;
			}
		}
		else
		{
			rigibody.velocity = new Vector2(0f, 0f);
		}
	}

	protected void SeachUpdate()
	{
		seach_time += Time.deltaTime;
		if (seach_time >= 0.05f)
		{
			AutoLock();
			seach_time = 0f;
		}
	}

	public void RoleMove(MovementInput m)
	{
		if (awake)
		{
			if (m.dir != Vector2.zero)
			{
				movementInput = m;
				move_dir = m.dir;
				if (!anim.GetBool("run"))
				{
					anim.SetBool("run", true);
					CreateSmoke();
				}
			}
			else if (anim.GetBool("run"))
			{
				movementInput.weight = 0f;
				anim.SetBool("run", false);
			}
		}
		camera_focus.GetChild(0).localPosition = new Vector3(4f * movementInput.weight, 0f, 0f);
	}

	private Transform FindTarget()
	{
		int layerMask = (1 << LayerMask.NameToLayer("Wall")) | (1 << LayerMask.NameToLayer("Obstacle")) | (1 << LayerMask.NameToLayer("Door"));
		float num = float.MaxValue;
		Transform result = null;
		int num2 = Physics2D.CircleCastNonAlloc(base.transform.position, 14f, new Vector2(0f, 0f), hit_cache, 0f, 1 << LayerMask.NameToLayer("Body_E"));
		if (num2 > 0)
		{
			for (int i = 0; i < num2; i++)
			{
				float num3 = Vector2.Distance(hit_cache[i].transform.position, base.transform.position);
				Vector2 end = base.transform.position;
				Vector2 start = hit_cache[i].transform.position;
				end.y += 0.5f;
				start.y += 0.5f;
				if (num3 < num && !Physics2D.Linecast(start, end, layerMask))
				{
					num = num3;
					result = hit_cache[i].transform;
				}
			}
		}
		return result;
	}

	public virtual void AutoLock()
	{
		if (!awake)
		{
			return;
		}
		Transform transform = FindTarget();
		if ((bool)transform)
		{
			if (!transform.GetComponent<RGEController>().is_lock)
			{
				if (has_target)
				{
					target_obj.GetComponent<RGEController>().OffLock();
				}
				target_obj = transform;
				target_obj.GetComponent<RGEController>().BeLock();
			}
		}
		else if (has_target)
		{
			target_obj.GetComponent<RGEController>().OffLock();
			target_obj = null;
		}
		Vector2 vector = ((!has_target) ? movementInput.dir : ((Vector2)(target_obj.position - base.transform.position)).normalized);
		facing = ((vector.x > 0f) ? 1 : ((!(vector.x < 0f)) ? facing : (-1)));
		fixed_angle = Vector2.Angle(vector, new Vector2(facing, 0f)) * Mathf.Sign(vector.y);
		hand.transform.localEulerAngles = ((!hand.NeedLock()) ? Vector3.zero : new Vector3(0f, 0f, fixed_angle));
		camera_focus.localEulerAngles = new Vector3(0f, 0f, fixed_angle);
	}

	public void ArmorReload()
	{
		if (role_attribute.armor >= role_attribute.max_armor)
		{
			return;
		}
		armor_time += Time.deltaTime;
		if (!start_reload)
		{
			if (armor_time >= role_attribute.armor_load)
			{
				start_reload = true;
				armor_time = 0f;
			}
		}
		else if (armor_time >= role_attribute.armor_rate)
		{
			role_attribute.armor++;
			RGGameManager.GetInstance().UpdateArmorBar(role_attribute.armor, role_attribute.max_armor);
			armor_time = 0f;
		}
	}

	public virtual void RoleAtk(bool value)
	{
		if (awake)
		{
			if (in_item && value && !in_skill)
			{
				TriggerItem();
			}
			else if (value && has_target && !hand.IsSword() && Vector2.Distance(target_obj.position, base.transform.position) < 2f)
			{
				hand.AtkCut(facing, role_attribute.atk, role_attribute.critical);
			}
			else
			{
				hand.SetAttack(value);
			}
		}
	}

	public void SetSkillReady()
	{
		this_skill_time = skill_time;
		RGGameManager.GetInstance().UpdateSkillMask(this_skill_time, skill_time);
	}

	public bool SkillReady()
	{
		return this_skill_time >= skill_time;
	}

	public virtual void BtnSkillClick()
	{
		if (in_skill)
		{
			RoleSkillEnd();
		}
		else if (this_skill_time >= skill_time)
		{
			RoleSkill();
		}
	}

	public virtual void RoleSkill()
	{
	}

	public virtual void RoleSkillEnd()
	{
	}

	public virtual void KillSomeOne()
	{
		if (RGGameProcess.GetInstance().buff_vampire_hp && role_attribute.hp < role_attribute.max_hp)
		{
			int num = Random.Range(0, 100);
			if (num < 8)
			{
				role_attribute.hp++;
				if (role_attribute.hp > role_attribute.max_hp)
				{
					role_attribute.hp = role_attribute.max_hp;
				}
				RGGameManager.GetInstance().ShowTextHp(base.transform.position, 1, 2f, "player");
				RGGameManager.GetInstance().UpdateHpBar();
				GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect01, base.transform.position, Quaternion.identity) as GameObject;
				gameObject.transform.parent = base.transform;
			}
		}
		RGGameProcess.GetInstance().kill_count++;
	}

	public virtual void HurtSomeOne()
	{
	}

	public virtual void PickUpItem(Transform temp_tf)
	{
		hand.PickUpItem(temp_tf);
		SetItemtf(null);
	}

	public virtual void StartHitTrigger(float time)
	{
		CancelInvoke("EndHitTrigger");
		if (RGGameManager.GetInstance().game_state == 1)
		{
			base.transform.GetComponent<BoxCollider2D>().enabled = false;
		}
		can_hurt = false;
		Invoke("EndHitTrigger", time);
	}

	public virtual void EndHitTrigger()
	{
		can_hurt = true;
		base.transform.GetComponent<BoxCollider2D>().enabled = true;
	}

	public virtual void SwitchWeapon()
	{
		hand.SwitchWeapon();
	}

	public void GetChose()
	{
		SetUpChar();
		role_attribute.hp = role_attribute.max_hp;
		role_attribute.energy = role_attribute.max_energy;
		UpdateStateBar();
		awake = true;
	}

	public virtual void NotChose()
	{
		anim.enabled = true;
		rigibody.isKinematic = true;
		base.transform.Find("collider").localPosition = new Vector3(0f, 0.5f, 0f);
		base.transform.Find("img/body").GetComponent<SpriteRenderer>().sortingOrder = 0;
	}

	public void UpdateStateBar()
	{
		RGGameManager.GetInstance().UpdateArmorBar(role_attribute.armor, role_attribute.max_armor);
		RGGameManager.GetInstance().UpdateHpBar(role_attribute.hp, role_attribute.max_hp);
		RGGameManager.GetInstance().UpdateEnergyBar(role_attribute.energy, role_attribute.max_energy);
		RGGameManager.GetInstance().UpdateCoin();
	}

	public void GetForce(Vector2 value1, float value2)
	{
		force_direction = value1;
		inertial_vel = ((!(value2 > 24f)) ? value2 : 24f);
	}

	public int GetFacing()
	{
		return facing;
	}

	public void PausePlayer()
	{
		move_dir = Vector2.zero;
		awake = false;
		rigibody.velocity = new Vector2(0f, 0f);
		anim.SetBool("run", false);
	}

	public virtual void Dizzy(float the_time)
	{
		PausePlayer();
		hand.StopWeapon();
		Invoke("EndDizzy", the_time);
	}

	public virtual void EndDizzy()
	{
		awake = true;
	}

	private void CreateSmoke()
	{
		if (anim.GetBool("run"))
		{
			GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().smoke, base.transform.position, Quaternion.identity) as GameObject;
			if (move_dir.x < 0f)
			{
				gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			CancelInvoke("CreateSmoke");
			Invoke("CreateSmoke", Random.Range(0.3f, 1f));
		}
	}

	public void Resurrection()
	{
		if (!RGGameProcess.GetInstance().has_reborn)
		{
			RGGameManager.GetInstance().ShowUIWinodReBorn();
		}
		else
		{
			RGGameProcess.GetInstance().GameFail();
		}
	}

	public void Reborn()
	{
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect_reborn, base.transform.position, Quaternion.identity) as GameObject;
		RGGameManager.GetInstance().ShowTextInfo(base.transform.position, ">_<", 3.5f, 1f);
		move_dir = Vector2.zero;
		awake = true;
		role_attribute.hp = role_attribute.max_hp;
		role_attribute.armor = role_attribute.max_armor;
		role_attribute.energy += 60;
		if (role_attribute.energy > role_attribute.max_energy)
		{
			role_attribute.energy = role_attribute.max_energy;
		}
		UpdateStateBar();
		RGGameProcess.GetInstance().has_reborn = true;
		base.transform.GetComponent<BoxCollider2D>().enabled = true;
		anim.SetTrigger("reborn");
		StartHitTrigger(2f);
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
			role_attribute.speed_rate -= 0.5f;
			break;
		case 2:
			role_attribute.speed_rate += 0.5f;
			break;
		}
	}

	public void TriggerItem()
	{
		item_tf.GetComponent<ItemInterface>().ItemTrigger(this);
	}

	public void SetItemtf(Transform value)
	{
		item_tf = value;
	}

	public bool CompareItem(Transform value)
	{
		if (in_item && item_tf == value)
		{
			return true;
		}
		return false;
	}
}
