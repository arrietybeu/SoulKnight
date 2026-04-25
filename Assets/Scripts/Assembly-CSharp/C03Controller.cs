using Com.LuisPedroFonseca.ProCamera2D;
using UnityEngine;

public class C03Controller : RGController
{
	public GameObject thunder;

	private void Awake()
	{
		AwakeController();
	}

	private void Start()
	{
		anim.SetInteger("char_type", 3);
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
		if (awake && SkillReady() && !in_skill)
		{
			if (base.transform.Find("buff_statue") != null)
			{
				base.transform.Find("buff_statue").GetComponent<BuffStatue>().UseSkill();
			}
			in_skill = true;
			anim.SetTrigger("skill");
			Invoke("CreateTunder", 0.4f);
			RGMusicManager.GetInstance().PlayEffect(clip_skill);
		}
	}

	private void CreateTunder()
	{
		bool flag = false;
		Transform transform = base.transform;
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 14f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
		if (array.Length > 0)
		{
			float num = 100f;
			for (int i = 0; i < array.Length; i++)
			{
				float num2 = Vector2.Distance(array[i].transform.position, base.transform.position);
				Vector2 end = base.transform.position;
				Vector2 start = array[i].transform.position;
				end.y += 0.5f;
				start.y += 0.5f;
				if (num2 < num && !Physics2D.Linecast(start, end, 1 << LayerMask.NameToLayer("Wall")))
				{
					num = num2;
					transform = array[i].transform;
					flag = true;
				}
			}
		}
		if (flag && RGGameManager.GetInstance().game_state == 1)
		{
			ProCamera2DShake.Instance.ShakeUsingPreset("l_shake");
			GameObject gameObject = Object.Instantiate(thunder);
			gameObject.transform.position = transform.position;
			gameObject.GetComponent<BulletThunder>().StartThunder(c_level > 4, transform, 6);
			gameObject.GetComponent<BulletThunder>().source_object = base.gameObject;
		}
		RoleSkillEnd();
	}

	public override void RoleSkillEnd()
	{
		hand.transform.gameObject.SetActive(true);
		in_skill = false;
		this_skill_time = 0f;
	}

	protected override void DeadChild()
	{
		in_skill = false;
		this_skill_time = 0f;
	}
}
