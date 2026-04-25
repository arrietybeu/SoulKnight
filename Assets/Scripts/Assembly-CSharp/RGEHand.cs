using UnityEngine;

public class RGEHand : MonoBehaviour
{
	private RGEWeapon weapon;

	private void Awake()
	{
		UpdateWeapon();
	}

	public void UpdateWeapon()
	{
		if (base.transform.childCount != 0)
		{
			weapon = base.transform.GetChild(0).GetComponent<RGEWeapon>();
		}
	}

	public void SetWeaponFacing(int facing)
	{
		weapon.facing = facing;
	}

	public void SetAttack(bool value1)
	{
		weapon.SetAttack(value1);
	}

	public void SetAttackTrigger()
	{
		weapon.SetAttackTrigger();
	}

	public void DestroyWeapon()
	{
		if (weapon != null)
		{
			Object.Destroy(weapon.gameObject);
		}
	}
}
