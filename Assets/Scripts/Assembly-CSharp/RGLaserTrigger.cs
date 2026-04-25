using UnityEngine;

public class RGLaserTrigger : MonoBehaviour
{
	[HideInInspector]
	public int damage = 1;

	[HideInInspector]
	public float repel = 3f;

	[HideInInspector]
	public int camp;

	[HideInInspector]
	public float rate = 0.2f;

	[HideInInspector]
	public Vector2 direction;

	[HideInInspector]
	public RGWeapon weapon;

	private bool can_hit = true;

	private bool next_frame;

	private bool in_atk = true;

	public GameObject hit_object;

	[HideInInspector]
	public GameObject source_objcet;

	private void Start()
	{
	}

	private void ShowCollider()
	{
		can_hit = true;
		next_frame = false;
		if (in_atk)
		{
			Invoke("ShowCollider", rate);
		}
	}

	private void FixedUpdate()
	{
		if (can_hit)
		{
			if (next_frame)
			{
				can_hit = false;
			}
			else
			{
				next_frame = true;
			}
			weapon.MakeConsume();
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (can_hit)
		{
			Debug.Log("hit");
			bool flag = false;
			if (other.gameObject.CompareTag("Wall"))
			{
				flag = true;
			}
			else if (other.gameObject.CompareTag("Body_E") && camp != 1)
			{
				other.gameObject.GetComponent<RGEController>().GetHurt(damage, source_objcet);
				other.gameObject.GetComponent<RGEController>().GetForce(direction, (float)damage * repel);
				flag = true;
			}
			else if (other.gameObject.CompareTag("Body_P") && camp != 0)
			{
				other.gameObject.GetComponent<RGController>().GetHurt(damage, source_objcet);
				other.gameObject.GetComponent<RGController>().GetForce(direction, (float)damage * repel);
				flag = true;
			}
			else if (other.gameObject.CompareTag("Pet") && camp != 0)
			{
				other.gameObject.GetComponent<RGPetController>().GetHurt(damage);
				other.gameObject.GetComponent<RGPetController>().GetForce(direction, (float)damage * repel);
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
				gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			}
			can_hit = false;
			weapon.MakeConsume();
		}
	}

	public void EndLaser()
	{
		in_atk = false;
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
	}
}
