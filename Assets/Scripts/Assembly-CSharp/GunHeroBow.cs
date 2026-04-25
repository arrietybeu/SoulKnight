using UnityEngine;

public class GunHeroBow : RGWeapon, WeaponInterface
{
	public AudioClip clip_hold;

	public Sprite s_ide;

	public Sprite s_atk;

	private SpriteRenderer sprite_render;

	private GameObject the_bullet1;

	private GameObject the_bullet2;

	private GameObject the_bullet3;

	public int a_atk = 5;

	public int a_critical = 50;

	public int a_speed = 10;

	private float a_time;

	public float max_time = 2f;

	public GameObject reload_obj;

	private GameObject the_reload_obj;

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
				the_bullet1 = Object.Instantiate(bullet, gun_point.position, Quaternion.identity) as GameObject;
				the_bullet1.transform.parent = gun_point;
				the_bullet1.transform.localScale = new Vector3(1f, 1f, 1f);
				the_bullet1.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
				the_bullet2 = Object.Instantiate(bullet, gun_point.position, Quaternion.identity) as GameObject;
				the_bullet2.transform.parent = gun_point;
				the_bullet2.transform.localScale = new Vector3(1f, 1f, 1f);
				the_bullet2.transform.localEulerAngles = new Vector3(0f, 0f, 20f);
				the_bullet3 = Object.Instantiate(bullet, gun_point.position, Quaternion.identity) as GameObject;
				the_bullet3.transform.parent = gun_point;
				the_bullet3.transform.localScale = new Vector3(1f, 1f, 1f);
				the_bullet3.transform.localEulerAngles = new Vector3(0f, 0f, -20f);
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
		float speed = (float)(int)(a_time / max_time * (float)a_speed) + bullet_speed;
		the_bullet1.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, damage, speed, can_through, repel, num + controller.role_attribute.critical);
		the_bullet1.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		the_bullet1.transform.localScale = new Vector3(1f, 1f, 1f);
		the_bullet2.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, damage, speed, can_through, repel, num + controller.role_attribute.critical);
		the_bullet2.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		the_bullet2.transform.localScale = new Vector3(1f, 1f, 1f);
		the_bullet3.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, damage, speed, can_through, repel, num + controller.role_attribute.critical);
		the_bullet3.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		the_bullet3.transform.localScale = new Vector3(1f, 1f, 1f);
		if (controller.GetFacing() == -1)
		{
			the_bullet1.transform.eulerAngles = new Vector3(0f, 0f, 180f - the_bullet1.transform.eulerAngles.z);
			the_bullet2.transform.eulerAngles = new Vector3(0f, 0f, 180f - the_bullet2.transform.eulerAngles.z);
			the_bullet3.transform.eulerAngles = new Vector3(0f, 0f, 180f - the_bullet3.transform.eulerAngles.z);
		}
		the_bullet1.GetComponent<RGBullet>().SetAwakeTrue();
		the_bullet2.GetComponent<RGBullet>().SetAwakeTrue();
		the_bullet3.GetComponent<RGBullet>().SetAwakeTrue();
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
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
