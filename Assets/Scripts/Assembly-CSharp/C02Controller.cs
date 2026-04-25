using UnityEngine;

public class C02Controller : RGController
{
	private bool skill_shoot;

	private void Awake()
	{
		AwakeController();
	}

	private void Start()
	{
		anim.SetInteger("char_type", 2);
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

	public override void RoleSkill()
	{
		if (!awake || !SkillReady() || in_skill)
		{
			return;
		}
		if (base.transform.Find("buff_statue") != null)
		{
			base.transform.Find("buff_statue").GetComponent<BuffStatue>().UseSkill();
		}
		anim.SetTrigger("skill");
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().smoke, base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.localScale = new Vector3(base.facing, 1f, 1f);
		if (!skill_shoot)
		{
			skill_shoot = true;
			if (c_level > 4)
			{
				role_attribute.critical += 50;
			}
		}
		in_skill = true;
		friction += 0.15f;
		StartHitTrigger(0.5f);
		GetForce(base.move_dir, 20f);
		Invoke("RoleSkillEnd", 0.4f);
		Invoke("EndSkillShoot", 0.9f);
		RGMusicManager.GetInstance().PlayEffect(clip_skill);
	}

	public override void RoleSkillEnd()
	{
		GetForce(base.move_dir, 0f);
		friction -= 0.15f;
		in_skill = false;
		this_skill_time = 0f;
	}

	private void EndSkillShoot()
	{
		if (skill_shoot)
		{
			if (c_level > 4)
			{
				role_attribute.critical -= 50;
			}
			skill_shoot = false;
		}
	}

	public override void HurtSomeOne()
	{
		if (skill_shoot)
		{
			if (c_level > 4)
			{
				role_attribute.critical -= 50;
			}
			skill_shoot = false;
		}
	}
}
