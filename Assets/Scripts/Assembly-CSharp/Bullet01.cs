using UnityEngine;

public class Bullet01 : RGBullet
{
	private void Awake()
	{
		rigid2d = base.gameObject.GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		if (have_trail)
		{
			base.transform.GetComponent<TrailRenderer>().sortingLayerName = "Wall";
			base.transform.GetComponent<TrailRenderer>().sortingOrder = 0;
		}
		if (awake)
		{
			rigid2d.velocity = base.transform.TransformDirection(Vector2.right) * speed;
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
}
