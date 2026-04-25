using UnityEngine;

public class RGELaserTrigger : MonoBehaviour
{
	[HideInInspector]
	public int damage = 1;

	[HideInInspector]
	public float repel = 3f;

	[HideInInspector]
	public int camp = 1;

	[HideInInspector]
	public float rate = 0.2f;

	private bool start_hit;

	public GameObject hit_object;

	[HideInInspector]
	public GameObject source_objcet;

	private void Start()
	{
		Invoke("StartHit", 0.4f);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (start_hit)
		{
			bool flag = false;
			if (other.gameObject.CompareTag("Wall"))
			{
				flag = true;
			}
			else if (other.gameObject.CompareTag("Body_P") && camp != 0)
			{
				other.gameObject.GetComponent<RGController>().GetHurt(damage, source_objcet);
				flag = true;
			}
			else if (other.gameObject.CompareTag("Pet") && camp != 0)
			{
				other.gameObject.GetComponent<RGPetController>().GetHurt(damage);
				flag = true;
			}
			else if (other.gameObject.CompareTag("Box"))
			{
				other.gameObject.GetComponent<RGBox>().Hit(damage, source_objcet);
				flag = true;
			}
			if (flag)
			{
				GameObject gameObject = Object.Instantiate(hit_object);
				gameObject.transform.position = other.transform.position;
			}
		}
	}

	private void StartHit()
	{
		start_hit = true;
	}

	public void EndLaser()
	{
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
	}
}
