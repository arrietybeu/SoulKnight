using UnityEngine;

public class BulletHolyLight : MonoBehaviour, OffensiveInterface
{
	private Animator anim;

	private bool is_end;

	private bool can_hit;

	private int holy_count;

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
		if (source_object.GetComponent<RGController>() != null && Vector3.Distance(source_object.transform.position, base.transform.position) < 3f && holy_count < 2)
		{
			RGController component = source_object.GetComponent<RGController>();
			component.role_attribute.hp++;
			RGGameManager.GetInstance().ShowTextHp(component.transform.position, 1, 2f, "player");
			if (component.role_attribute.hp > component.role_attribute.max_hp)
			{
				component.role_attribute.hp = component.role_attribute.max_hp;
			}
			RGGameManager.GetInstance().UpdateHpBar();
			GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect01);
			gameObject.transform.SetParent(component.transform, false);
			holy_count++;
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
