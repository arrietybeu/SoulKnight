using UnityEngine;

public class RGHand : MonoBehaviour
{
	[HideInInspector]
	public int target_layer = 6;

	private Transform back_tf;

	private RGWeapon front_weapon;

	private RGWeapon back_weapon;

	private static int back_layer = 4;

	private void Awake()
	{
		back_tf = base.transform.parent.Find("back");
	}

	public void SetAttack(bool value1)
	{
		if ((bool)front_weapon)
		{
			front_weapon.SetAttack(value1);
		}
	}

	public string GetWeaponName()
	{
		return front_weapon.GetItemName();
	}

	public int GetWeaponLevel()
	{
		return front_weapon.GetItemLevel();
	}

	public void StopWeapon()
	{
		if ((bool)front_weapon)
		{
			front_weapon.StopWeapon();
		}
	}

	public bool NeedLock()
	{
		return front_weapon.need_lock;
	}

	public bool IsSword()
	{
		return base.transform.GetChild(0).GetComponent<Gun006>() != null;
	}

	public void AtkCut(int facing, int atk, int critical)
	{
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().sword, base.transform.position, Quaternion.identity) as GameObject;
		gameObject.GetComponent<RGSword>().camp = 0;
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.transform.localScale = new Vector3(facing, 1f, 1f);
		if (facing > 0)
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, base.transform.eulerAngles.z);
		}
		else
		{
			gameObject.transform.eulerAngles = new Vector3(0f, 0f, 0f - base.transform.eulerAngles.z);
		}
		gameObject.GetComponent<RGSword>().UpdateAttribute(base.gameObject, atk, 2f, critical);
		RGMusicManager.GetInstance().PlayEffect(3);
	}

	public void SetUpWeapon(string weapon1, string weapon2, RGController controller)
	{
		string path = "Weapon/" + weapon1;
		GameObject gameObject = Object.Instantiate(Resources.Load<GameObject>(path));
		gameObject.name = weapon1;
		SetWeaponFront(gameObject.GetComponent<RGWeapon>(), Vector3.zero);
		gameObject.GetComponent<RGWeapon>().SetController(controller);
		if (weapon2 != null && weapon2 != "null")
		{
			string path2 = "Weapon/" + weapon2;
			GameObject gameObject2 = Object.Instantiate(Resources.Load<GameObject>(path2));
			gameObject2.name = weapon2;
			SetWeaponBack(gameObject2.GetComponent<RGWeapon>());
			gameObject2.GetComponent<RGWeapon>().SetController(controller);
		}
	}

	public void SetUpWeapon(Transform new_weapon_tf, Vector3 alt_angles, RGController controller)
	{
		SetWeaponFront(new_weapon_tf.GetComponent<RGWeapon>(), alt_angles);
		new_weapon_tf.GetComponent<RGWeapon>().SetController(controller);
	}

	public void SwitchWeapon()
	{
		if (back_weapon != null)
		{
			RGWeapon rGWeapon = front_weapon;
			SetWeaponFront(back_weapon, rGWeapon.transform.eulerAngles);
			SetWeaponBack(rGWeapon);
			RGGameManager.GetInstance().ChangeWeaponIcon(front_weapon.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite, front_weapon.consume);
			RGGameManager.GetInstance().ShowTextTalk(base.transform, GetWeaponName(), 2.5f, 1f, GetWeaponLevel());
			RGMusicManager.GetInstance().PlayEffect(6);
		}
	}

	public RGWeapon DropWeapon()
	{
		return (!front_weapon) ? null : DropWeapon(front_weapon);
	}

	public virtual void PickUpItem(Transform new_weapon_tf)
	{
		if (back_weapon != null)
		{
			Vector3 eulerAngles = front_weapon.transform.eulerAngles;
			DropWeapon(front_weapon);
			SetWeaponFront(new_weapon_tf.GetComponent<RGWeapon>(), eulerAngles);
		}
		else if (front_weapon != null)
		{
			Vector3 eulerAngles2 = front_weapon.transform.eulerAngles;
			SetWeaponBack(front_weapon);
			SetWeaponFront(new_weapon_tf.GetComponent<RGWeapon>(), eulerAngles2);
		}
		RGGameManager.GetInstance().ShowTextTalk(base.transform, GetWeaponName(), 2.5f, 1f, GetWeaponLevel());
	}

	private void SetWeaponBack(RGWeapon w)
	{
		back_weapon = w;
		w.transform.SetParent(back_tf, false);
		w.transform.localPosition = Vector3.zero;
		w.transform.localEulerAngles = new Vector3(0f, 0f, -30f);
		w.StopWeapon();
		w.GetComponentInChildren<SpriteRenderer>().sortingOrder = back_layer;
	}

	private void SetWeaponFront(RGWeapon w, Vector3 angles)
	{
		front_weapon = w;
		w.transform.SetParent(base.transform, false);
		w.transform.localPosition = Vector3.zero;
		w.transform.localScale = Vector3.one;
		w.transform.eulerAngles = angles;
		w.HideBoxCollider();
		w.GetComponentInChildren<SpriteRenderer>().sortingOrder = target_layer;
		w.StartUseWeapon();
		RGGameManager.GetInstance().ChangeWeaponIcon(w.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite, front_weapon.consume);
	}

	private RGWeapon DropWeapon(RGWeapon w)
	{
		w.GetComponentInChildren<SpriteRenderer>().sortingOrder = back_layer;
		w.transform.eulerAngles = Vector3.zero;
		w.ShowBoxCollider();
		w.transform.SetParent(MapManager.GetInstance().room_tf);
		w.SetController(null);
		w.DropWeapon();
		return w;
	}
}
