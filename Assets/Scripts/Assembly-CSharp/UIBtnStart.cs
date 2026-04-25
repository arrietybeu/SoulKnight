using UnityEngine;

public class UIBtnStart : MonoBehaviour
{
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.H))
		{
			OnBtnClick();
		}
	}

	public void OnBtnClick()
	{
		RGGameProcess.GetInstance().NextScene();
	}
}
