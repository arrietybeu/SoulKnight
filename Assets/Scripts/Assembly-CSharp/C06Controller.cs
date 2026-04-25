using UnityEngine;

public class C06Controller : RGController
{
	public GameObject battery;

	private RGBatteryController the_battery;

	private void Awake()
	{
		AwakeController();
	}

	private void Start()
	{
		anim.SetInteger("char_type", 6);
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

	public override void BtnSkillClick()
	{
		RoleSkill();
	}

	public override void RoleSkill()
	{
		if (awake && SkillReady() && !in_skill)
		{
			if (base.transform.Find("buff_statue") != null)
			{
				base.transform.Find("buff_statue").GetComponent<BuffStatue>().UseSkill();
			}
			in_skill = true;
			GameObject gameObject = Object.Instantiate(battery);
			gameObject.transform.position = base.transform.position;
			the_battery = gameObject.GetComponent<RGBatteryController>();
			the_battery.master_tf = base.transform;
			if (c_level > 4)
			{
				the_battery.intensify = true;
			}
			RGMusicManager.GetInstance().PlayEffect(clip_skill);
		}
		else if (in_skill && the_battery != null)
		{
			the_battery.Dead();
		}
	}

	public override void RoleSkillEnd()
	{
		in_skill = false;
		this_skill_time = 0f;
	}
}
