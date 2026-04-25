using UnityEngine;

public class RGSwordBuffTrigger : RGSwordTrigger
{
	public GameObject buff;

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		bool flag2 = false;
		if (other.gameObject.CompareTag("Wall"))
		{
			flag = true;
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
				other.gameObject.GetComponent<RGEController>().GetForce(base.transform.right, num2);
			}
			else
			{
				float num3 = (float)damage * repel * 2f;
				if (num3 > 30f)
				{
					num3 = 30f;
				}
				other.gameObject.GetComponent<RGEController>().GetHurt(damage, the_bullet.source_objcet);
				other.gameObject.GetComponent<RGEController>().GetForce(base.transform.right, num3);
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
		}
		else if (other.gameObject.CompareTag("Body_P") && camp != 0)
		{
			other.gameObject.GetComponent<RGController>().GetHurt(damage, the_bullet.source_objcet);
			other.gameObject.GetComponent<RGController>().GetForce(base.transform.right, (float)damage * repel);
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
		}
		else if (other.gameObject.CompareTag("Pet") && camp != 0)
		{
			other.gameObject.GetComponent<RGPetController>().GetHurt(damage);
			other.gameObject.GetComponent<RGPetController>().GetForce(base.transform.right, (float)damage * repel);
			flag = true;
		}
		else if (other.gameObject.CompareTag("Box"))
		{
			other.gameObject.GetComponent<RGBox>().Hit(damage, the_bullet.source_objcet);
			flag = true;
		}
		if (flag && !other.gameObject.CompareTag("Wall"))
		{
			GameObject gameObject3 = Object.Instantiate(hit_object, other.transform.position, Quaternion.identity) as GameObject;
			gameObject3.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			if (flag2)
			{
				gameObject3.transform.localScale = new Vector3(2f, 2f, 1f);
				RGMusicManager.GetInstance().PlayEffect(5);
			}
		}
	}
}
