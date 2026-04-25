using UnityEngine;

public class RGBDelayDivision : RGBullet
{
	public float delay_time = 1f;

	public AudioClip c_audio_clip;

	public int c_count = 1;

	public int c_angle = 15;

	public int c_atk = 2;

	public GameObject c_bullet;

	public float c_bullet_speed = 6f;

	private void Awake()
	{
		rigid2d = base.gameObject.GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		if (RGGameProcess.GetInstance().buff_master_shotgun)
		{
			c_count++;
		}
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
		Invoke("Division", delay_time);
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

	private void Division()
	{
		RGMusicManager.GetInstance().PlayEffect(c_audio_clip);
		for (int i = -c_count; i < c_count; i++)
		{
			GameObject gameObject = Object.Instantiate(c_bullet, base.transform.position, Quaternion.identity) as GameObject;
			gameObject.GetComponent<RGBullet>().UpdateAttribute(source_objcet, c_atk, c_bullet_speed, false, 3f);
			gameObject.transform.parent = MapManager.GetInstance().room_tf;
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + (float)(i * c_angle));
		}
		Object.Destroy(base.gameObject);
	}
}
