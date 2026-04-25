using UnityEngine;

public class BulletBuleLight : MonoBehaviour, OffensiveInterface
{
	private Animator anim;

	private bool is_end;

	private bool can_hit;

	private GameObject source_object;

	private void Start()
	{
		anim = base.gameObject.GetComponent<Animator>();
	}

	public void SetSourceObject(GameObject value)
	{
		source_object = value;
		TurnCanHit();
		Invoke("GasEnd", 2f);
		Object.Destroy(base.gameObject, 4.5f);
	}

	private void FixedUpdate()
	{
		if (!can_hit || is_end)
		{
			return;
		}
		can_hit = false;
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 3f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
		for (int i = 0; i < array.Length; i++)
		{
			array[i].transform.GetComponent<RGEController>().GetHurt(1, source_object);
		}
		if (source_object.GetComponent<RGController>() != null && Vector3.Distance(source_object.transform.position, base.transform.position) < 3f)
		{
			RGController component = source_object.GetComponent<RGController>();
			component.role_attribute.energy += 8;
			RGGameManager.GetInstance().ShowTextEnergy(component.transform.position, 8, 2f, "player");
			if (component.role_attribute.energy > component.role_attribute.max_energy)
			{
				component.role_attribute.energy = component.role_attribute.max_energy;
			}
			RGGameManager.GetInstance().UpdateEnergyBar();
			GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect02);
			gameObject.transform.SetParent(component.transform, false);
		}
	}

	private void TurnCanHit()
	{
		can_hit = true;
		Invoke("TurnCanHit", 0.5f);
	}

	private void GasEnd()
	{
		is_end = true;
		anim.SetTrigger("end");
	}
}
