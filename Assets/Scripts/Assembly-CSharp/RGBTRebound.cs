using UnityEngine;

public class RGBTRebound : RGBulletTrigger
{
	private bool has_rebound;

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		if (other.gameObject.CompareTag("Wall"))
		{
			if (!has_rebound)
			{
				base.transform.parent.GetComponent<RGBullet>().SetBulletVelocity(new Vector2(0f - rigid2d.velocity.x, 0f - rigid2d.velocity.y));
				has_rebound = true;
			}
			else
			{
				flag = true;
				need_destory = true;
			}
		}
		else if (other.gameObject.CompareTag("Body_E") && camp != 1)
		{
			other.gameObject.GetComponent<RGEController>().GetForce(rigid2d.velocity, (float)damage * repel);
			other.gameObject.GetComponent<RGEController>().GetHurt(damage, the_bullet.source_objcet);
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
			if (!has_rebound)
			{
				the_bullet.SetBulletVelocity(new Vector2(0f - rigid2d.velocity.x, 0f - rigid2d.velocity.y));
				has_rebound = true;
			}
			else
			{
				other.gameObject.GetComponent<RGBox>().Hit(damage, the_bullet.source_objcet);
				flag = true;
				if (!can_through)
				{
					need_destory = true;
				}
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
		if (flag)
		{
			GameObject gameObject = Object.Instantiate(hit_object);
			gameObject.transform.position = other.transform.position;
			gameObject.transform.localScale = base.transform.localScale;
			if (need_destory)
			{
				Object.Destroy(base.transform.parent.gameObject);
			}
		}
	}
}
