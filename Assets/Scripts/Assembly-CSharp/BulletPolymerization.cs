using UnityEngine;

public class BulletPolymerization : MonoBehaviour, OffensiveInterface
{
	public GameObject bullet;

	private Animator anim;

	public int damage = 1;

	public float power = 15f;

	public float delay = 1f;

	public float range = 6f;

	public bool is_poly = true;

	private GameObject source_object;

	public void SetSourceObject(GameObject value)
	{
		anim = base.transform.GetComponent<Animator>();
		source_object = value;
		Polymerization();
	}

	private void Polymerization()
	{
		anim.SetTrigger("play");
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, range, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
		for (int i = 0; i < array.Length; i++)
		{
			array[i].transform.GetComponent<RGEController>().GetHurt(damage, source_object);
			if (is_poly)
			{
				array[i].transform.GetComponent<RGEController>().GetForce(base.transform.position - array[i].transform.position, power);
			}
			else
			{
				array[i].transform.GetComponent<RGEController>().GetForce(array[i].transform.position - base.transform.position, power);
			}
		}
		if (bullet != null)
		{
			Invoke("ExplodeStart", delay);
			Object.Destroy(base.gameObject, 1f + delay);
		}
		else
		{
			Object.Destroy(base.gameObject, 1f);
		}
	}

	private void ExplodeStart()
	{
		GameObject gameObject = Object.Instantiate(bullet);
		gameObject.transform.position = base.transform.position;
		gameObject.GetComponent<Explode>().damage = 10;
		gameObject.GetComponent<OffensiveInterface>().SetSourceObject(source_object);
	}
}
