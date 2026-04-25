using UnityEngine;
using UnityEngine.UI;

public class UIWinodwShop : RGUIWindow
{
	private RGUIWindow higher_winodw;

	private Text text_gems;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		text_gems = GameObject.Find("/Canvas/text_gems/Text").GetComponent<Text>();
	}

	private void Update()
	{
		if (awake && Input.GetButtonUp("BtnB"))
		{
			BtnBackClick();
		}
	}

	public void ShowWindow(RGUIWindow value)
	{
		if (!awake)
		{
			anim.SetBool("show", true);
			awake = true;
			higher_winodw = value;
			higher_winodw.awake = false;
		}
	}

	public void BtnBackClick()
	{
		if (awake)
		{
			anim.SetBool("show", false);
			awake = false;
			higher_winodw.awake = true;
			RGMusicManager.GetInstance().PlayEffect(8);
			Object.Destroy(base.gameObject, 0.5f);
		}
	}

	public void BtnOption1Click()
	{
		if (awake && Singleton<SDKManager>.Inst.isRewardVideoReady)
		{
			Singleton<SDKManager>.Inst.SetVideoCompleteListener(GetCoinVideo);
			Singleton<SDKManager>.Inst.ShowRewardVideo();
		}
	}

	public void BtnOption2Click()
	{
		if (awake)
		{
			Singleton<SDKManager>.Inst.BuyCoin(0, BuyCoin1);
		}
	}

	public void BtnOption3Click()
	{
		if (awake)
		{
			Singleton<SDKManager>.Inst.BuyCoin(1, BuyCoin2);
		}
	}

	public void BtnOption4Click()
	{
		if (awake)
		{
			Singleton<SDKManager>.Inst.BuyCoin(2, BuyCoin3);
		}
	}

	private void GetCoinVideo(bool value)
	{
		if (value)
		{
			RGSaveManager.GetInstance().AddGem(200);
			text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
			BtnBackClick();
			RGGameManager.GetInstance().ShowUIWinowObject(base.transform.Find("option1/Image").GetComponent<Image>().sprite, "200G");
		}
	}

	private void BuyCoin1(bool value)
	{
		if (value)
		{
			RGSaveManager.GetInstance().AddGem(5000);
			text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
			BtnBackClick();
			RGGameManager.GetInstance().ShowUIWinowObject(base.transform.Find("option2/Image").GetComponent<Image>().sprite, "5000G");
		}
	}

	private void BuyCoin2(bool value)
	{
		if (value)
		{
			RGSaveManager.GetInstance().AddGem(12000);
			text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
			BtnBackClick();
			RGGameManager.GetInstance().ShowUIWinowObject(base.transform.Find("option3/Image").GetComponent<Image>().sprite, "12000G");
		}
	}

	private void BuyCoin3(bool value)
	{
		if (value)
		{
			RGSaveManager.GetInstance().AddGem(25000);
			text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
			BtnBackClick();
			RGGameManager.GetInstance().ShowUIWinowObject(base.transform.Find("option4/Image").GetComponent<Image>().sprite, "25000G");
		}
	}

	public void OnAdRewardSuccess(string ret)
	{
		RGSaveManager.GetInstance().AddGem(200);
		text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
		BtnBackClick();
		RGGameManager.GetInstance().ShowUIWinowObject(base.transform.Find("option1/Image").GetComponent<Image>().sprite, "200G");
	}
}
