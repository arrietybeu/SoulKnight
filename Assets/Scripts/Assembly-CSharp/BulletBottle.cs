using UnityEngine;

public class BulletBottle : RGBulletTrigger
{
	public GameObject bullet;

	public AudioClip audio_clip;

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		if (other.gameObject.tag.Equals("Wall"))
		{
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.tag.Equals("Body_E") && camp != 1)
		{
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.tag.Equals("Box"))
		{
			flag = true;
			need_destory = true;
		}
		if (flag)
		{
			GameObject gameObject = Object.Instantiate(hit_object);
			gameObject.transform.position = base.transform.position;
			gameObject.transform.localScale = base.transform.localScale;
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
			if (need_destory)
			{
				ExplodeStart();
				Object.Destroy(base.transform.parent.gameObject);
			}
		}
	}

	private void ExplodeStart()
	{
		GameObject gameObject = Object.Instantiate(bullet);
		gameObject.transform.position = base.transform.position;
		gameObject.GetComponent<BulletGas>().hit_player = false;
		gameObject.GetComponent<OffensiveInterface>().SetSourceObject(the_bullet.source_objcet);
	}
}
