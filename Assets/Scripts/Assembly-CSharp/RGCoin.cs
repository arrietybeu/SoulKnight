using UnityEngine;

public class RGCoin : MonoBehaviour
{
	public int value = 10;

	public float speed = 10f;

	public float range = 5f;

	public int type;

	protected Animator anim;

	protected Transform target;

	protected Rigidbody2D rigibody2d;

	protected float friction = 0.9f;

	protected float inertial_vel;

	protected Vector2 force_direction;

	protected bool find_target;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		rigibody2d = base.transform.GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		anim.SetInteger("type", type);
		if (RGGameProcess.GetInstance().buff_pick_far)
		{
			range += 8f;
		}
	}

	private void FixedUpdate()
	{
		if (!find_target)
		{
			FindTarget();
		}
		if (inertial_vel > 1f)
		{
			rigibody2d.velocity = force_direction.normalized * inertial_vel;
			inertial_vel *= friction;
		}
		else
		{
			if (!(target != null))
			{
				return;
			}
			if (Vector2.Distance(base.transform.position, target.position) < range)
			{
				rigibody2d.velocity = (target.position - base.transform.position).normalized * speed;
				if (Vector2.Distance(base.transform.position, target.position) < 1f)
				{
					GetItem();
				}
			}
			else
			{
				rigibody2d.velocity = new Vector2(0f, 0f);
			}
		}
	}

	public virtual void GetItem()
	{
		RGGameProcess.GetInstance().coin_value += value;
		RGGameManager.GetInstance().ShowTextCoin(target.position, value, 2f, "player");
		RGGameManager.GetInstance().UpdateCoin();
		RGMusicManager.GetInstance().PlayEffect(1);
		Object.Destroy(base.gameObject);
	}

	public void GetForce(Vector2 value1, float value2)
	{
		force_direction = value1;
		inertial_vel = value2;
	}

	public void FindTarget()
	{
		target = null;
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 20f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_P"));
		float num = 100f;
		if (array.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].transform.GetComponent<RGController>() != null)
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
					find_target = true;
				}
			}
		}
	}
}
