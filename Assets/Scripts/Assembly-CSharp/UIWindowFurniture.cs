using UnityEngine;
using UnityEngine.UI;

public class UIWindowFurniture : RGUIWindow
{
	private Animator anim_gem;

	private Image img_object;

	private Text text_title;

	private Text text_info;

	private Text text_btn1;

	private Text text_btn2;

	private Text text_gems;

	private UIBtnInterface the_mission;

	private int consume;

	public AudioClip levelup_clip;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		anim_gem = GameObject.Find("/Canvas/text_gems").GetComponent<Animator>();
		img_object = base.transform.Find("img/Image").GetComponent<Image>();
		text_title = base.transform.Find("text_name").GetComponent<Text>();
		text_info = base.transform.Find("text_info").GetComponent<Text>();
		text_btn1 = base.transform.Find("btn_confirm/text1").GetComponent<Text>();
		text_btn2 = base.transform.Find("btn_confirm/text2").GetComponent<Text>();
		text_gems = GameObject.Find("/Canvas/text_gems/Text").GetComponent<Text>();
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

	public void ShowWindow()
	{
		if (!awake)
		{
			RGGameManager.GetInstance().controller.awake = false;
			anim.SetBool("show", true);
			anim_gem.SetBool("show", true);
			awake = true;
			UICanvas.GetInstance().anim.SetBool("show", false);
			UICanvas.GetInstance().anim.SetBool("curtain_alpha", true);
			RGMusicManager.GetInstance().PlayEffect(8);
		}
	}

	public void HideWindow()
	{
		RGGameManager.GetInstance().controller.awake = true;
		awake = false;
		anim.SetBool("show", false);
		anim_gem.SetBool("show", false);
		UICanvas.GetInstance().anim.SetBool("show", true);
		UICanvas.GetInstance().anim.SetBool("curtain_alpha", false);
	}

	public void HideBtnYes(UIBtnInterface value)
	{
		the_mission = value;
		base.transform.Find("btn_confirm").gameObject.SetActive(false);
	}

	public void SetInfo(Sprite value1, string value2, string value3, string value4, int value5, UIBtnInterface value6)
	{
		img_object.sprite = value1;
		text_title.text = value2;
		text_info.text = value3;
		text_btn1.text = value4;
		text_btn2.text = "g" + value5;
		consume = value5;
		the_mission = value6;
	}

	public void SetInfo(Sprite value1, string value2, string value3, UIBtnInterface value6)
	{
		img_object.sprite = value1;
		text_title.text = value2;
		text_info.text = value3;
		the_mission = value6;
	}

	public void BtnYesClick()
	{
		if (awake)
		{
			if (RGSaveManager.GetInstance().ConsumeGem(consume))
			{
				text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
				RGMusicManager.GetInstance().PlayEffect(levelup_clip);
				the_mission.BtnClick1();
			}
			else
			{
				RGGameManager.GetInstance().ShowUIWinowShop(this);
			}
		}
	}

	public void CloseBtnClick()
	{
		if (awake)
		{
			awake = false;
			anim.SetBool("show", false);
			anim_gem.SetBool("show", false);
			UICanvas.GetInstance().anim.SetBool("show", true);
			UICanvas.GetInstance().anim.SetBool("curtain_alpha", false);
			RGMusicManager.GetInstance().PlayEffect(8);
			RGGameManager.GetInstance().controller.awake = true;
			the_mission.BtnClick2();
		}
	}
}
