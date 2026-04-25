using UnityEngine;

public class GunGrandKnight : RGWeapon, WeaponInterface
{
	public GameObject bullet_2;

	public int atk2_damage = 5;

	public int atk2_count;

	public float atk2_angle;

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
		if (activate)
		{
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
		RGMusicManager.GetInstance().PlayEffect(3);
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
		if (controller.role_attribute.energy >= consume)
		{
			CreateBullet();
			controller.role_attribute.energy -= consume;
			RGGameManager.GetInstance().UpdateEnergyBar(controller.role_attribute.energy, controller.role_attribute.max_energy);
		}
	}

	public void Attack2()
	{
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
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
		if (controller.role_attribute.energy >= consume)
		{
			CreateBullet();
			controller.role_attribute.energy -= consume;
			RGGameManager.GetInstance().UpdateEnergyBar(controller.role_attribute.energy, controller.role_attribute.max_energy);
		}
	}

	private void CreateBullet()
	{
		for (int i = -atk2_count; i <= atk2_count; i++)
		{
			float num = (float)deviation + (float)deviation * controller.role_attribute.deviation;
			float num2 = Random.Range(0f - num, num);
			GameObject gameObject = Object.Instantiate(bullet_2, gun_point.position, Quaternion.identity) as GameObject;
			gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, atk2_damage, bullet_speed, can_through, repel, critical + controller.role_attribute.critical);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			if (controller.GetFacing() > 0)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, controller.fixed_angle + num2 + (float)i * atk2_angle);
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - controller.fixed_angle - num2 - (float)i * atk2_angle);
			}
		}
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
