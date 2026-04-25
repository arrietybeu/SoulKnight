using UnityEngine;

public class EGun007 : RGEWeapon, WeaponInterface
{
	private int critical;

	private float destory_time = 6f;

	private bool can_atk = true;

	public Vector3 target_offset;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		gun_point = base.transform.Find("w/gun_point");
		controller = base.transform.parent.parent.parent.GetComponent<RGEController>();
	}

	public void Attack()
	{
		if (can_atk)
		{
			GameObject gameObject = Object.Instantiate(bullet);
			gameObject.GetComponent<BulletFollow>().UpdateAttribute(controller.gameObject, atk, destory_time, can_through, repel, critical);
			gameObject.GetComponent<BulletFollow>().target_obj = controller.transform;
			gameObject.GetComponent<BulletFollow>().target_offset = target_offset;
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.name = bullet.name;
			can_atk = false;
			Invoke("TurnCanAtk", destory_time);
		}
	}

	private void TurnCanAtk()
	{
		can_atk = true;
	}
}
