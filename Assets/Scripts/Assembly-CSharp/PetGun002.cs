using UnityEngine;

public class PetGun002 : RGPetWeapon, WeaponInterface
{
	public float speed_correction;

	public int count = 1;

	public int angle = 15;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		controller = base.transform.parent.parent.parent.GetComponent<RGPetController>();
	}

	public void Attack()
	{
		for (int i = -count; i <= count; i++)
		{
			float num = Random.Range(-deviation, deviation);
			GameObject gameObject = Object.Instantiate(bullet);
			float the_speed = bullet_speed + Random.Range(0f - speed_correction, speed_correction);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.master_tf.gameObject, atk, the_speed, can_through, repel);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = gun_point.position;
			if (facing < 0)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z + num - (float)(i * angle));
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + num + (float)(i * angle));
			}
			if (fx_play_alone)
			{
				RGMusicManager.GetInstance().PlayEffect(audio_clip);
			}
		}
	}
}
