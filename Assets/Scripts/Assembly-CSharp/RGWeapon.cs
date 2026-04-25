using I2.Loc;
using UnityEngine;

public class RGWeapon : MonoBehaviour, ItemInterface
{
	public AudioClip audio_clip;

	public bool activate = true;

	public int item_level;

	public int item_value = 20;

	public int atk = 1;

	public float repel = 3f;

	public float bullet_speed = 24f;

	public int critical;

	public int deviation = 5;

	public int consume = 1;

	public bool can_through;

	public GameObject bullet;

	protected Transform gun_point;

	protected RGController controller;

	protected Animator anim;

	public bool need_lock = true;

	public bool has_effect;

	private bool has_picked;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
	}

	public virtual void SetAttack(bool value1)
	{
		if (activate && controller.role_attribute.energy >= consume)
		{
			if (value1 && !anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				controller.role_attribute.speed_rate -= 0.1f;
			}
			else if (!value1 && anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				controller.role_attribute.speed_rate += 0.1f;
			}
		}
		else
		{
			RGGameManager.GetInstance().ShowTextTalk("...", 2.5f, 1f, 0);
		}
	}

	public void SetController(RGController controller)
	{
		this.controller = controller;
		if (controller != null)
		{
			has_picked = true;
			HideBoxCollider();
		}
	}

	public virtual void StartUseWeapon()
	{
		if (has_effect)
		{
			base.transform.GetComponentInChildren<ParticleSystem>().Play();
		}
	}

	public virtual void StopWeapon()
	{
		anim.SetTrigger("stop");
		anim.SetBool("atk_b", false);
		if (has_effect)
		{
			base.transform.GetComponentInChildren<ParticleSystem>().Stop();
		}
	}

	public void ShowBoxCollider()
	{
		base.transform.GetComponent<BoxCollider2D>().enabled = true;
	}

	public void HideBoxCollider()
	{
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
	}

	public void ItemTrigger(RGController controller)
	{
		this.controller = controller;
		if (!has_picked)
		{
			if (PlayerPrefs.GetInt("score_" + base.gameObject.name, 0) == 0)
			{
				PlayerPrefs.SetInt("achievement_weapon", PlayerPrefs.GetInt("achievement_weapon", 0) + 1);
				if (PlayerPrefs.GetInt("score_" + base.gameObject.name, 0) == 120)
				{
					RGGameProcess.GetInstance().GetAchievement("CgkIkLDp6O4CEAIQAg");
				}
			}
			PlayerPrefs.SetInt("score_" + base.gameObject.name, PlayerPrefs.GetInt("score_" + base.gameObject.name, 0) + 1);
			RoleAttribute role_attribute = controller.role_attribute;
			role_attribute.energy += 20;
			if (role_attribute.energy > role_attribute.max_energy)
			{
				role_attribute.energy = role_attribute.max_energy;
			}
			RGGameManager.GetInstance().UpdateEnergyBar(role_attribute.energy, role_attribute.max_energy);
			has_picked = true;
		}
		controller.PickUpItem(base.transform);
		RGGameManager.GetInstance().HideObjectInfo();
		RGGameManager.GetInstance().HideItemInfo();
		RGMusicManager.GetInstance().PlayEffect(9);
		controller.SetItemtf(null);
	}

	public float GetFixedAngle()
	{
		return controller.fixed_angle;
	}

	public virtual void MakeConsume()
	{
	}

	public int GetItemValue()
	{
		return item_value;
	}

	public string GetItemName()
	{
		return ScriptLocalization.Get("weapon/" + base.gameObject.name);
	}

	public void ShowItemInfo()
	{
		int[] value = new int[4] { 5, 3, 4, 6 };
		string[] value2 = new string[4]
		{
			string.Empty + atk,
			string.Empty + consume,
			string.Empty + critical,
			string.Empty + deviation
		};
		RGGameManager.GetInstance().ShowItemInfo(value, value2);
	}

	public int GetItemLevel()
	{
		return item_level;
	}

	public void PlayerIn(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 1f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("weapon/" + base.gameObject.name), item_level);
			ShowItemInfo();
		}
	}

	public virtual void DropWeapon()
	{
	}

	public void PlayerOut(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P") && other.GetComponent<RGController>().CompareItem(base.transform))
		{
			other.GetComponent<RGController>().SetItemtf(null);
			RGGameManager.GetInstance().HideObjectInfo();
			RGGameManager.GetInstance().HideItemInfo();
		}
	}
}
