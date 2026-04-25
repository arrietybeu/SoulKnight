using UnityEngine;

public class CreateBulletObject : MonoBehaviour, OffensiveInterface
{
	public AudioClip audip_clip;

	public int atk = 3;

	public float speed = 10f;

	public int critical;

	public int count = 1;

	public int angle = 15;

	public bool pierced;

	public GameObject bullet;

	private GameObject source_object;

	public void SetSourceObject(GameObject value)
	{
		source_object = value;
		Attack();
	}

	public void Attack()
	{
		RGMusicManager.GetInstance().PlayEffect(audip_clip);
		for (int i = -count; i < count; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(source_object, atk, speed, pierced, 3f, critical);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = base.transform.position + new Vector3(0f, 0.5f, 0f);
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + (float)(i * angle));
		}
		Object.Destroy(base.gameObject, 1f);
	}
}
