using UnityEngine;

public class Gun010 : RGWeapon, WeaponInterface
{
	public float destory_time = 6f;

	public Vector3 target_offset;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
	}

	public void Attack()
	{
		if (RGGameManager.GetInstance().temp_objects_parent.Find(bullet.name) == null)
		{
			GameObject gameObject = Object.Instantiate(bullet, gun_point.position, Quaternion.identity) as GameObject;
			gameObject.GetComponent<BulletFollow>().UpdateAttribute(controller.gameObject, atk, destory_time, can_through, repel, critical + controller.role_attribute.critical);
			gameObject.GetComponent<BulletFollow>().target_obj = controller.transform;
			gameObject.GetComponent<BulletFollow>().target_offset = target_offset;
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.name = bullet.name;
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
		else
		{
			RGGameManager.GetInstance().temp_objects_parent.Find(bullet.name).GetComponent<BulletFollow>().ReSetDestoryTime();
		}
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
	}

	public override void StartUseWeapon()
	{
		if (has_effect)
		{
			base.transform.GetComponentInChildren<ParticleSystem>().Play();
		}
		anim.SetTrigger("start");
	}

	public override void DropWeapon()
	{
		anim.SetTrigger("stop");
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
