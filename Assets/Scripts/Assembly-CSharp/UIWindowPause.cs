using UnityEngine;
using UnityEngine.UI;

public class UIWindowPause : MonoBehaviour
{
	private Animator anim;

	public bool awake;

	private Color color_light = new Color(0.8f, 56f / 85f, 0.44313726f);

	private Color color_back = new Color(0.34509805f, 0.3019608f, 0.24313726f);

	public Sprite[] player_sprite_list;

	public Sprite[] buff_sprite_list;

	private Image[] img_buff_list = new Image[5];

	private Image img_player;

	private Image img_btn_setting;

	private bool show_setting_bar;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		img_player = base.transform.Find("img_hero/Image").GetComponent<Image>();
		img_btn_setting = base.transform.Find("btn_setting/Image").GetComponent<Image>();
	}

	private void Start()
	{
		UpdateInfo();
	}

	private void Update()
	{
		if (awake)
		{
			if (Input.GetButtonDown("BtnL"))
			{
				BtnHomeClick();
			}
			if (Input.GetButtonDown("BtnR"))
			{
				BtnSettingClick();
			}
		}
	}

	public void UpdateInfo()
	{
		img_player.sprite = player_sprite_list[RGGameProcess.GetInstance().player_index - 1];
		for (int i = 0; i < 5; i++)
		{
			img_buff_list[i] = base.transform.Find("buff_list/b" + (i + 1)).GetComponent<Image>();
			img_buff_list[i].sprite = buff_sprite_list[RGGameProcess.GetInstance().buff_index_list[i]];
		}
	}

	public void ShowWindow()
	{
		if (!awake)
		{
			anim.SetBool("show", true);
			awake = true;
			UICanvas.GetInstance().anim.SetBool("show", false);
			UICanvas.GetInstance().anim.SetBool("curtain_alpha", true);
			Time.timeScale = 0f;
			RGMusicManager.GetInstance().PlayEffect(8);
		}
	}

	public void BtnHomeClick()
	{
		if (awake)
		{
			Time.timeScale = 1f;
			RGGameManager.GetInstance().BtnRetryClick();
			RGMusicManager.GetInstance().PlayEffect(8);
		}
	}

	public void BtnContinueClick()
	{
		if (awake)
		{
			awake = false;
			anim.SetBool("show", false);
			Time.timeScale = 1f;
			UICanvas.GetInstance().HideBtnRec();
			UICanvas.GetInstance().anim.SetBool("show", true);
			UICanvas.GetInstance().anim.SetBool("curtain_alpha", false);
			if (show_setting_bar)
			{
				UICanvas.GetInstance().ShowUISettingBar(false);
				show_setting_bar = false;
				img_btn_setting.color = color_light;
			}
			RGMusicManager.GetInstance().PlayEffect(8);
		}
	}

	public void BtnSettingClick()
	{
		if (awake)
		{
			show_setting_bar = !show_setting_bar;
			if (show_setting_bar)
			{
				img_btn_setting.color = color_back;
				UICanvas.GetInstance().ShowUISettingBar(true);
			}
			else
			{
				img_btn_setting.color = color_light;
				UICanvas.GetInstance().ShowUISettingBar(false);
			}
			RGMusicManager.GetInstance().PlayEffect(8);
		}
	}

	public void SetPlayerImg()
	{
		img_player.sprite = player_sprite_list[RGGameProcess.GetInstance().player_index - 1];
	}
}
