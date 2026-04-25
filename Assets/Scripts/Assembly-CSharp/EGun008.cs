using UnityEngine;

public class EGun008 : RGEWeapon, WeaponInterface
{
	public GameObject atk2_bullet;

	public int atk2_damage;

	public GameObject aim;

	private GameObject the_aim;

	private int atk_type;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		controller = base.transform.parent.parent.parent.GetComponent<RGEController>();
	}

	public override void SetAttackTrigger()
	{
		if (activate)
		{
			atk_type = Random.Range(0, 2);
			controller.SetTapAtk();
			controller.weapon_lock_target = false;
			controller.shooting = true;
			if (atk_type == 1)
			{
				the_aim = Object.Instantiate(aim, gun_point.position, Quaternion.identity) as GameObject;
				the_aim.transform.parent = gun_point;
				the_aim.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			}
			Invoke("Shoot", 0.6f);
			controller.role_attribute.speed_rate -= 0.3f;
		}
	}

	private void Shoot()
	{
		if (the_aim != null)
		{
			Object.Destroy(the_aim);
		}
		anim.SetTrigger("atk_t");
		Invoke("EndShoot", 0.5f);
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
	}

	private void EndShoot()
	{
		controller.weapon_lock_target = true;
		controller.shooting = false;
		controller.role_attribute.speed_rate += 0.3f;
	}

	public void Attack()
	{
		if (atk_type == 0)
		{
			float num = Random.Range(-deviation, deviation);
			GameObject gameObject = Object.Instantiate(bullet);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, atk, bullet_speed, can_through, repel);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = gun_point.position;
			if (facing < 0)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z + num);
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + num);
			}
		}
		else
		{
			float num2 = Random.Range(-deviation, deviation);
			GameObject gameObject2 = Object.Instantiate(atk2_bullet);
			gameObject2.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject2.transform.position = gun_point.position;
			if (facing < 0)
			{
				gameObject2.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z + num2);
			}
			else
			{
				gameObject2.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + num2);
			}
			gameObject2.GetComponent<RGShortLaser>().UpdateAttribute(controller.gameObject, atk2_damage, repel, 0);
		}
	}
}
