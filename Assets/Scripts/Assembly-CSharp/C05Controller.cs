using UnityEngine;

public class C05Controller : RGController
{
	public GameObject bottle_obj;

	private void Awake()
	{
		AwakeController();
	}

	private void Start()
	{
		anim.SetInteger("char_type", 5);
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
		in_skill = true;
		if (c_level > 4)
		{
			for (int i = -1; i <= 1; i++)
			{
				GameObject gameObject = Object.Instantiate(bottle_obj);
				gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 0, 18f, false, 0f);
				gameObject.transform.parent = MapManager.GetInstance().room_tf;
				gameObject.transform.position = hand.transform.position;
				if (base.facing > 0)
				{
					gameObject.transform.eulerAngles = new Vector3(0f, 0f, fixed_angle + (float)(i * 30));
				}
				else
				{
					gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - fixed_angle + (float)(i * 30));
				}
			}
		}
		else
		{
			for (int j = 0; j <= 1; j++)
			{
				GameObject gameObject2 = Object.Instantiate(bottle_obj);
				gameObject2.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 0, 18f, false, 0f);
				gameObject2.transform.parent = MapManager.GetInstance().room_tf;
				gameObject2.transform.position = hand.transform.position;
				if (base.facing > 0)
				{
					gameObject2.transform.eulerAngles = new Vector3(0f, 0f, fixed_angle + (float)Random.Range(-20, 20));
				}
				else
				{
					gameObject2.transform.eulerAngles = new Vector3(0f, 0f, 180f - fixed_angle + (float)Random.Range(-20, 20));
				}
			}
		}
		RGMusicManager.GetInstance().PlayEffect(clip_skill);
		RoleSkillEnd();
	}

	public override void RoleSkillEnd()
	{
		in_skill = false;
		this_skill_time = 0f;
	}
}
