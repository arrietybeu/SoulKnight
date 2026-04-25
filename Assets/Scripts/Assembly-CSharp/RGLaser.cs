using System;
using UnityEngine;

public class RGLaser : MonoBehaviour
{
	private bool setup;

	public int camp;

	public GameObject hit_object;

	private Transform bullet;

	private Transform end;

	private RGWeapon weapon;

	private Vector2 direction;

	private Animator anim;

	private float rate = 0.2f;

	private int damage = 1;

	private float repel = 3f;

	private GameObject source_objcet;

	private void Awake()
	{
		bullet = base.transform.Find("img/bullet");
		end = base.transform.Find("end");
		anim = base.transform.GetComponent<Animator>();
	}

	private void Start()
	{
		if (!RGMusicManager.GetInstance().open_effect)
		{
			base.transform.GetComponent<AudioSource>().enabled = false;
		}
		Invoke("ShowCollider", 0.4f);
	}

	private void ShowCollider()
	{
		float num = Vector2.Angle(Vector2.right, base.transform.right);
		if (base.transform.right.y < 0f)
		{
			num = 0f - num;
		}
		Vector3 vector = base.transform.position + base.transform.right.normalized * (bullet.localScale.x / 2f);
		RaycastHit2D[] array = Physics2D.BoxCastAll(vector, new Vector2(bullet.localScale.x, bullet.localScale.y), num, Vector2.zero, bullet.localScale.x, (1 << LayerMask.NameToLayer("Body_E")) | (1 << LayerMask.NameToLayer("Obstacle")));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].transform.GetComponent<RGEController>() != null)
			{
				array[i].transform.GetComponent<RGEController>().GetHurt(damage, source_objcet);
				array[i].transform.GetComponent<RGEController>().GetForce(direction, (float)damage * repel);
				GameObject gameObject = UnityEngine.Object.Instantiate(hit_object);
				gameObject.transform.position = array[i].transform.position + new Vector3(0f, 0.5f, 0f);
				gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			}
			else if (array[i].transform.GetComponent<RGBox>() != null)
			{
				array[i].transform.GetComponent<RGBox>().Hit(damage, source_objcet);
				GameObject gameObject2 = UnityEngine.Object.Instantiate(hit_object);
				gameObject2.transform.position = array[i].transform.position + new Vector3(0f, 0.5f, 0f);
				gameObject2.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			}
		}
		weapon.MakeConsume();
		if (anim.GetBool("atk"))
		{
			Invoke("ShowCollider", rate);
		}
	}

	private void Update()
	{
		if (!setup)
		{
			return;
		}
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.z = weapon.GetFixedAngle();
		base.transform.eulerAngles = eulerAngles;
		float f = eulerAngles.z * ((float)Math.PI / 180f);
		direction = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
		if (base.transform.eulerAngles.y > 90f)
		{
			direction.x = 0f - direction.x;
		}
		RaycastHit2D raycastHit2D = Physics2D.Raycast(base.transform.position, direction, 50f, (1 << LayerMask.NameToLayer("Wall")) | (1 << LayerMask.NameToLayer("Door")));
		if (raycastHit2D.collider != null)
		{
			float num = Vector2.Distance(raycastHit2D.point, base.transform.position);
			if (RGGameProcess.GetInstance().buff_master_laser)
			{
				bullet.localScale = new Vector3(num + 0.2f, 2f, 1f);
			}
			else
			{
				bullet.localScale = new Vector3(num + 0.2f, 1f, 1f);
			}
			end.localPosition = new Vector3(num, 0f, 0f);
		}
		else
		{
			bullet.localScale = new Vector3(50f, 1f, 1f);
			end.localPosition = new Vector3(50f, 0f, 0f);
		}
	}

	public void UpdateAttribute(GameObject source_object, int value1, float value2, float value3, RGWeapon value4)
	{
		source_objcet = source_object;
		damage = value1;
		rate = value2;
		repel = value3;
		weapon = value4;
		setup = true;
	}

	public void EndLaser()
	{
		anim.SetBool("atk", false);
	}

	public void DestoryLaser()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
