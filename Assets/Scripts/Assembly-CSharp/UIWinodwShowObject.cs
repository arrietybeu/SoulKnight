using UnityEngine;
using UnityEngine.UI;

public class UIWinodwShowObject : RGUIWindow
{
	private Text text_name;

	private Image img_icon;

	public AudioClip audio_clip;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		text_name = base.transform.Find("Text").GetComponent<Text>();
		img_icon = base.transform.Find("img_icon").GetComponent<Image>();
	}

	private void Start()
	{
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		Time.timeScale = 0f;
	}

	private void Update()
	{
		if (awake)
		{
			if (Input.GetButtonDown("BtnL"))
			{
				BtnClick();
			}
			if (Input.GetButtonDown("BtnR"))
			{
				BtnClick();
			}
		}
	}

	public void SetUpWindow(Sprite object_icon, string object_name)
	{
		img_icon.sprite = object_icon;
		text_name.text = object_name;
		awake = true;
	}

	public void BtnClick()
	{
		if (awake)
		{
			Time.timeScale = 1f;
			anim.SetTrigger("hide");
			awake = false;
			RGMusicManager.GetInstance().PlayEffect(8);
			Object.Destroy(base.gameObject, 0.5f);
		}
	}
}
