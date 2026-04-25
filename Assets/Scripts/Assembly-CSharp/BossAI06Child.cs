using UnityEngine;

public class BossAI06Child : MonoBehaviour
{
	private Rigidbody2D rigibody2d;

	private Transform gun_point;

	private Transform parent_point;

	private Transform target;

	private Vector3 target_point;

	private bool free_move;

	private bool get_target = true;

	private bool has_target;

	private bool lock_target = true;

	private float speed = 10f;

	public GameObject aim;

	public GameObject bullet01;

	public GameObject bullet02;

	public GameObject bullet03;

	private GameObject the_aim;

	private RGEController controller;

	private bool in_atk3;

	public AudioClip atk_clip1;

	public AudioClip atk_clip2;

	private void Awake()
	{
		rigibody2d = base.transform.GetComponent<Rigidbody2D>();
		gun_point = base.transform.Find("point");
	}

	private void FixedUpdate()
	{
		Vector3 vector = ((!free_move) ? parent_point.position : target_point);
		if (!get_target)
		{
			rigibody2d.velocity = (vector - base.transform.position).normalized * speed;
			if (Vector2.Distance(base.transform.position, vector) < 1f)
			{
				GetToTarget();
			}
		}
		if (free_move && lock_target && has_target)
		{
			FixedRotation();
		}
	}

	public void SetAngrySprite(Sprite value)
	{
		base.transform.Find("img").GetComponent<SpriteRenderer>().sprite = value;
	}

	public void SetParentPoint(Transform value, RGEController value2)
	{
		parent_point = value;
		controller = value2;
	}

	public void SetFreeMove()
	{
		base.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		speed = 10f;
		free_move = true;
		FindTarget();
		if (has_target)
		{
			GetNextPoint();
		}
	}

	private void GetNextPoint()
	{
		if (free_move)
		{
			target_point = target.position;
			float num = Random.Range(-4, 4);
			float num2 = Random.Range(-4, 4);
			target_point.x += num;
			target_point.y += num2;
			rigibody2d.isKinematic = false;
			get_target = false;
		}
	}

	public void BackToParent()
	{
		speed = 20f;
		free_move = false;
		rigibody2d.isKinematic = false;
		get_target = false;
	}

	private void GetToTarget()
	{
		if (free_move)
		{
			Attack(Random.Range(0, 2));
			base.transform.position = target_point;
		}
		else
		{
			base.transform.parent = parent_point;
			base.transform.localPosition = Vector3.zero;
			base.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		}
		rigibody2d.isKinematic = true;
		get_target = true;
	}

	private void FindTarget()
	{
		has_target = false;
		float num = 100f;
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 20f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_P"));
		if (array.Length <= 0)
		{
			return;
		}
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
				has_target = true;
			}
		}
	}

	private void FixedRotation()
	{
		Vector2 vector = new Vector2(0f, 0f);
		vector = (Vector2)target.position - (Vector2)base.transform.position;
		float num = Vector2.Angle(vector, new Vector2(1f, 0f));
		if (vector.y < 0f)
		{
			num = 0f - num;
		}
		base.transform.localEulerAngles = new Vector3(0f, 0f, num);
	}

	public void Attack(int value)
	{
		switch (value)
		{
		case 0:
			Atk1();
			break;
		case 1:
			Atk02();
			break;
		case 2:
			Atk03();
			break;
		}
	}

	private void Atk1()
	{
		lock_target = false;
		if (the_aim != null)
		{
			Object.Destroy(the_aim);
		}
		the_aim = Object.Instantiate(aim, gun_point.position, Quaternion.identity) as GameObject;
		the_aim.transform.parent = gun_point;
		the_aim.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		Invoke("EndAtk1", 0.6f);
	}

	private void EndAtk1()
	{
		if (the_aim != null)
		{
			Object.Destroy(the_aim);
		}
		GameObject gameObject = Object.Instantiate(bullet01);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.transform.position = gun_point.position;
		if (!free_move && controller.GetFacing() == -1)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z);
		}
		gameObject.GetComponent<RGShortLaser>().UpdateAttribute(base.gameObject, 5, 3f, 0);
		lock_target = true;
		Invoke("GetNextPoint", Random.Range(0.5f, 1.5f));
		RGMusicManager.GetInstance().PlayEffect(atk_clip1);
	}

	private void Atk02()
	{
		for (int i = -2; i <= 2; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet02);
			gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 4, 6f, false, 3f);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = gun_point.position;
			if (!free_move && controller.GetFacing() == -1)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z + (float)(i * 20));
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z + (float)(i * 20));
			}
		}
		Invoke("GetNextPoint", Random.Range(0.5f, 1.5f));
		RGMusicManager.GetInstance().PlayEffect(atk_clip2);
	}

	private void Atk03()
	{
		GameObject gameObject = Object.Instantiate(bullet03);
		gameObject.GetComponent<RGBulletTrigger>().SetInfo(4, 1, false, 3f, 0);
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.name = "energy_ball";
		in_atk3 = true;
		InAtk03();
		Invoke("EndAtk03", 3f);
	}

	private void InAtk03()
	{
		GameObject gameObject = Object.Instantiate(bullet02);
		gameObject.GetComponent<RGBullet>().UpdateAttribute(base.gameObject, 4, 6f, false, 3f);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.transform.position = gun_point.position;
		if (!free_move && controller.GetFacing() == -1)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.eulerAngles.z);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z);
		}
		if (in_atk3)
		{
			Invoke("InAtk03", 0.15f);
		}
	}

	private void EndAtk03()
	{
		in_atk3 = false;
		if (base.transform.Find("energy_ball") != null)
		{
			Object.Destroy(base.transform.Find("energy_ball").gameObject);
		}
	}
}
