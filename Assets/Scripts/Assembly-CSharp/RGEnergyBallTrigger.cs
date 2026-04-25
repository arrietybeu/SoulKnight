using UnityEngine;

public class RGEnergyBallTrigger : RGBulletTrigger
{
	public bool has_buff;

	public GameObject buff;

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		bool flag2 = false;
		if (other.gameObject.CompareTag("Body_E") && camp != 1)
		{
			int num = Random.Range(0, 100);
			if (num > critical)
			{
				float num2 = (float)damage * repel;
				if (num2 > 30f)
				{
					num2 = 30f;
				}
				other.gameObject.GetComponent<RGEController>().GetHurt(damage, base.transform.parent.gameObject);
				other.gameObject.GetComponent<RGEController>().GetForce(base.transform.TransformDirection(Vector2.right), num2);
			}
			else
			{
				if (has_buff)
				{
					other.gameObject.GetComponent<RGEController>().GetHurt(damage, base.transform.parent.gameObject);
					if (other.gameObject.GetComponent<RGEController>().role_attribute.hp > 0 && other.transform.Find(buff.name) == null)
					{
						RGGameManager.GetInstance().ShowTextInfo(other.transform.position, "Critical!", 1f, 0.2f);
						GameObject gameObject = Object.Instantiate(buff, other.transform.position, Quaternion.identity) as GameObject;
						gameObject.name = buff.name;
						gameObject.transform.parent = other.transform;
					}
				}
				else
				{
					other.gameObject.GetComponent<RGEController>().GetHurt(damage * 2, base.transform.parent.gameObject);
				}
				float num3 = (float)damage * repel * 2f;
				if (num3 > 30f)
				{
					num3 = 30f;
				}
				other.gameObject.GetComponent<RGEController>().GetForce(base.transform.TransformDirection(Vector2.right), num3);
				RGGameManager.GetInstance().ShowTextInfo(other.transform.position, "Critical!", 1f, 0.2f);
				flag2 = true;
			}
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.CompareTag("Body_P") && camp != 0)
		{
			other.gameObject.GetComponent<RGController>().GetForce(base.transform.TransformDirection(Vector2.right), (float)damage * repel);
			other.gameObject.GetComponent<RGController>().GetHurt(damage, base.transform.parent.gameObject);
			if (other.gameObject.GetComponent<RGController>().role_attribute.hp > 0)
			{
				int num4 = Random.Range(0, 100);
				if (num4 < critical && other.transform.Find(buff.name) == null)
				{
					GameObject gameObject2 = Object.Instantiate(buff, other.transform.position, Quaternion.identity) as GameObject;
					gameObject2.name = buff.name;
					gameObject2.GetComponent<RGBuff>().is_enemy = false;
					gameObject2.transform.parent = other.transform;
				}
			}
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.CompareTag("Pet") && camp != 0)
		{
			other.gameObject.GetComponent<RGPetController>().GetForce(base.transform.TransformDirection(Vector2.right), (float)damage * repel);
			other.gameObject.GetComponent<RGPetController>().GetHurt(damage);
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.CompareTag("Box"))
		{
			other.gameObject.GetComponent<RGBox>().Hit(damage, base.transform.parent.gameObject);
			flag = true;
			need_destory = true;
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
		if (need_destory)
		{
			if (camp == 0)
			{
				base.transform.GetComponent<BoxCollider2D>().enabled = false;
				base.transform.GetComponent<SpriteRenderer>().enabled = false;
				Invoke("EndHide", 1.5f);
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	private void EndHide()
	{
		base.transform.GetComponent<BoxCollider2D>().enabled = true;
		base.transform.GetComponent<SpriteRenderer>().enabled = true;
	}

	public override void SetInfo(int damage, int camp, bool can_through, float repel, int critical)
	{
		base.damage = damage;
		base.camp = camp;
		base.can_through = can_through;
		base.repel = repel;
		base.critical = critical;
	}
}
