using UnityEngine;

public class EGun006 : RGEWeapon, WeaponInterface
{
	public GameObject[] atk2_bullets;

	public GameObject atk3_bullet;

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
			anim.SetTrigger("atk_t");
		}
	}

	public void Attack()
	{
		int num = Random.Range(0, 100);
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		if (num < 25)
		{
			for (int i = -9; i < 9; i++)
			{
				GameObject gameObject = Object.Instantiate(bullet);
				gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, 4, 8f, false, 3f);
				gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
				gameObject.transform.position = gun_point.position;
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, i * 20);
			}
		}
		else if (num < 50)
		{
			float num2 = Random.Range(-deviation, deviation);
			GameObject gameObject2 = Object.Instantiate(atk2_bullets[Random.Range(0, atk2_bullets.Length)]);
			gameObject2.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, 2, 7f, false, 3f);
			gameObject2.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject2.transform.position = gun_point.position;
			if (facing < 0)
			{
				gameObject2.transform.eulerAngles = new Vector3(0f, 0f, 180f - controller.fixed_angle + num2);
			}
			else
			{
				gameObject2.transform.eulerAngles = new Vector3(0f, 0f, controller.fixed_angle + num2);
			}
		}
		else if (num < 75)
		{
			for (int j = -2; j < 2; j++)
			{
				GameObject gameObject3 = Object.Instantiate(atk3_bullet);
				gameObject3.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, 3, 6f, false, 3f);
				gameObject3.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
				gameObject3.transform.position = gun_point.position;
				gameObject3.transform.eulerAngles = new Vector3(0f, 0f, j * 90);
			}
		}
		else
		{
			controller.InstantMove();
		}
	}
}
