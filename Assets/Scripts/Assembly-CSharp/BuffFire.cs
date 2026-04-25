using UnityEngine;

public class BuffFire : RGBuff, OffensiveInterface
{
	private GameObject source_object;

	public void SetSourceObject(GameObject value)
	{
		source_object = value;
	}

	private void Start()
	{
		if (is_enemy)
		{
			base.transform.parent.GetComponent<RGEController>().role_attribute.ChangeSpeedNE("fire", 0.3f, buff_time * base.transform.parent.GetComponent<RGEController>().buff_immune);
			Object.Destroy(base.gameObject, buff_time * base.transform.parent.GetComponent<RGEController>().buff_immune);
		}
		else
		{
			base.transform.parent.GetComponent<RGController>().role_attribute.ChangeSpeedNE("fire", 0.3f, buff_time);
			Object.Destroy(base.gameObject, buff_time);
		}
		GetHurt();
	}

	private void GetHurt()
	{
		if (is_enemy)
		{
			if (RGGameProcess.GetInstance().buff_immune_fire)
			{
				base.transform.parent.GetComponent<RGEController>().GetHurt(3, source_object);
			}
			else
			{
				base.transform.parent.GetComponent<RGEController>().GetHurt(2, source_object);
			}
			Invoke("GetHurt", 0.5f);
		}
		else
		{
			base.transform.parent.GetComponent<RGController>().GetHurt(1, source_object);
			Invoke("GetHurt", 1f);
		}
	}
}
