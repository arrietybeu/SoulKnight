using UnityEngine;

public class Gun011 : RGWeapon, WeaponInterface
{
	public AudioClip clip_end_shoot;

	public GameObject bullet_end;

	private bool shoot_end;

	public float shoot_end_time = 2f;

	public int end_shoot_atk = 4;

	public float end__shoot_speed = 40f;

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

	public override void SetAttack(bool value1)
	{
		if (activate && controller.role_attribute.energy >= consume)
		{
			if (value1 && !anim.GetBool("atk_b"))
			{
				shoot_end = false;
				Invoke("TurnEndShoot", shoot_end_time);
				controller.role_attribute.speed_rate -= 0.1f;
				anim.SetBool("atk_b", value1);
			}
			else if (!value1 && anim.GetBool("atk_b"))
			{
				CancelInvoke("TurnEndShoot");
				if (shoot_end)
				{
					CreateEndShootBullet();
				}
				anim.SetBool("atk_b", value1);
				controller.role_attribute.speed_rate += 0.1f;
			}
		}
		else
		{
			RGGameManager.GetInstance().ShowTextTalk("...", 2.5f, 1f, 0);
		}
	}

	public void Attack()
	{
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
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		PlayerIn(other);
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		PlayerOut(other);
	}

	private void CreateEndShootBullet()
	{
		float num = (float)deviation + (float)deviation * controller.role_attribute.deviation;
		float num2 = Random.Range(0f - num, num);
		GameObject gameObject = Object.Instantiate(bullet_end, gun_point.position, Quaternion.identity) as GameObject;
		gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, end_shoot_atk, end__shoot_speed, can_through, repel, critical + controller.role_attribute.critical);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		if (controller.GetFacing() < 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z + num2);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + num2);
		}
		RGMusicManager.GetInstance().PlayEffect(clip_end_shoot);
	}

	private void TurnEndShoot()
	{
		shoot_end = true;
	}
}
