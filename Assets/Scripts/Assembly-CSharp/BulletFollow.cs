using UnityEngine;

public class BulletFollow : RGBullet
{
	[HideInInspector]
	public Transform target_obj;

	[HideInInspector]
	public Vector3 target_offset;

	private void Awake()
	{
		rigid2d = base.gameObject.GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		if (awake)
		{
			rigid2d.velocity = base.transform.TransformDirection(Vector2.right) * speed;
		}
	}

	private void FixedUpdate()
	{
		base.transform.position = target_obj.position + target_offset;
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.z += pre_angle;
		base.transform.eulerAngles = eulerAngles;
		if (camp != 0 && target_obj != null && target_obj.GetComponent<RGEController>().dead)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public override void UpdateAttribute(GameObject source_object, int value1, float value2, bool value3, float value4, int value5)
	{
		source_objcet = source_object;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).name.Equals("b"))
			{
				RGBulletTrigger component = base.transform.GetChild(i).GetComponent<RGBulletTrigger>();
				component.SetInfo(value1, camp, value3, value4, value5);
			}
		}
		Invoke("DestoryObject", destory_time);
	}

	public void ReSetDestoryTime()
	{
		CancelInvoke("DestoryObject");
		Invoke("DestoryObject", destory_time);
	}

	private void DestoryObject()
	{
		Object.Destroy(base.gameObject);
	}
}
