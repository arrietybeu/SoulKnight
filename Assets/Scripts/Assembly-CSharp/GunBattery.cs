using UnityEngine;

public class GunBattery : RGPetWeapon, WeaponInterface
{
	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		controller = base.transform.parent.parent.parent.GetComponent<RGPetController>();
	}

	public void Attack()
	{
		float num = Random.Range(-deviation, deviation);
		GameObject gameObject = Object.Instantiate(bullet);
		gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.master_tf.gameObject, atk, bullet_speed, can_through, repel);
		gameObject.transform.parent = MapManager.GetInstance().room_tf;
		gameObject.transform.position = gun_point.position;
		if (facing > 0)
		{
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, gun_point.eulerAngles.z + num);
		}
		else
		{
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 180f - gun_point.eulerAngles.z - num);
		}
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
	}
}
