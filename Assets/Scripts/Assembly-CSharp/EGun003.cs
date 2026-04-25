using UnityEngine;

public class EGun003 : RGEWeapon, WeaponInterface
{
	public int count = 1;

	public int angle = 15;

	public float time_interval;

	private int index;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		controller = base.transform.parent.parent.parent.GetComponent<RGEController>();
	}

	public void Attack()
	{
		index = 0;
		CreateBullet();
		controller.role_attribute.speed_rate -= 0.5f;
		if (fx_play_alone)
		{
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
		}
	}

	public void CreateBullet()
	{
		float num = Random.Range(-deviation, deviation);
		GameObject gameObject = Object.Instantiate(bullet);
		gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, atk, bullet_speed, can_through, repel);
		gameObject.transform.parent = MapManager.GetInstance().room_tf;
		gameObject.transform.position = gun_point.position;
		if (facing > 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + num + (float)(index * angle));
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z - num - (float)(index * angle));
		}
		index++;
		if (index <= count)
		{
			Invoke("CreateBullet", time_interval);
		}
		else
		{
			controller.role_attribute.speed_rate += 0.5f;
		}
	}
}
