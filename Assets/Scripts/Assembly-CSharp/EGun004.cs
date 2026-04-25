using UnityEngine;

public class EGun004 : RGEWeapon, WeaponInterface
{
	public Sprite s_ide;

	public Sprite s_atk;

	private SpriteRenderer sprite_render;

	private GameObject the_bullet;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		sprite_render = base.transform.Find("w").GetComponent<SpriteRenderer>();
		controller = base.transform.parent.parent.parent.GetComponent<RGEController>();
	}

	public override void SetAttack(bool value1)
	{
		if (activate)
		{
			anim.SetBool("atk_b", value1);
			if (value1)
			{
				need_lock = true;
				sprite_render.sprite = s_atk;
				controller.role_attribute.speed_rate -= 0.2f;
				the_bullet = Object.Instantiate(bullet);
				the_bullet.transform.position = gun_point.position;
				the_bullet.transform.parent = gun_point;
				the_bullet.transform.localScale = new Vector3(1f, 1f, 1f);
				the_bullet.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			}
			else
			{
				sprite_render.sprite = s_ide;
				controller.role_attribute.speed_rate += 0.2f;
				Attack();
			}
		}
	}

	public void Attack()
	{
		the_bullet.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, atk, bullet_speed, can_through, repel, 0);
		the_bullet.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		the_bullet.transform.localScale = new Vector3(1f, 1f, 1f);
		if (facing == -1)
		{
			the_bullet.transform.eulerAngles = new Vector3(0f, 0f, 180f - the_bullet.transform.eulerAngles.z);
		}
		the_bullet.GetComponent<RGBullet>().SetAwakeTrue();
	}
}
