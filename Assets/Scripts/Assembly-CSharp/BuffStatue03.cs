using UnityEngine;

public class BuffStatue03 : BuffStatue
{
	public GameObject bullet;

	public bool player_parent;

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
		if (this_time >= cd)
		{
			GameObject gameObject = Object.Instantiate(bullet, base.transform.position, Quaternion.identity) as GameObject;
			if (player_parent)
			{
				gameObject.transform.parent = base.transform.parent;
			}
			gameObject.GetComponent<OffensiveInterface>().SetSourceObject(base.transform.parent.gameObject);
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
			this_time = 0f;
			buff_img.enabled = false;
		}
	}
}
