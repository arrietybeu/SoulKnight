using UnityEngine;
using UnityEngine.UI;

public class UISwitch : MonoBehaviour
{
	private Text the_text;

	public bool awake;

	[HideInInspector]
	public UIBtnInterface the_mission;

	private void Awake()
	{
		the_text = base.transform.Find("Text").GetComponent<Text>();
	}

	private void Update()
	{
		if (awake)
		{
			if (Input.GetButtonDown("BtnL"))
			{
				CloseBtnClick();
			}
			if (Input.GetButtonDown("BtnR"))
			{
				BtnYesClick();
			}
		}
	}

	public void SetQuestionText(UIBtnInterface value1, string value2)
	{
		the_mission = value1;
		the_text.text = value2;
		awake = true;
	}

	public void BtnYesClick()
	{
		if (awake)
		{
			the_mission.BtnClick1();
			awake = false;
			RGMusicManager.GetInstance().PlayEffect(8);
		}
	}

	public void CloseBtnClick()
	{
		if (awake)
		{
			the_mission.BtnClick2();
			awake = false;
			RGMusicManager.GetInstance().PlayEffect(8);
		}
	}
}
