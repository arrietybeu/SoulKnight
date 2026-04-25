using UnityEngine;

public class RGBulletBuffTrigger : RGBulletTrigger
{
	public GameObject buff;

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
				other.gameObject.GetComponent<RGEController>().GetHurt(damage, the_bullet.source_objcet);
				other.gameObject.GetComponent<RGEController>().GetForce(rigid2d.velocity, num3);
				flag2 = true;
				if (other.gameObject.GetComponent<RGEController>().role_attribute.hp > 0 && other.transform.Find(buff.name) == null)
				{
					RGGameManager.GetInstance().ShowTextInfo(other.transform.position, "Critical!", 1f, 0.2f);
					GameObject gameObject = Object.Instantiate(buff, other.transform.position, Quaternion.identity) as GameObject;
					gameObject.GetComponent<OffensiveInterface>().SetSourceObject(the_bullet.source_objcet);
					gameObject.name = buff.name;
					gameObject.transform.parent = other.transform;
				}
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
			if (other.gameObject.GetComponent<RGController>().role_attribute.hp > 0)
			{
				int num4 = Random.Range(0, 100);
				if (num4 < critical && other.transform.Find(buff.name) == null)
				{
					GameObject gameObject2 = Object.Instantiate(buff, other.transform.position, Quaternion.identity) as GameObject;
					gameObject2.GetComponent<OffensiveInterface>().SetSourceObject(the_bullet.source_objcet);
					gameObject2.name = buff.name;
					gameObject2.GetComponent<RGBuff>().is_enemy = false;
					gameObject2.transform.parent = other.transform;
				}
			}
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
			if (RGGameProcess.GetInstance().buff_master_sword && base.transform.parent.GetComponent<RGBullet>().can_rebound)
			{
				camp = 0;
				the_bullet.SetBulletVelocity(other.transform.right);
				the_bullet.source_objcet = other.transform.parent.GetComponent<RGSword>().source_objcet;
			}
			else
			{
				flag = true;
				need_destory = true;
			}
		}
		if (!flag)
		{
			return;
		}
		GameObject gameObject3 = Object.Instantiate(hit_object, base.transform.position, Quaternion.identity) as GameObject;
		gameObject3.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		if (flag2)
		{
			gameObject3.transform.localScale = new Vector3(2f, 2f, 1f);
			RGMusicManager.GetInstance().PlayEffect(5);
		}
		if (!need_destory)
		{
			return;
		}
		if (destory_parent)
		{
			Object.Destroy(base.transform.parent.gameObject);
			return;
		}
		if (stop_parent)
		{
			base.transform.parent.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
		}
		Object.Destroy(base.gameObject);
	}
}
