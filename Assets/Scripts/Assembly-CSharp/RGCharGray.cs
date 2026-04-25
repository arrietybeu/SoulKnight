using UnityEngine;

public class RGCharGray : MonoBehaviour
{
	public int index;

	private void Start()
	{
		if (!RGSaveManager.GetInstance().char_list[index].unlock)
		{
			base.transform.GetComponent<RGController>().GetGray();
		}
	}

	public void UnLockChar()
	{
		base.transform.GetComponent<RGController>().GrayBack();
	}
}
