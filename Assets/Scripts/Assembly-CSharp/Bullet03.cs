using UnityEngine;

public class Bullet03 : RGBullet
{
	private Vector2 initial_velocity;

	private void Awake()
	{
		rigid2d = base.gameObject.GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		if (have_trail)
		{
			base.transform.GetComponent<TrailRenderer>().sortingLayerName = "Character";
			base.transform.GetComponent<TrailRenderer>().sortingOrder = 1;
		}
		if (awake)
		{
			rigid2d.velocity = initial_velocity + (Vector2)base.transform.TransformDirection(Vector2.right) * speed;
			Object.Destroy(base.gameObject, destory_time);
		}
	}

	private void FixedUpdate()
	{
		if (awake && rotate)
		{
			Vector3 eulerAngles = base.transform.eulerAngles;
			eulerAngles.z += pre_angle;
			base.transform.eulerAngles = eulerAngles;
		}
	}

	public void UpdateAttribute(GameObject the_source_object, int value1, float value2, bool value3, float value4, Vector2 value5)
	{
		speed = value2;
		source_objcet = the_source_object;
		initial_velocity = value5;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).name.Equals("b"))
			{
				RGBulletTrigger component = base.transform.GetChild(i).GetComponent<RGBulletTrigger>();
				component.SetInfo(value1, camp, value3, value4, 0);
				component.rigid2d = rigid2d;
			}
		}
	}
}
