using UnityEngine;

public class BulletGas : MonoBehaviour, OffensiveInterface
{
	private Animator anim;

	private bool can_hit;

	private bool is_end;

	public int damage = 1;

	public bool hit_player = true;

	public bool hit_enemy = true;

	private GameObject source_object;

	private void Start()
	{
		anim = base.gameObject.GetComponent<Animator>();
	}

	public void SetSourceObject(GameObject value)
	{
		source_object = value;
		TurnCanHit();
		Invoke("GasEnd", 6f);
		Object.Destroy(base.gameObject, 8.5f);
	}

	private void FixedUpdate()
	{
		if (!can_hit || is_end)
		{
			return;
		}
		can_hit = false;
		if (hit_enemy)
		{
			RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 3f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
			for (int i = 0; i < array.Length; i++)
			{
				array[i].transform.GetComponent<RGEController>().GetHurt(damage, source_object);
				array[i].transform.GetComponent<RGEController>().role_attribute.ChangeSpeed("gas", -0.8f, 2f);
			}
		}
		if (!hit_player || RGGameProcess.GetInstance().buff_immune_gas)
		{
			return;
		}
		RaycastHit2D[] array2 = Physics2D.CircleCastAll(base.transform.position, 3f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_P"));
		for (int j = 0; j < array2.Length; j++)
		{
			if (array2[j].transform.GetComponent<RGController>() != null)
			{
				array2[j].transform.GetComponent<RGController>().GetHurt(damage, source_object);
			}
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
