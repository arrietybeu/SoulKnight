using UnityEngine;

public class RGSword : MonoBehaviour
{
	public int camp;

	[HideInInspector]
	public GameObject source_objcet;

	private void Start()
	{
		Object.Destroy(base.gameObject, 2f);
	}

	public void UpdateAttribute(GameObject the_source_object, int value1, float value2, int value4)
	{
		source_objcet = the_source_object;
		base.transform.Find("b").GetComponent<RGSwordTrigger>().SetInfo(value1, camp, value2, value4);
	}
}
