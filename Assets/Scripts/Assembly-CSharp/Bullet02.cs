using System;
using UnityEngine;

public class Bullet02 : RGBullet
{
	public float interval = 0.1f;

	public bool has_limit;

	public int limit_time = 24;

	private Transform target;

	private bool has_target;

	public float move_angle;

	private void Awake()
	{
		rigid2d = base.gameObject.GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		if (have_trail)
		{
			base.transform.GetComponent<TrailRenderer>().sortingLayerName = "Wall";
			base.transform.GetComponent<TrailRenderer>().sortingOrder = 0;
		}
		move_angle = base.transform.localEulerAngles.z;
		if (awake)
		{
			rigid2d.velocity = base.transform.TransformDirection(Vector2.right) * speed;
			AdjustmentAngle();
			UnityEngine.Object.Destroy(base.gameObject, destory_time);
		}
	}

	private void FixedUpdate()
	{
		if (awake && rotate)
		{
			Vector3 eulerAngles = base.transform.eulerAngles;
			eulerAngles.z += pre_angle;
			base.transform.eulerAngles = eulerAngles;
		}
	}

	private void AdjustmentAngle()
	{
		FindTarget();
		if (has_target)
		{
			Vector3 position = target.position;
			position.y += 0.5f;
			Vector2 to = (position - base.transform.position).normalized;
			float num = Vector2.Angle(Vector2.right, to);
			if (to.y < 0f)
			{
				num = 0f - num;
			}
			Vector2 normalized = rigid2d.velocity.normalized;
			float num2 = Vector2.Angle(Vector2.right, normalized);
			if (normalized.y < 0f)
			{
				num2 = 0f - num2;
			}
			float num3 = num2 - num;
			if (Mathf.Abs(num3) > 180f)
			{
				num3 = ((!(num3 > 0f)) ? (360f + num3) : (num3 - 360f));
			}
			if (Mathf.Abs(num3) < 15f)
			{
				move_angle -= num3;
			}
			else if (num3 > 0f)
			{
				move_angle -= 15f;
			}
			else
			{
				move_angle += 15f;
			}
			float f = move_angle * (float)Math.PI / 180f;
			base.transform.localEulerAngles = new Vector3(0f, 0f, move_angle);
			rigid2d.velocity = new Vector2(speed * Mathf.Cos(f), speed * Mathf.Sin(f));
		}
		if (!has_limit)
		{
			Invoke("AdjustmentAngle", interval);
		}
		else if (limit_time > 0)
		{
			limit_time--;
			Invoke("AdjustmentAngle", interval);
		}
	}

	public override void StopBullet()
	{
		rigid2d.velocity = new Vector2(0f, 0f);
		rigid2d.isKinematic = true;
		awake = false;
		CancelInvoke("AdjustmentAngle");
	}

	public override void SetAwakeTrue()
	{
		awake = true;
		rigid2d.isKinematic = false;
		base.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
		rigid2d.velocity = base.transform.TransformDirection(Vector2.right) * speed;
		UnityEngine.Object.Destroy(base.gameObject, destory_time);
		AdjustmentAngle();
	}

	private void FindTarget()
	{
		has_target = false;
		float num = 100f;
		RaycastHit2D[] array = new RaycastHit2D[0];
		array = ((camp != 1) ? Physics2D.CircleCastAll(base.transform.position, 12f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E")) : Physics2D.CircleCastAll(base.transform.position, 12f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_P")));
		if (array.Length <= 0)
		{
			return;
		}
		num = 100f;
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = Vector2.Distance(array[i].transform.position, base.transform.position);
			Vector2 end = base.transform.position;
			Vector2 start = array[i].transform.position;
			end.y += 0.5f;
			start.y += 0.5f;
			if (num2 < num && !Physics2D.Linecast(start, end, 1 << LayerMask.NameToLayer("Wall")))
			{
				num = num2;
				target = array[i].transform;
				has_target = true;
			}
		}
	}
}
