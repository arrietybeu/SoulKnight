using UnityEngine;

public class Gun008 : RGWeapon, WeaponInterface
{
	public int count = 3;

	public float delay = 0.1f;

	private int index;

	private bool in_atk;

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
				critical -= deviation;
				deviation = 0;
			}
		}
		if (RGGameProcess.GetInstance().buff_master_gun)
		{
			critical += 10;
		}
	}

	public void Attack()
	{
		if (in_atk)
		{
			return;
		}
		index = 0;
		in_atk = true;
		CreateBullet();
		controller.role_attribute.energy -= consume;
		if (controller.role_attribute.energy < consume)
		{
			if (controller.role_attribute.energy < 0)
			{
				controller.role_attribute.energy = 0;
			}
			anim.SetBool("atk_b", false);
			RGGameManager.GetInstance().ShowTextTalk("...", 2.5f, 1f, 0);
			controller.role_attribute.speed_rate += 0.1f;
		}
		RGGameManager.GetInstance().UpdateEnergyBar(controller.role_attribute.energy, controller.role_attribute.max_energy);
	}

	private void CreateBullet()
	{
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		float num = (float)deviation + (float)deviation * controller.role_attribute.deviation;
		float num2 = Random.Range(0f - num, num);
		GameObject gameObject = Object.Instantiate(bullet, gun_point.position, Quaternion.identity) as GameObject;
		gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, atk, bullet_speed, can_through, repel, critical + controller.role_attribute.critical);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		if (controller.GetFacing() < 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z + num2);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + num2);
		}
		index++;
		if (index < count)
		{
			Invoke("CreateBullet", delay);
		}
		else
		{
			in_atk = false;
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		PlayerIn(other);
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		PlayerOut(other);
	}
}
