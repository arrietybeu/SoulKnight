using UnityEngine;

public class RGSwordTrigger : MonoBehaviour
{
	[HideInInspector]
	public int damage = 1;

	[HideInInspector]
	public float repel = 3f;

	[HideInInspector]
	public int camp;

	public int critical;

	public GameObject hit_object;

	protected RGSword the_bullet;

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
				other.gameObject.GetComponent<RGEController>().GetHurt(damage * 2, the_bullet.source_objcet);
				other.gameObject.GetComponent<RGEController>().GetForce(base.transform.right, num3);
				RGGameManager.GetInstance().ShowTextInfo(other.transform.position, "Critical!", 1f, 0.2f);
				flag2 = true;
			}
			flag = true;
		}
		else if (other.gameObject.CompareTag("Body_P") && camp != 0)
		{
			other.gameObject.GetComponent<RGController>().GetHurt(damage, the_bullet.source_objcet);
			other.gameObject.GetComponent<RGController>().GetForce(base.transform.right, (float)damage * repel);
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
			GameObject gameObject = Object.Instantiate(hit_object, other.transform.position, Quaternion.identity) as GameObject;
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			if (flag2)
			{
				gameObject.transform.localScale = new Vector3(2f, 2f, 1f);
				RGMusicManager.GetInstance().PlayEffect(5);
			}
		}
	}

	public void SetInfo(int value1, int value2, float value4, int value5)
	{
		the_bullet = base.transform.parent.GetComponent<RGSword>();
		damage = value1;
		camp = value2;
		repel = value4;
		critical = value5;
	}
}
