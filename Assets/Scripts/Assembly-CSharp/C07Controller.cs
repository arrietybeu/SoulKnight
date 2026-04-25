using UnityEngine;

public class C07Controller : RGController
{
	public GameObject bullet_bat;

	private ParticleSystem bat_particle;

	private int bat_count;

	private int bat_hit_count;

	private void Awake()
	{
		AwakeController();
		bat_particle = base.transform.Find("bat_particle").GetComponent<ParticleSystem>();
	}

	private void Start()
	{
		anim.SetInteger("char_type", 7);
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
		bat_particle.Play();
		bat_hit_count = 0;
		bat_count = 0;
		in_skill = true;
		for (int i = -3; i < 3; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet_bat);
			if (c_level > 4)
			{
				gameObject.GetComponent<BulletBat>().damage = 3;
			}
			gameObject.GetComponent<BulletBat>().source_object = base.gameObject;
			gameObject.GetComponent<BulletBat>().move_angle = base.transform.eulerAngles.z + (float)(i * 60);
			gameObject.transform.parent = MapManager.GetInstance().room_tf;
			gameObject.transform.position = base.transform.position;
			if (i < 0)
			{
				gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		RGMusicManager.GetInstance().PlayEffect(clip_skill);
	}

	public override void RoleSkillEnd()
	{
		if (bat_hit_count / 3 > 0)
		{
			role_attribute.hp += bat_hit_count / 3;
			RGGameManager.GetInstance().ShowTextHp(base.transform.position, bat_hit_count / 3, 2.5f, "player");
			if (role_attribute.hp > role_attribute.max_hp)
			{
				role_attribute.hp = role_attribute.max_hp;
			}
			RGGameManager.GetInstance().UpdateHpBar(role_attribute.hp, role_attribute.max_hp);
			GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect01);
			gameObject.transform.position = base.transform.position;
			gameObject.transform.parent = base.transform;
		}
		in_skill = false;
		this_skill_time = 0f;
	}

	public void BatBack(bool has_hit)
	{
		bat_count++;
		if (has_hit)
		{
			bat_hit_count++;
		}
		if (bat_count == 6)
		{
			RoleSkillEnd();
		}
	}
}
