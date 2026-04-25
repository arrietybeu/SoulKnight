using UnityEngine;
using UnityEngine.UI;

public class UIWinodwExhibition : RGUIWindow
{
	private Image[] star_list = new Image[5];

	private Image object_icon;

	private Text object_name;

	private Text object_info;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		object_icon = base.transform.Find("bg/plane/img").GetComponent<Image>();
		object_name = base.transform.Find("bg/name").GetComponent<Text>();
		object_info = base.transform.Find("plane_bottom/Text").GetComponent<Text>();
		for (int i = 1; i < 6; i++)
		{
			star_list[i - 1] = base.transform.Find("bg/start_bar/s" + i).GetComponent<Image>();
		}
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
				CloseBtnClick();
			}
		}
	}

	public void ShowWindow(Sprite icon, string name, string info, int level)
	{
		if (awake)
		{
			return;
		}
		RGGameManager.GetInstance().controller.awake = false;
		UICanvas.GetInstance().anim.SetBool("show", false);
		UICanvas.GetInstance().anim.SetBool("curtain_alpha", true);
		object_icon.sprite = icon;
		object_name.text = name;
		object_info.text = info;
		for (int i = 0; i < 5; i++)
		{
			if (i < level)
			{
				star_list[i].color = new Color(1f, 1f, 1f);
			}
			else
			{
				star_list[i].color = new Color(0.2f, 0.2f, 0.2f);
			}
		}
		if (level == 0)
		{
			object_icon.color = new Color(0f, 0f, 0f);
		}
		anim.SetBool("show", true);
		awake = true;
	}

	public void CloseBtnClick()
	{
		if (awake)
		{
			UICanvas.GetInstance().anim.SetBool("show", true);
			UICanvas.GetInstance().anim.SetBool("curtain_alpha", false);
			RGGameManager.GetInstance().controller.awake = true;
			awake = false;
			anim.SetBool("show", false);
			RGMusicManager.GetInstance().PlayEffect(8);
			Object.Destroy(base.gameObject, 0.5f);
		}
	}
}
