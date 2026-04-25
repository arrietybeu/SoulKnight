using UnityEngine;

public class RGBullet : MonoBehaviour
{
	public float speed = 10f;

	[HideInInspector]
	public Rigidbody2D rigid2d;

	public int camp;

	public float destory_time = 5f;

	public bool have_trail;

	public bool rotate;

	public float pre_angle = 1.5f;

	public bool awake = true;

	public bool can_rebound = true;

	[HideInInspector]
	public GameObject source_objcet;

	public virtual void UpdateAttribute(GameObject source_object, int damage, float the_speed, bool can_through, float repel)
	{
		if (camp == 1 && RGGameProcess.GetInstance().buff_pick_far)
		{
			the_speed *= 0.8f;
		}
		UpdateAttribute(source_object, damage, the_speed, can_through, repel, 0);
	}

	public virtual void UpdateAttribute(GameObject the_source_object, int damage, float speed, bool can_through, float repel, int critical)
	{
		this.speed = speed;
		source_objcet = the_source_object;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).name.Equals("b"))
			{
				RGBulletTrigger component = base.transform.GetChild(i).GetComponent<RGBulletTrigger>();
				component.SetInfo(damage, camp, can_through, repel, critical);
				component.rigid2d = rigid2d;
			}
		}
	}

	public virtual void SetAwakeTrue()
	{
		awake = true;
		rigid2d.isKinematic = false;
		base.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
		rigid2d.velocity = base.transform.TransformDirection(Vector2.right) * speed;
		Object.Destroy(base.gameObject, destory_time);
	}

	public virtual void StopBullet()
	{
		rigid2d.velocity = new Vector2(0f, 0f);
		rigid2d.isKinematic = true;
		awake = false;
	}

	public void SetBulletVelocity(Vector3 value)
	{
		base.transform.right = value;
		rigid2d.velocity = value.normalized * speed;
	}

	public virtual void ReboundBullet()
	{
		base.transform.right = -base.transform.right;
		rigid2d.velocity = -rigid2d.velocity;
	}
}
