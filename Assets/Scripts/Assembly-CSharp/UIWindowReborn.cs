using UnityEngine;

public class UIWindowReborn : RGUIWindow
{
	public AudioClip audio_clip;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		if (!Singleton<SDKManager>.Inst.isRewardVideoReady)
		{
			base.transform.Find("btn_yes").gameObject.SetActive(false);
			base.transform.Find("img_bg").GetComponent<RectTransform>().sizeDelta = new Vector2(430f, 320f);
			base.transform.Find("btn_close").GetComponent<RectTransform>().localPosition = new Vector3(-110f, -60f, 0f);
			base.transform.Find("btn_gem").GetComponent<RectTransform>().localPosition = new Vector3(80f, -60f, 0f);
		}
	}

	private void Start()
	{
		UICanvas.GetInstance().ShowGem();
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
			UICanvas.GetInstance().UpdateGemText();
			UICanvas.GetInstance().anim.SetBool("show", false);
			anim.SetBool("show", true);
			awake = true;
		}
	}

	public void BtnYesClick()
	{
		if (awake)
		{
			RGGameProcess.GetInstance().need_ad = true;
			RGGameManager.GetInstance().controller.Reborn();
			awake = false;
			anim.SetBool("show", false);
			UICanvas.GetInstance().anim.SetBool("show", true);
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
			UICanvas.GetInstance().HideGem();
			RGGameManager.GetInstance().ShowTempMessage("I_reborn_AD", 3f);
			Object.Destroy(base.gameObject, 0.5f);
			GoogleAnalyticsV4.instance.LogEvent("Game", "reborn", "AD", 1L);
		}
	}

	public void BtnGemClick()
	{
		if (awake && RGSaveManager.GetInstance().ConsumeGem(200))
		{
			UICanvas.GetInstance().UpdateGemText();
			RGGameManager.GetInstance().controller.Reborn();
			awake = false;
			anim.SetBool("show", false);
			UICanvas.GetInstance().anim.SetBool("show", true);
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
			UICanvas.GetInstance().HideGem();
			Object.Destroy(base.gameObject, 0.5f);
			GoogleAnalyticsV4.instance.LogEvent("Game", "reborn", "Gem", 1L);
		}
		else
		{
			RGGameManager.GetInstance().ShowUIWinowShop(this);
		}
	}

	public void CloseBtnClick()
	{
		if (awake)
		{
			RGGameProcess.GetInstance().GameFail();
			awake = false;
			anim.SetBool("show", false);
			UICanvas.GetInstance().anim.SetBool("show", true);
			RGMusicManager.GetInstance().PlayEffect(8);
			UICanvas.GetInstance().HideGem();
			Object.Destroy(base.gameObject, 0.5f);
			GoogleAnalyticsV4.instance.LogEvent("Game", "reborn", "No_reborn", 1L);
		}
	}
}
