using UnityEngine;

public class Gun007 : RGWeapon, WeaponInterface
{
	public AudioClip clip_hold;

	public AudioClip clip_big;

	private GameObject the_bullet;

	public int a_atk = 5;

	public int a_critical = 50;

	public int a_speed = 10;

	private float a_time;

	public float max_time = 2f;

	public GameObject reload_obj;

	private GameObject the_reload_obj;

	private AudioSource audio_source;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		audio_source = base.transform.GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (the_bullet != null && a_time < max_time)
		{
			if (RGGameProcess.GetInstance().buff_absorbed)
			{
				a_time += Time.deltaTime * 2f;
			}
			else
			{
				a_time += Time.deltaTime;
			}
			audio_source.volume = 0.5f + a_time / max_time * 2f;
			float num = 0.3f + 1.2f * a_time / max_time;
			the_bullet.transform.localScale = new Vector3(num, num, 1f);
		}
	}

	public override void SetAttack(bool value1)
	{
		if (activate && controller.role_attribute.energy >= consume)
		{
			if (value1 && !anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
				controller.role_attribute.speed_rate -= 0.2f;
				the_bullet = Object.Instantiate(bullet);
				the_bullet.transform.position = gun_point.position;
				the_bullet.transform.parent = gun_point;
				the_bullet.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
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
				audio_source.clip = clip_hold;
				if (RGMusicManager.GetInstance().open_effect)
				{
					audio_source.Play();
				}
			}
			else if (!value1 && anim.GetBool("atk_b"))
			{
				anim.SetBool("atk_b", value1);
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
		bool flag = false;
		if (a_time / max_time > 0.6f)
		{
			flag = true;
		}
		the_bullet.GetComponent<RGBullet>().UpdateAttribute(controller.gameObject, damage, speed, flag, repel, num + controller.role_attribute.critical);
		the_bullet.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		float num2 = 0.3f + 1.2f * a_time / max_time;
		the_bullet.transform.localScale = new Vector3(num2, num2, 1f);
		if (controller.GetFacing() == -1)
		{
			the_bullet.transform.eulerAngles = new Vector3(0f, 0f, 180f - the_bullet.transform.eulerAngles.z);
		}
		the_bullet.GetComponent<RGBullet>().SetAwakeTrue();
		the_bullet = null;
		audio_source.Stop();
		if (RGMusicManager.GetInstance().open_effect)
		{
			if (a_time / max_time > 0.5f)
			{
				audio_source.PlayOneShot(clip_big);
			}
			else
			{
				audio_source.PlayOneShot(audio_clip);
			}
		}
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
		activate = true;
	}
}
