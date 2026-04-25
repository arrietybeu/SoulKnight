using UnityEngine;

public class GunSummon01 : RGWeapon, WeaponInterface
{
	public float speed_correction;

	public GameObject smoke_effect;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
	}

	public void Attack()
	{
		GameObject gameObject = Object.Instantiate(bullet, base.transform.position, Quaternion.identity) as GameObject;
		GameObject gameObject2 = Object.Instantiate(smoke_effect, base.transform.position, Quaternion.identity) as GameObject;
		gameObject.GetComponent<RGPetController>().SetMaster(controller.transform);
		controller.role_attribute.energy -= consume;
		if (controller.role_attribute.energy < consume)
		{
			if (controller.role_attribute.energy < 0)
			{
				controller.role_attribute.energy = 0;
			}
			anim.SetBool("atk_b", false);
			RGGameManager.GetInstance().ShowTextTalk("...", 2.5f, 1f, 0);
			controller.role_attribute.speed_rate += 0.1f;
		}
		RGGameManager.GetInstance().UpdateEnergyBar(controller.role_attribute.energy, controller.role_attribute.max_energy);
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
	}

	public override void StartUseWeapon()
	{
		if (has_effect)
		{
			base.transform.GetComponentInChildren<ParticleSystem>().Play();
		}
		anim.SetTrigger("start");
	}

	public override void DropWeapon()
	{
		anim.SetTrigger("stop");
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
