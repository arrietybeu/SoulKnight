using UnityEngine;

public class C01Controller : RGController
{
	private RGHand hand2;

	private float in_skill_time = 5f;

	private void Awake()
	{
		AwakeController();
		hand2 = base.transform.Find("img/h2").GetComponent<RGHand>();
		hand2.target_layer = 4;
	}

	private void Start()
	{
		anim.SetInteger("char_type", 1);
		if (awake)
		{
			SetUpChar();
		}
	}

	private void Update()
	{
		if (!awake)
		{
			return;
		}
		SeachUpdate();
		if (in_skill)
		{
			in_skill_time -= Time.deltaTime;
			RGGameManager.GetInstance().UpdateSkillMask(in_skill_time, 5f);
			if (in_skill_time <= 0f)
			{
				RoleSkillEnd();
			}
		}
		else if (!SkillReady())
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
		hand2.transform.localEulerAngles = hand.transform.localEulerAngles;
	}

	public override void SwitchWeapon()
	{
		if (in_skill)
		{
			RoleSkillEnd();
		}
		base.SwitchWeapon();
	}

	public override void RoleSkill()
	{
		if (awake && SkillReady() && !in_skill)
		{
			if (base.transform.Find("buff_statue") != null)
			{
				base.transform.Find("buff_statue").GetComponent<BuffStatue>().UseSkill();
			}
			RGGameManager.GetInstance().ShowTextTalk(base.transform, ">_<#", 2.5f, 1f);
			RGMusicManager.GetInstance().PlayEffect(clip_skill);
			in_skill_time = 5f;
			GameObject gameObject = Object.Instantiate(hand.transform.GetChild(0).gameObject);
			hand2.SetUpWeapon(gameObject.transform, hand.transform.GetChild(0).eulerAngles, this);
			in_skill = true;
		}
	}

	public override void RoleSkillEnd()
	{
		in_skill = false;
		hand2.SetAttack(false);
		RGWeapon rGWeapon = hand2.DropWeapon();
		CancelInvoke("Hand2Atk");
		CancelInvoke("Hand2AtkStop");
		Object.Destroy(rGWeapon.gameObject);
		this_skill_time = 0f;
	}

	public override void RoleAtk(bool value)
	{
		if (!awake)
		{
			return;
		}
		if (base.in_item && value)
		{
			if (in_skill)
			{
				RoleSkillEnd();
			}
			TriggerItem();
			return;
		}
		if (value && base.has_target && !hand.IsSword() && Vector2.Distance(target_obj.position, base.transform.position) < 2f)
		{
			hand.AtkCut(base.facing, role_attribute.atk, role_attribute.critical);
			if (in_skill)
			{
				hand2.AtkCut(base.facing, role_attribute.atk, role_attribute.critical);
			}
			return;
		}
		hand.SetAttack(value);
		if (in_skill)
		{
			if (value)
			{
				Invoke("Hand2Atk", 0.1f);
			}
			else
			{
				Invoke("Hand2AtkStop", 0.1f);
			}
		}
	}

	protected override void DeadChild()
	{
		if (in_skill)
		{
			hand2.StopWeapon();
		}
	}

	public override void KillSomeOne()
	{
		if (in_skill && c_level > 4)
		{
			in_skill_time += 0.5f;
			if (in_skill_time > 5f)
			{
				in_skill_time = 5f;
			}
		}
		base.KillSomeOne();
	}

	private void Hand2Atk()
	{
		hand2.SetAttack(true);
	}

	private void Hand2AtkStop()
	{
		hand2.SetAttack(false);
	}

	public override void Dizzy(float the_time)
	{
		PausePlayer();
		hand.StopWeapon();
		if (in_skill)
		{
			hand2.StopWeapon();
		}
		Invoke("EndDizzy", the_time);
	}
}
