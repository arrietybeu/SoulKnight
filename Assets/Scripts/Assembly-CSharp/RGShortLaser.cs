using UnityEngine;

public class RGShortLaser : MonoBehaviour
{
	public int camp;

	private Transform bullet;

	private Transform end;

	private Vector2 direction;

	[HideInInspector]
	public Rigidbody2D rigid2d;

	[HideInInspector]
	public GameObject source_objcet;

	private void Awake()
	{
		bullet = base.transform.Find("img/bullet");
		end = base.transform.Find("end");
		rigid2d = base.gameObject.GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		Object.Destroy(base.gameObject, 2f);
		RaycastHit2D raycastHit2D = Physics2D.Raycast(base.transform.position, base.transform.TransformDirection(Vector2.right), 50f, (1 << LayerMask.NameToLayer("Wall")) | (1 << LayerMask.NameToLayer("Door")));
		if (raycastHit2D.collider != null)
		{
			float x = Vector2.Distance(raycastHit2D.point, base.transform.position);
			if (camp == 0 && RGGameProcess.GetInstance().buff_master_laser)
			{
				bullet.localScale = new Vector3(x, 2f, 1f);
			}
			else
			{
				bullet.localScale = new Vector3(x, 1f, 1f);
			}
			end.localPosition = new Vector3(x, 0f, 0f);
		}
		else
		{
			bullet.localScale = new Vector3(30f, 1f, 1f);
			end.localPosition = new Vector3(30f, 0f, 0f);
		}
	}

	public void UpdateAttribute(GameObject the_source_object, int value1, float value2, int value3)
	{
		source_objcet = the_source_object;
		RGShortLaserTrigger component = base.transform.Find("img/bullet").GetComponent<RGShortLaserTrigger>();
		component.SetInfo(value1, camp, value2, value3);
		component.rigid2d = rigid2d;
	}
}
