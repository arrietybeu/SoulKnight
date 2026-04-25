using UnityEngine;

public class RGEnergy : RGCoin
{
	private void Start()
	{
		rigibody2d = base.transform.GetComponent<Rigidbody2D>();
		base.transform.GetComponent<TrailRenderer>().sortingLayerName = "Character";
		base.transform.GetComponent<TrailRenderer>().sortingOrder = 1;
		if (RGGameProcess.GetInstance().buff_energy)
		{
			value += 4;
		}
		if (RGGameProcess.GetInstance().buff_pick_far)
		{
			range += 8f;
		}
	}

	private void FixedUpdate()
	{
		if (!find_target)
		{
			FindTarget();
		}
		if (inertial_vel > 1f)
		{
			rigibody2d.velocity = force_direction.normalized * inertial_vel;
			inertial_vel *= friction;
		}
		else
		{
			if (!(target != null))
			{
				return;
			}
			if (Vector2.Distance(base.transform.position, target.position) < range)
			{
				rigibody2d.velocity = (target.position - base.transform.position).normalized * speed;
				if (Vector2.Distance(base.transform.position, target.position) < 1f)
				{
					GetItem();
				}
			}
			else
			{
				rigibody2d.velocity = new Vector2(0f, 0f);
			}
		}
	}

	public override void GetItem()
	{
		RoleAttribute role_attribute = RGGameManager.GetInstance().controller.role_attribute;
		role_attribute.energy += value;
		if (role_attribute.energy > role_attribute.max_energy)
		{
			role_attribute.energy = role_attribute.max_energy;
		}
		RGGameManager.GetInstance().UpdateEnergyBar(role_attribute.energy, role_attribute.max_energy);
		RGGameManager.GetInstance().ShowTextEnergy(target.position, value, 2f, "player");
		RGMusicManager.GetInstance().PlayEffect(2);
		Object.Destroy(base.gameObject);
	}
}
