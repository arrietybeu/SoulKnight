using UnityEngine;

public class EGun005 : RGEWeapon, WeaponInterface
{
	public GameObject aim;

	private GameObject the_aim;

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
			controller.SetTapAtk();
			controller.weapon_lock_target = false;
			the_aim = Object.Instantiate(aim, gun_point.position, Quaternion.identity) as GameObject;
			the_aim.transform.parent = gun_point;
			the_aim.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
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
		controller.role_attribute.speed_rate += 0.3f;
	}

	public void Attack()
	{
		float num = Random.Range(-deviation, deviation);
		GameObject gameObject = Object.Instantiate(bullet);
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
		gameObject.GetComponent<RGShortLaser>().UpdateAttribute(controller.gameObject, atk, repel, 0);
	}
}
