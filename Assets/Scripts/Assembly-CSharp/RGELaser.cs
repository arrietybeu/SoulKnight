using UnityEngine;

public class RGELaser : MonoBehaviour
{
	private bool setup;

	public int camp;

	private Transform bullet;

	private Transform end;

	private RGELaserTrigger the_trigger;

	private Animator anim;

	private void Awake()
	{
		bullet = base.transform.Find("img/bullet");
		end = base.transform.Find("end");
		the_trigger = bullet.GetComponent<RGELaserTrigger>();
		anim = base.transform.GetComponent<Animator>();
	}

	private void Update()
	{
		if (setup)
		{
			RaycastHit2D raycastHit2D = Physics2D.Raycast(base.transform.position, base.transform.TransformDirection(Vector2.right), 50f, (1 << LayerMask.NameToLayer("Wall")) | (1 << LayerMask.NameToLayer("Door")));
			if (raycastHit2D.collider != null)
			{
				float x = Vector2.Distance(raycastHit2D.point, base.transform.position);
				bullet.localScale = new Vector3(x, 1f, 1f);
				end.localPosition = new Vector3(x, 0f, 0f);
			}
			else
			{
				bullet.localScale = new Vector3(50f, 1f, 1f);
				end.localPosition = new Vector3(50f, 0f, 0f);
			}
		}
	}

	public void UpdateAttribute(GameObject source_object, int value1, float value2, float value3)
	{
		the_trigger.camp = camp;
		the_trigger.damage = value1;
		the_trigger.rate = value2;
		the_trigger.repel = value3;
		the_trigger.source_objcet = source_object;
		setup = true;
	}

	public void EndLaser()
	{
		anim.SetBool("atk", false);
		the_trigger.EndLaser();
	}

	public void DestoryLaser()
	{
		Object.Destroy(base.gameObject);
	}
}
