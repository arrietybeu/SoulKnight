using UnityEngine;

public class C08Controller : RGController
{
	private int shield_value = 100;

	private Animator shield_anim;

	private void Awake()
	{
		AwakeController();
		shield_anim = base.transform.Find("shield").GetComponent<Animator>();
	}

	private void Start()
	{
		hand.target_layer = 4;
		anim.SetInteger("char_type", 8);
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

	public override void GetHurt(int damage, GameObject source_object)
	{
		if (!in_skill)
		{
			base.GetHurt(damage, source_object);
		}
		else
		{
			if (!awake)
			{
				return;
			}
			shield_value -= damage;
			if (c_level > 4)
			{
				role_attribute.energy += 5;
				if (role_attribute.energy > role_attribute.max_energy)
				{
					role_attribute.energy = role_attribute.max_energy;
				}
				RGGameManager.GetInstance().UpdateEnergyBar(role_attribute.energy, role_attribute.max_energy);
			}
			if (shield_value < 0)
			{
				CancelInvoke("RoleSkillEnd");
				RoleSkillEnd();
			}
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
			shield_value = 80;
			friction -= 0.5f;
			in_skill = true;
			shield_anim.SetBool("show", true);
			Invoke("RoleSkillEnd", 4f);
			RGMusicManager.GetInstance().PlayEffect(clip_skill);
		}
	}

	public override void RoleSkillEnd()
	{
		shield_anim.SetBool("show", false);
		in_skill = false;
		friction += 0.5f;
		this_skill_time = 0f;
	}
}
