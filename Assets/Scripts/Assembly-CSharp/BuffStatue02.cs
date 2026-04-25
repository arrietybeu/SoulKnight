using UnityEngine;

public class BuffStatue02 : BuffStatue
{
	public GameObject bullet;

	public GameObject smoke_effect;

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
			GameObject gameObject2 = Object.Instantiate(smoke_effect, base.transform.position, Quaternion.identity) as GameObject;
			gameObject.GetComponent<RGPetController>().SetMaster(base.transform.parent);
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
			this_time = 0f;
			buff_img.enabled = false;
		}
	}
}
