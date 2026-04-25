using UnityEngine;

public class GunMagicBow : RGWeapon, WeaponInterface
{
	public AudioClip clip_hold;

	public Sprite s_ide;

	public Sprite s_atk;

	private SpriteRenderer sprite_render;

	private GameObject the_bullet;

	public int a_atk = 5;

	public int a_critical = 50;

	public int a_count = 3;

	private float a_time;

	public float max_time = 2f;

	public GameObject reload_obj;

	private GameObject the_reload_obj;

	public GameObject bullet_magic;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		sprite_render = base.transform.Find("w").GetComponent<SpriteRenderer>();
	}

	private void Update()
	{
		if (anim.GetBool("atk_b") && a_time < max_time)
		{
			if (RGGameProcess.GetInstance().buff_absorbed)
			{
				a_time += Time.deltaTime * 2f;
			}
			else
			{
				a_time += Time.deltaTime;
			}
		}
	}

	public override void SetAttack(bool value1)
	{
		if (activate && controller.role_attribute.energy >= consume)
		{
			if (value1 && !anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				need_lock = true;
				sprite_render.sprite = s_atk;
				controller.role_attribute.speed_rate -= 0.2f;
				the_bullet = Object.Instantiate(bullet, gun_point.position, Quaternion.identity) as GameObject;
				the_bullet.transform.parent = gun_point;
				the_bullet.transform.localScale = new Vector3(1f, 1f, 1f);
				the_bullet.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
				the_reload_obj = Object.Instantiate(reload_obj);
				the_reload_obj.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
				the_reload_obj.GetComponent<ReloadClip>().player_tf = controller.transform;
				if (RGGameProcess.GetInstance().buff_absorbed)
				{
					the_reload_obj.GetComponent<ReloadClip>().PlayReloadAnim(max_time / 2f);
				}
				else
				{
					the_reload_obj.GetComponent<ReloadClip>().PlayReloadAnim(max_time);
				}
				RGMusicManager.GetInstance().PlayEffect(clip_hold);
			}
			else if (!value1 && anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				sprite_render.sprite = s_ide;
				controller.role_attribute.speed_rate += 0.2f;
				Attack();
				Object.Destroy(the_reload_obj);
				a_time = 0f;
				controller.role_attribute.energy -= consume;
				RGGameManager.GetInstance().UpdateEnergyBar(controller.role_attribute.energy, controller.role_attribute.max_energy);
				activate = false;
				Invoke("TurnActivate", 0.2f);
			}
		}
		else
		{
			RGGameManager.GetInstance().ShowTextTalk("...", 2.5f, 1f, 0);
		}
	}

	public void Attack()
	{
		int damage = (int)(a_time / max_time * (float)a_atk) + atk;
		int num = (int)(a_time / max_time * (float)a_critical) + critical;
		float num2 = (int)(a_time / max_time * (float)a_count);
		the_bullet.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, damage, bullet_speed, can_through, repel, num + controller.role_attribute.critical);
		the_bullet.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		the_bullet.transform.localScale = new Vector3(1f, 1f, 1f);
		if (controller.GetFacing() == -1)
		{
			the_bullet.transform.eulerAngles = new Vector3(0f, 0f, 180f - the_bullet.transform.eulerAngles.z);
		}
		for (int i = 1; (float)i <= num2; i++)
		{
			GameObject gameObject = Object.Instantiate(bullet_magic, gun_point.position, Quaternion.identity) as GameObject;
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, damage, bullet_speed, can_through, repel, num + controller.role_attribute.critical);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			if (controller.GetFacing() == -1)
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.transform.eulerAngles.z - (float)(30 * i));
			}
			else
			{
				gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.transform.eulerAngles.z + (float)(30 * i));
			}
			GameObject gameObject2 = Object.Instantiate(bullet_magic, gun_point.position, Quaternion.identity) as GameObject;
			gameObject2.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject2.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, damage, bullet_speed, can_through, repel, num + controller.role_attribute.critical);
			gameObject2.transform.localScale = new Vector3(1f, 1f, 1f);
			if (controller.GetFacing() == -1)
			{
				gameObject2.transform.eulerAngles = new Vector3(0f, 0f, 180f - base.transform.transform.eulerAngles.z + (float)(30 * i));
			}
			else
			{
				gameObject2.transform.eulerAngles = new Vector3(0f, 0f, base.transform.transform.eulerAngles.z - (float)(30 * i));
			}
		}
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		the_bullet.GetComponent<RGBullet>().SetAwakeTrue();
	}

	public override void StopWeapon()
	{
		if (anim.GetBool("atk_b"))
		{
			controller.role_attribute.speed_rate += 0.2f;
			Attack();
			Object.Destroy(the_reload_obj);
			a_time = 0f;
			controller.role_attribute.energy -= consume;
			RGGameManager.GetInstance().UpdateEnergyBar(controller.role_attribute.energy, controller.role_attribute.max_energy);
		}
		anim.SetBool("atk_b", false);
		if (has_effect)
		{
			base.transform.GetComponentInChildren<ParticleSystem>().Stop();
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

	private void TurnActivate()
	{
		need_lock = false;
		activate = true;
	}
}
