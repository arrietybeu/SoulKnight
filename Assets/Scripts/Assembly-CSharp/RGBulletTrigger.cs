using UnityEngine;

public class RGBulletTrigger : MonoBehaviour
{
	protected bool need_destory;

	protected int damage = 1;

	protected float repel = 3f;

	protected bool can_through;

	[HideInInspector]
	public int camp;

	[HideInInspector]
	public Rigidbody2D rigid2d;

	[HideInInspector]
	public int critical;

	public GameObject hit_object;

	public bool destory_parent;

	public bool stop_parent;

	protected RGBullet the_bullet;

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
				RGGameManager.GetInstance().ShowTextInfo(other.transform.position, "Critical!", 1f, 0.2f);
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
			if (RGGameProcess.GetInstance().buff_master_sword && base.transform.parent.GetComponent<RGBullet>().can_rebound)
			{
				camp = 0;
				the_bullet.ReboundBullet();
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
		GameObject gameObject = Object.Instantiate(hit_object, base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		if (flag2)
		{
			gameObject.transform.localScale = new Vector3(2f, 2f, 1f);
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
			the_bullet.StopBullet();
		}
		Object.Destroy(base.gameObject);
	}

	public virtual void SetInfo(int damage, int camp, bool can_through, float repel, int critical)
	{
		the_bullet = base.transform.parent.GetComponent<RGBullet>();
		this.damage = damage;
		this.camp = camp;
		this.can_through = can_through;
		this.repel = repel;
		this.critical = critical;
	}
}
