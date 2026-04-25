using UnityEngine;

public class Gun006 : RGWeapon, WeaponInterface
{
	public float atk_move_speed;

	public float anim_speed = 1f;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
	}

	private void Start()
	{
		anim.speed = anim_speed;
	}

	public override void SetAttack(bool value1)
	{
		if (activate && controller.role_attribute.energy >= consume)
		{
			anim.SetBool("atk_b", value1);
			if (value1 && !anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				controller.role_attribute.speed_rate += atk_move_speed;
			}
			else if (!value1 && anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				controller.role_attribute.speed_rate -= atk_move_speed;
			}
		}
	}

	private void TurnActivate()
	{
		activate = true;
	}

	public void Attack()
	{
		GameObject gameObject = Object.Instantiate(bullet);
		gameObject.transform.parent = MapManager.GetInstance().room_tf;
		gameObject.transform.position = base.transform.parent.position;
		gameObject.transform.localScale = new Vector3(controller.GetFacing(), 1f, 1f);
		if (controller.GetFacing() > 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, controller.fixed_angle);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 0f - controller.fixed_angle);
		}
		gameObject.GetComponent<RGSword>().UpdateAttribute(controller.gameObject, atk, repel, critical + controller.role_attribute.critical);
		RGMusicManager.GetInstance().PlayEffect(3);
	}

	public void Attack2()
	{
		GameObject gameObject = Object.Instantiate(bullet);
		gameObject.transform.parent = MapManager.GetInstance().room_tf;
		gameObject.transform.position = base.transform.parent.position;
		gameObject.transform.localScale = new Vector3(controller.GetFacing(), -1f, 1f);
		if (controller.GetFacing() > 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, controller.fixed_angle);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 0f - controller.fixed_angle);
		}
		gameObject.GetComponent<RGSword>().UpdateAttribute(controller.gameObject, atk, repel, critical + controller.role_attribute.critical);
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		PlayerIn(other);
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		PlayerOut(other);
	}
}
