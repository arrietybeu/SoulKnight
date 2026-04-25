using UnityEngine;

public class C04Controller : RGController
{
	private TrailRenderer trail;

	private bool in_skill_effect;

	private bool has_cut;

	private int combo;

	public GameObject sword_obj;

	private void Awake()
	{
		AwakeController();
		trail = base.transform.Find("trail").GetComponent<TrailRenderer>();
	}

	private void Start()
	{
		anim.SetInteger("char_type", 4);
		if (awake)
		{
			SetUpChar();
			trail.sortingLayerName = "Character";
			trail.sortingOrder = 1;
		}
	}

	private void Update()
	{
		if (!awake)
		{
			return;
		}
		SeachUpdate();
		if (!SkillReady())
		{
			this_skill_time += Time.deltaTime;
			if (SkillReady())
			{
				this_skill_time = skill_time;
			}
			RGGameManager.GetInstance().UpdateSkillMask(this_skill_time, skill_time);
		}
		ArmorReload();
	}

	private void FixedUpdate()
	{
		SetVelocity();
	}

	public override void AutoLock()
	{
		base.AutoLock();
		if (in_skill_effect && base.has_target && !has_cut && Vector2.Distance(target_obj.position, base.transform.position) < 2f)
		{
			AtkCut(role_attribute.atk);
			has_cut = true;
		}
	}

	public override void RoleSkill()
	{
		if (awake && SkillReady() && !in_skill)
		{
			if (base.transform.Find("buff_statue") != null)
			{
				base.transform.Find("buff_statue").GetComponent<BuffStatue>().UseSkill();
			}
			trail.enabled = true;
			in_skill = true;
			in_skill_effect = true;
			role_attribute.speed_rate += 1f;
			if (c_level > 4)
			{
				role_attribute.atk += 10;
			}
			else
			{
				role_attribute.atk += 4;
			}
			StartHitTrigger(1.5f);
			Invoke("EndSkillEffect", 1.5f);
			CancelInvoke("ResetCombo");
			Invoke("ResetCombo", 4f);
			RoleSkillEnd();
			RGMusicManager.GetInstance().PlayEffect(clip_skill);
		}
	}

	public override void RoleSkillEnd()
	{
		in_skill = false;
		has_cut = false;
		this_skill_time = 0f;
	}

	private void EndSkillEffect()
	{
		if (c_level > 4)
		{
			role_attribute.atk -= 10;
		}
		else
		{
			role_attribute.atk -= 4;
		}
		role_attribute.speed_rate -= 1f;
		trail.enabled = false;
		in_skill_effect = false;
	}

	public override void RoleAtk(bool value)
	{
		if (!awake)
		{
			return;
		}
		if (base.in_item && value && !in_skill)
		{
			TriggerItem();
		}
		else if (!in_skill_effect)
		{
			if (value && base.has_target && !hand.IsSword() && Vector2.Distance(target_obj.position, base.transform.position) < 2f)
			{
				hand.AtkCut(base.facing, role_attribute.atk, role_attribute.critical);
			}
			else
			{
				hand.SetAttack(value);
			}
		}
		else if (!has_cut)
		{
			if (value)
			{
				AtkCut(role_attribute.atk);
				has_cut = true;
			}
		}
		else
		{
			hand.SetAttack(value);
		}
	}

	public override void KillSomeOne()
	{
		if (in_skill_effect)
		{
			combo++;
			if (combo == 3)
			{
				combo = 0;
			}
			else
			{
				this_skill_time = skill_time;
				RGGameManager.GetInstance().UpdateSkillMask(this_skill_time, skill_time);
			}
			CancelInvoke("EndSkillEffect");
			EndSkillEffect();
		}
		base.KillSomeOne();
	}

	public void AtkCut(int atk)
	{
		RGMusicManager.GetInstance().PlayEffect(3);
		GameObject gameObject = Object.Instantiate(sword_obj);
		gameObject.GetComponent<RGSword>().camp = 0;
		gameObject.transform.parent = MapManager.GetInstance().room_tf;
		gameObject.transform.position = hand.transform.position;
		gameObject.transform.right = hand.transform.right;
		gameObject.GetComponent<RGSword>().UpdateAttribute(base.gameObject, atk, 2f, 30);
	}

	public void ResetCombo()
	{
		combo = 0;
	}
}
