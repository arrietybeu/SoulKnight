using UnityEngine;

public class BuffStatue01 : BuffStatue
{
	public GameObject bullet;

	public float speed = 12f;

	public int atk = 3;

	public int count = 4;

	public int angle = 45;

	public bool pierced;

	private void Start()
	{
		this_time = cd;
		buff_img = base.transform.GetComponent<SpriteRenderer>();
	}

	private void Update()
	{
		if (this_time < cd)
		{
			this_time += Time.deltaTime;
			if (this_time >= cd)
			{
				buff_img.enabled = true;
			}
		}
	}

	public override void UseSkill()
	{
		if (!(this_time >= cd))
		{
			return;
		}
		RGController component = base.transform.parent.GetComponent<RGController>();
		for (int i = -count; i <= count; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet, base.transform.position, Quaternion.identity) as GameObject;
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.transform.parent.gameObject, atk, speed, pierced, 3f, 0);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			if (component.GetFacing() > 0)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, component.fixed_angle + (float)(i * angle));
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - component.fixed_angle - (float)(i * angle));
			}
		}
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		this_time = 0f;
		buff_img.enabled = false;
	}
}
