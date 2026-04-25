using UnityEngine;

public class RGBTDivision : RGBulletTrigger
{
	public AudioClip audio_clip;

	public int count = 1;

	public int angle = 15;

	public int atk = 2;

	public GameObject bullet;

	public float bullet_speed = 6f;

	private Transform e_point;

	private void Start()
	{
		e_point = base.transform.Find("e_point");
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		if (other.gameObject.CompareTag("Wall"))
		{
			flag = true;
			need_destory = true;
			Division();
		}
		else if (other.gameObject.CompareTag("Body_E") && camp != 1)
		{
			other.gameObject.GetComponent<RGEController>().GetForce(rigid2d.velocity, (float)damage * repel);
			other.gameObject.GetComponent<RGEController>().GetHurt(damage, the_bullet.source_objcet);
			flag = true;
			Division();
			if (!can_through)
			{
				need_destory = true;
			}
		}
		else if (other.gameObject.CompareTag("Body_P") && camp != 0)
		{
			other.gameObject.GetComponent<RGController>().GetForce(rigid2d.velocity, (float)damage * repel);
			other.gameObject.GetComponent<RGController>().GetHurt(damage, the_bullet.source_objcet);
			flag = true;
			Division();
			if (!can_through)
			{
				need_destory = true;
			}
		}
		else if (other.gameObject.CompareTag("Pet") && camp != 0)
		{
			other.gameObject.GetComponent<RGPetController>().GetForce(rigid2d.velocity, (float)damage * repel);
			other.gameObject.GetComponent<RGPetController>().GetHurt(damage);
			flag = true;
			Division();
			if (!can_through)
			{
				need_destory = true;
			}
		}
		else if (other.gameObject.CompareTag("Box"))
		{
			other.gameObject.GetComponent<RGBox>().Hit(damage, the_bullet.source_objcet);
			flag = true;
			Division();
			if (!can_through)
			{
				need_destory = true;
			}
		}
		else if (other.gameObject.CompareTag("Sword") && camp != 0)
		{
			flag = true;
			need_destory = true;
			Division();
		}
		if (flag)
		{
			GameObject gameObject = Object.Instantiate(hit_object);
			gameObject.transform.position = e_point.position;
			gameObject.transform.localScale = base.transform.localScale;
			if (need_destory)
			{
				Object.Destroy(base.transform.gameObject);
			}
		}
	}

	private void Division()
	{
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		for (int i = -count; i < count; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(the_bullet.source_objcet, atk, bullet_speed, false, repel);
			gameObject.transform.parent = MapManager.GetInstance().room_tf;
			gameObject.transform.position = e_point.position;
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + (float)(i * angle));
		}
	}
}
