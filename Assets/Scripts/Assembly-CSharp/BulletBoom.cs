using UnityEngine;

public class BulletBoom : MonoBehaviour
{
	public GameObject bullet;

	public float boom_time = 1f;

	private Animator anim;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
	}

	private void Start()
	{
		Invoke("ExplodeStart", boom_time);
		Invoke("SoonExplode", boom_time - 1f);
	}

	private void SoonExplode()
	{
		anim.SetTrigger("play");
	}

	private void ExplodeStart()
	{
		GameObject gameObject = Object.Instantiate(bullet);
		gameObject.transform.position = base.transform.position;
		gameObject.GetComponent<Explode>().damage = 10;
		gameObject.GetComponent<OffensiveInterface>().SetSourceObject(base.gameObject);
		Object.Destroy(base.transform.parent.gameObject);
	}
}
