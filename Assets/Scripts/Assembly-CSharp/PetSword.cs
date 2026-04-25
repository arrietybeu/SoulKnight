using UnityEngine;

public class PetSword : RGPetWeapon, WeaponInterface
{
	public int camp = 1;

	private void Start()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		controller = base.transform.parent.parent.parent.GetComponent<RGPetController>();
	}

	public void Attack()
	{
		GameObject gameObject = Object.Instantiate(bullet);
		gameObject.GetComponent<RGSword>().camp = camp;
		gameObject.transform.parent = MapManager.GetInstance().room_tf;
		gameObject.transform.position = base.transform.parent.position;
		gameObject.transform.localScale = new Vector3(facing, 1f, 1f);
		if (facing > 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 0f - base.transform.eulerAngles.z);
		}
		gameObject.GetComponent<RGSword>().UpdateAttribute(controller.master_tf.gameObject, atk, repel, 0);
	}
}
