using UnityEngine;

public class BuffElectric : RGBuff, OffensiveInterface
{
	private GameObject source_object;

	private void Start()
	{
		if (is_enemy)
		{
			base.transform.parent.GetComponent<RGEController>().Dizzy(buff_time * base.transform.parent.GetComponent<RGEController>().buff_immune);
			Object.Destroy(base.gameObject, buff_time * base.transform.parent.GetComponent<RGEController>().buff_immune);
		}
	}

	public void SetSourceObject(GameObject value)
	{
		source_object = value;
	}
}
