using UnityEngine;

public class RGBTExplode : RGBulletTrigger
{
	public GameObject explode_obj;

	public bool has_effect;

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		if (other.gameObject.CompareTag("Wall"))
		{
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.CompareTag("Body_E") && camp != 1)
		{
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.CompareTag("Body_P") && camp != 0)
		{
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.CompareTag("Pet") && camp != 0)
		{
			flag = true;
			need_destory = true;
		}
		else if (other.gameObject.CompareTag("Box"))
		{
			flag = true;
			need_destory = true;
		}
		if (!flag)
		{
			return;
		}
		GameObject gameObject = Object.Instantiate(hit_object);
		gameObject.transform.position = base.transform.position;
		gameObject.transform.localScale = base.transform.localScale;
		if (!need_destory)
		{
			return;
		}
		ExplodeStart();
		if (destory_parent)
		{
			Object.Destroy(base.transform.parent.gameObject);
			return;
		}
		if (stop_parent)
		{
			base.transform.parent.GetComponent<RGBullet>().StopBullet();
		}
		if (has_effect)
		{
			base.transform.parent.GetComponent<ParticleSystem>().Stop();
		}
		Object.Destroy(base.gameObject);
	}

	private void ExplodeStart()
	{
		GameObject gameObject = Object.Instantiate(explode_obj);
		gameObject.GetComponent<Explode>().damage = damage;
		gameObject.GetComponent<OffensiveInterface>().SetSourceObject(the_bullet.source_objcet);
		gameObject.transform.parent = MapManager.GetInstance().room_tf;
		gameObject.transform.position = base.transform.position;
	}
}
