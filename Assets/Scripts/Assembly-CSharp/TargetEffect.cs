using UnityEngine;

public class TargetEffect : MonoBehaviour
{
	private GameObject target_obj;

	private GameObject source_obj;

	private Animator anim;

	private bool has_name;

	private string obj_name = string.Empty;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
	}

	public void SetTarget(GameObject obj, GameObject s_obj)
	{
		target_obj = obj;
		source_obj = s_obj;
		anim.SetTrigger("play");
		Invoke("ReleasedAtk", 1.2f);
		Invoke("CreateEffect", 0.9f);
	}

	public void SetTarget(GameObject obj)
	{
		target_obj = obj;
		anim.SetTrigger("play");
		Invoke("Released", 1.2f);
		Invoke("CreateEffect", 0.9f);
	}

	public void SetTarget(GameObject obj, string value)
	{
		target_obj = obj;
		has_name = true;
		obj_name = value;
		anim.SetTrigger("play");
		Invoke("Released", 1.2f);
		Invoke("CreateEffect", 0.9f);
	}

	private void CreateEffect()
	{
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect04, base.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.Find("img").GetComponent<SpriteRenderer>().color = new Color(0.9f, 0.1f, 0.1f);
	}

	private void ReleasedAtk()
	{
		if (target_obj != null)
		{
			GameObject gameObject = Object.Instantiate(target_obj);
			gameObject.GetComponent<OffensiveInterface>().SetSourceObject(source_obj);
			gameObject.transform.position = base.transform.position;
			gameObject.transform.parent = base.transform.parent;
			if (has_name)
			{
				gameObject.name = obj_name;
			}
		}
		Object.Destroy(base.gameObject, 0.3f);
	}

	private void Released()
	{
		if (target_obj != null)
		{
			GameObject gameObject = Object.Instantiate(target_obj);
			gameObject.transform.position = base.transform.position;
			gameObject.transform.parent = base.transform.parent;
			if (has_name)
			{
				gameObject.name = obj_name;
			}
		}
		Object.Destroy(base.gameObject, 0.3f);
	}
}
