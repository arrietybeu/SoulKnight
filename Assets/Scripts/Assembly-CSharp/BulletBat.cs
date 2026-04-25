using System;
using UnityEngine;

public class BulletBat : MonoBehaviour
{
	public AudioClip audio_clip;

	private float speed = 6f;

	private Rigidbody2D rigid2d;

	private int state;

	private Transform target;

	private bool has_hit;

	public float move_angle;

	public int damage = 2;

	public GameObject hit_object;

	[HideInInspector]
	public GameObject source_object;

	private void Awake()
	{
		rigid2d = base.gameObject.GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		rigid2d.velocity = new Vector2(base.transform.localScale.x * speed * Mathf.Cos(move_angle), base.transform.localScale.x * speed * Mathf.Sin(move_angle));
		Invoke("FindTarget", 0.5f);
	}

	private void FixedUpdate()
	{
		if (state == 1)
		{
			if (target.GetComponent<RGEController>().role_attribute.hp <= 0)
			{
				FindTarget();
				return;
			}
			Vector2 vector = (target.position - base.transform.position).normalized;
			Vector2 normalized = rigid2d.velocity.normalized;
			float num = Vector2.Angle(vector, normalized);
			if (num > 180f)
			{
				num -= 360f;
			}
			if (Mathf.Abs(num) > 5f)
			{
				move_angle += num * 0.1f;
			}
			else
			{
				state = 3;
			}
			float f = move_angle * (float)Math.PI / 180f;
			rigid2d.velocity = new Vector2(speed * Mathf.Cos(f), speed * Mathf.Sin(f));
			if (Vector2.Distance(base.transform.position, target.position) < 1f && !has_hit)
			{
				target.GetComponent<RGEController>().GetHurt(damage, source_object);
				target.GetComponent<RGEController>().GetForce(rigid2d.velocity, 9f);
				RGMusicManager.GetInstance().PlayEffect(audio_clip);
				has_hit = true;
				state = 2;
				target = source_object.transform;
			}
		}
		else if (state == 2)
		{
			rigid2d.velocity = (target.position - base.transform.position).normalized * speed * 3f;
			if (Vector2.Distance(base.transform.position, target.position) < 1f)
			{
				target.GetComponent<C07Controller>().BatBack(has_hit);
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
		else if (state == 3)
		{
			rigid2d.velocity = (target.position - base.transform.position).normalized * speed * 3f;
			if (Vector2.Distance(base.transform.position, target.position) < 0.5f && !has_hit)
			{
				target.GetComponent<RGEController>().GetHurt(damage, source_object);
				target.GetComponent<RGEController>().GetForce(rigid2d.velocity, 9f);
				RGMusicManager.GetInstance().PlayEffect(audio_clip);
				has_hit = true;
				GameObject gameObject = UnityEngine.Object.Instantiate(hit_object);
				gameObject.transform.position = target.transform.position;
				state = 2;
				target = source_object.transform;
			}
		}
	}

	private void FindTarget()
	{
		bool flag = false;
		float num = 100f;
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 12f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
		if (array.Length > 0)
		{
			num = 100f;
			for (int i = 0; i < array.Length; i++)
			{
				float num2 = Vector2.Distance(array[i].transform.position, base.transform.position);
				Vector2 vector = base.transform.position;
				Vector2 vector2 = array[i].transform.position;
				vector.y += 0.5f;
				vector2.y += 0.5f;
				if (num2 < num)
				{
					num = num2;
					target = array[i].transform;
					flag = true;
				}
			}
		}
		if (flag)
		{
			state = 1;
			return;
		}
		state = 2;
		target = source_object.transform;
	}
}
