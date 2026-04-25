using Com.LuisPedroFonseca.ProCamera2D;
using UnityEngine;

public class RGArrowTrigger : RGBulletTrigger
{
	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		bool flag2 = false;
		if (other.gameObject.CompareTag("Wall"))
		{
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.CompareTag("Body_E") && camp != 1)
		{
			int num = Random.Range(0, 100);
			if (num > critical)
			{
				float num2 = (float)damage * repel;
				if (num2 > 30f)
				{
					num2 = 30f;
				}
				other.gameObject.GetComponent<RGEController>().GetHurt(damage, the_bullet.source_objcet);
				other.gameObject.GetComponent<RGEController>().GetForce(rigid2d.velocity, num2);
			}
			else
			{
				float num3 = (float)damage * repel * 2f;
				if (num3 > 30f)
				{
					num3 = 30f;
				}
				other.gameObject.GetComponent<RGEController>().GetHurt(damage * 2, the_bullet.source_objcet);
				other.gameObject.GetComponent<RGEController>().GetForce(rigid2d.velocity, num3);
				RGGameManager.GetInstance().ShowTextInfo(other.transform.position, "Critical!", 0.5f, 0.2f);
				flag2 = true;
			}
			flag = true;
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
			if (!can_through)
			{
				need_destory = true;
			}
		}
		else if (other.gameObject.CompareTag("Box"))
		{
			other.gameObject.GetComponent<RGBox>().Hit(damage, the_bullet.source_objcet);
			flag = true;
			if (!can_through)
			{
				need_destory = true;
			}
		}
		else if (other.gameObject.CompareTag("Sword") && camp != 0)
		{
			flag = true;
			need_destory = true;
		}
		if (!flag)
		{
			return;
		}
		GameObject gameObject = Object.Instantiate(hit_object, base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		if (flag2)
		{
			ProCamera2DShake.Instance.ShakeUsingPreset("m_shake");
			gameObject.transform.localScale = new Vector3(2f, 2f, 1f);
			RGMusicManager.GetInstance().PlayEffect(5);
		}
		if (need_destory)
		{
			if ((other.gameObject.CompareTag("Body_E") && camp != 1) || (other.gameObject.CompareTag("Body_P") && camp != 0))
			{
				base.transform.GetComponent<BoxCollider2D>().enabled = false;
				base.transform.GetComponent<SpriteRenderer>().sortingLayerName = "Wall";
				the_bullet.StopBullet();
				base.transform.parent.SetParent(other.transform.Find("img"));
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
