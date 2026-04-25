using I2.Loc;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UITitle : MonoBehaviour
{
	private Animator anim;

	public Animator button_bar_anim;

	private Animator anim_text_tap;

	private bool can_click = true;

	private bool btn_n_can_click = true;

	private bool btn_c_can_click = true;

	public GameObject music_object;

	public GameObject process_object;

	public AudioClip bgm_clip;

	public AudioClip btn_clip;

	public string[] level_info;

	private Image icon_bgm;

	private Image icon_effect;

	private Color light_color = new Color(0.6901961f, 31f / 51f, 41f / 85f);

	private Color back_color = new Color(0.34509805f, 0.3019608f, 0.24313726f);

	private bool click_menu;

	private void Awake()
	{
		icon_bgm = base.transform.Find("window_setting/button_bgm/Image").GetComponent<Image>();
		icon_effect = base.transform.Find("window_setting/button_effect/Image").GetComponent<Image>();
		if (GameObject.Find("/RGMusicManager") == null)
		{
			GameObject gameObject = Object.Instantiate(music_object);
			gameObject.name = "RGMusicManager";
		}
		if (GameObject.Find("/RGGameProcess") == null)
		{
			GameObject gameObject2 = Object.Instantiate(process_object);
			gameObject2.name = "RGGameProcess";
		}
	}

	private void Start()
	{
		anim = base.transform.GetComponent<Animator>();
		anim_text_tap = base.transform.Find("tap_to_start").GetComponent<Animator>();
		RGMusicManager.GetInstance().PlayBGM(bgm_clip);
		if (RGMusicManager.GetInstance().open_bgm)
		{
			icon_bgm.color = light_color;
		}
		else
		{
			icon_bgm.color = back_color;
		}
		if (RGMusicManager.GetInstance().open_effect)
		{
			icon_effect.color = light_color;
		}
		else
		{
			icon_effect.color = back_color;
		}
		if (PlayerPrefs.GetInt("first_game", 0) == 0)
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			if (systemLanguage == SystemLanguage.Chinese || systemLanguage == SystemLanguage.ChineseSimplified || systemLanguage == SystemLanguage.ChineseTraditional)
			{
				SwitchLanguage("Chinese");
			}
			else
			{
				SwitchLanguage("English");
			}
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.H))
		{
			OnBtnClick();
		}
		if (Input.GetButtonDown("BtnL"))
		{
			if (can_click)
			{
				OnBtnClick();
			}
			else
			{
				BtnNewGameClick();
			}
		}
		if (Input.GetButtonDown("BtnR"))
		{
			if (can_click)
			{
				OnBtnClick();
			}
			else
			{
				BtnContinueClick();
			}
		}
	}

	public void ShowSettingBar()
	{
		anim.SetBool("show_setting_bar", true);
		can_click = false;
	}

	private void HideSettingBar()
	{
		anim.SetBool("show_setting_bar", false);
		can_click = true;
		if (anim.GetBool("show_language"))
		{
			anim.SetBool("show_language", false);
		}
	}

	public void OnBtnClick()
	{
		if (anim.GetBool("show_setting_bar") && !click_menu)
		{
			HideSettingBar();
		}
		else if (can_click)
		{
			anim_text_tap.SetTrigger("hide");
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
			if (bool.Parse(PlayerPrefs.GetString("has_save_date", "false")))
			{
				anim.SetTrigger("click");
				GameObject.Find("/Canvas/button_bar/btn_continue/level_info").GetComponent<Text>().text = level_info[PlayerPrefs.GetInt("this_index", 0) + 1];
				button_bar_anim.SetBool("show", true);
				can_click = false;
			}
			else
			{
				anim.SetTrigger("click");
				Invoke("NextScene", 1f);
				can_click = false;
			}
		}
	}

	private void NextScene()
	{
		if (PlayerPrefs.GetInt("first_game", 0) == 1)
		{
			SceneManager.LoadScene("HeroRoom");
			return;
		}
		PlayerPrefs.SetInt("first_game", 1);
		RGGameProcess.GetInstance().this_index = -1;
		SceneManager.LoadScene("Scene_Plot");
	}

	public void BtnNewGameClick()
	{
		if (btn_n_can_click)
		{
			anim.SetTrigger("click");
			Invoke("NextScene", 1f);
			btn_n_can_click = false;
			PlayerPrefs.SetString("has_save_date", "false");
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
		}
	}

	public void BtnContinueClick()
	{
		if (btn_c_can_click)
		{
			RGGameProcess.GetInstance().LoadSavedGame();
			btn_c_can_click = false;
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
		}
	}

	public void BtnGooglePlayClick()
	{
		RGGameProcess.GetInstance().LoginGooglePlay();
	}

	public void SwitchLanguage(string language)
	{
		if (LocalizationManager.HasLanguage(language))
		{
			LocalizationManager.CurrentLanguage = language;
		}
	}

	public void BtnBgmClick()
	{
		if (RGMusicManager.GetInstance().SwitchBgmOpen())
		{
			icon_bgm.color = light_color;
		}
		else
		{
			icon_bgm.color = back_color;
		}
		RGMusicManager.GetInstance().PlayEffect(btn_clip);
	}

	public void BtnEffectClick()
	{
		if (RGMusicManager.GetInstance().SwitchEffectOpen())
		{
			icon_effect.color = light_color;
		}
		else
		{
			icon_effect.color = back_color;
		}
		RGMusicManager.GetInstance().PlayEffect(btn_clip);
	}

	public void BtnLanguageClick()
	{
		if (anim.GetBool("show_language"))
		{
			anim.SetBool("show_language", false);
		}
		else
		{
			anim.SetBool("show_language", true);
		}
	}
}
