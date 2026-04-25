using UnityEngine;

public class RGSBullet01 : RGBullet
{
	public GameObject bullet;

	public int count = 1;

	public int angle = 15;

	public float child_rate = 0.1f;

	public int child_bullet_damage = 3;

	public float child_bullet_speed = 8f;

	public bool this_parent = true;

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
			rigid2d.velocity = base.transform.TransformDirection(Vector2.right) * speed;
			Object.Destroy(base.gameObject, destory_time);
		}
		CreateBullet();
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

	private void CreateBullet()
	{
		for (int i = -count; i < count; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet, base.transform.position, Quaternion.identity) as GameObject;
			gameObject.GetComponent<Bullet03>().UpdateAttribute(source_objcet, child_bullet_damage, child_bullet_speed, false, 3f, rigid2d.velocity);
			if (this_parent)
			{
				gameObject.transform.parent = base.transform;
			}
			else
			{
				gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			}
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + (float)(i * angle));
		}
		Invoke("CreateBullet", child_rate);
	}

	public override void UpdateAttribute(GameObject source_object, int damage, float speed, bool can_through, float repel)
	{
		base.speed = speed;
		source_objcet = source_object;
		RGBulletTrigger component = base.transform.GetChild(0).GetComponent<RGBulletTrigger>();
		component.SetInfo(damage, camp, can_through, repel, 0);
	}

	public override void StopBullet()
	{
		rigid2d.velocity = new Vector2(0f, 0f);
		rigid2d.isKinematic = true;
		awake = false;
		CancelInvoke();
	}
}
