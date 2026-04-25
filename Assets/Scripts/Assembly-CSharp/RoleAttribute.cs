using UnityEngine;

public class RoleAttribute : MonoBehaviour
{
	public float speed = 5f;

	public float speed_rate;

	public int max_hp = 5;

	public int hp = 5;

	public int max_armor = 10;

	public int armor = 10;

	public int max_energy = 200;

	public int energy = 200;

	public int atk = 5;

	public int camp;

	public float fire_rate;

	public float deviation = 1f;

	public float armor_load = 2f;

	public float armor_rate = 0.4f;

	public int critical;

	private string speed_change_id = "null";

	private float speed_change_value;

	public void ChangeSpeed(string id, float value, float time)
	{
		if (speed_change_id.Equals("null"))
		{
			speed_change_id = id;
			speed_change_value = value;
			speed_rate += value;
			Invoke("SpeedBack", time);
			if (value > 0f)
			{
				GameObject gameObject = Object.Instantiate(Resources.Load("Effect/effect_up"), base.transform.position, Quaternion.identity) as GameObject;
				gameObject.transform.parent = base.transform;
			}
			else if (value < 0f)
			{
				GameObject gameObject2 = Object.Instantiate(Resources.Load("Effect/effect_down"), base.transform.position, Quaternion.identity) as GameObject;
				gameObject2.transform.parent = base.transform;
			}
		}
		else if (speed_change_id.Equals(id))
		{
			CancelInvoke("SpeedBack");
			Invoke("SpeedBack", time);
		}
	}

	public void ChangeSpeedNE(string id, float value, float time)
	{
		if (speed_change_id.Equals("null"))
		{
			speed_change_id = id;
			speed_change_value = value;
			speed_rate += value;
			Invoke("SpeedBack", time);
			CancelInvoke("SpeedBack");
			Invoke("SpeedBack", time);
		}
	}

	public void SpeedBack()
	{
		speed_change_id = "null";
		speed_rate -= speed_change_value;
	}
}
