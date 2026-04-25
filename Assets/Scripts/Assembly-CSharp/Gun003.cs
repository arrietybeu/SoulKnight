using UnityEngine;

public class Gun003 : RGWeapon, WeaponInterface
{
	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
	}

	private void Start()
	{
		if (RGGameProcess.GetInstance().buff_accurate)
		{
			deviation -= 10;
			if (deviation < 0)
			{
				deviation = 0;
			}
		}
	}

	public void Attack()
	{
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		PlayerIn(other);
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		PlayerOut(other);
	}

	public override void SetAttack(bool value1)
	{
		if (activate && controller.role_attribute.energy >= consume)
		{
			if (value1)
			{
				GameObject gameObject = Object.Instantiate(bullet, gun_point.position, Quaternion.identity) as GameObject;
				gameObject.GetComponent<RGLaser>().UpdateAttribute(controller.gameObject, atk, bullet_speed, repel, this);
				gameObject.transform.parent = gun_point;
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			}
			else if (gun_point.childCount > 0)
			{
				gun_point.GetChild(0).GetComponent<RGLaser>().EndLaser();
				activate = false;
				Invoke("TurnActivate", 0.8f);
			}
			if (value1 && !anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				controller.role_attribute.speed_rate -= 0.2f;
			}
			else if (!value1 && anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				controller.role_attribute.speed_rate += 0.2f;
			}
		}
	}

	public override void MakeConsume()
	{
		controller.role_attribute.energy -= consume;
		if (controller.role_attribute.energy < consume)
		{
			if (controller.role_attribute.energy < 0)
			{
				controller.role_attribute.energy = 0;
			}
			anim.SetBool("atk_b", false);
			RGGameManager.GetInstance().ShowTextTalk("...", 2.5f, 1f, 0);
			if (gun_point.childCount > 0)
			{
				gun_point.GetChild(0).GetComponent<RGLaser>().EndLaser();
				activate = false;
				Invoke("TurnActivate", 0.5f);
			}
		}
		RGGameManager.GetInstance().UpdateEnergyBar(controller.role_attribute.energy, controller.role_attribute.max_energy);
	}

	public override void StopWeapon()
	{
		anim.SetTrigger("stop");
		anim.SetBool("atk_b", false);
		if (gun_point.childCount > 0)
		{
			Object.Destroy(gun_point.GetChild(0).gameObject);
		}
		activate = true;
	}

	private void TurnActivate()
	{
		activate = true;
	}
}
