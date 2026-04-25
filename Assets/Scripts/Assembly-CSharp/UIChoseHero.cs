using Com.LuisPedroFonseca.ProCamera2D;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class UIChoseHero : RGUIWindow
{
	public GameObject[] hero_list;

	public Sprite[] skill_icons;

	public Sprite[] hero_sprite;

	public Sprite[] pet_sprite;

	public Animator anim_camera;

	public AudioClip levelup_clip;

	public AudioClip start_clip;

	private GameObject pet;

	private UIHeroInfo hero_info;

	private UILevelBar level_bar;

	private Transform temp_target;

	private Transform btn_levelup;

	private Transform btn_confirm;

	private int temp_index;

	private int this_index;

	private int temp_pet_index;

	private int this_pet_index;

	private Text hero_name;

	private Text skill_name;

	private Text skill_info;

	private Text text_levelup_1;

	private Text text_levelup_2;

	private Text text_level;

	private Image skill_icon;

	private bool pet_mode;

	private bool has_chose;

	private bool first_select = true;

	private void Awake()
	{
		pet = GameObject.Find("pet");
		btn_confirm = base.transform.Find("mask_down/btn_ok");
		btn_levelup = base.transform.Find("mask_down/btn_levelup");
		temp_target = GameObject.Find("/room").transform;
		anim = base.transform.GetComponent<Animator>();
		hero_info = base.transform.Find("ui_left").GetComponent<UIHeroInfo>();
		level_bar = base.transform.Find("star_bar").GetComponent<UILevelBar>();
		hero_name = base.transform.Find("mask_up/text_name").GetComponent<Text>();
		skill_name = base.transform.Find("ui_rigjt/title").GetComponent<Text>();
		skill_info = base.transform.Find("ui_rigjt/info").GetComponent<Text>();
		text_levelup_1 = base.transform.Find("mask_down/btn_levelup/Text1").GetComponent<Text>();
		text_levelup_2 = base.transform.Find("mask_down/btn_levelup/Text2").GetComponent<Text>();
		text_level = base.transform.Find("ui_left/text_level").GetComponent<Text>();
		skill_icon = base.transform.Find("ui_rigjt/icon").GetComponent<Image>();
	}

	private void Start()
	{
		UICanvas.GetInstance().UpdateGemText();
		UICanvas.GetInstance().ShowGem();
		this_pet_index = RGSaveManager.GetInstance().LoadLastPetIndex();
		if (PlayerPrefs.GetInt("first_in_room", 0) == 0)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("UI/ui_teaching")) as GameObject;
			gameObject.transform.SetParent(UICanvas.GetInstance().transform, false);
			PlayerPrefs.SetInt("first_in_room", 1);
			GoogleAnalyticsV4.instance.LogEvent("Game", "game_process", "new_player", 1L);
		}
	}

	private void Update()
	{
		if (Input.GetButtonUp("BtnA") && !first_select && !has_chose && RGSaveManager.GetInstance().char_list[this_index].unlock)
		{
			BtnConfirm();
			has_chose = true;
		}
		if (Input.GetButtonUp("BtnB") && !first_select && !has_chose && btn_levelup.gameObject.activeInHierarchy)
		{
			BtnLevelUp();
		}
		if (Input.GetButtonDown("BtnL") && !has_chose)
		{
			if (first_select)
			{
				first_select = false;
			}
			else
			{
				this_index--;
				if (this_index < 0)
				{
					this_index = 7;
				}
			}
			GetChoice(this_index);
		}
		if (!Input.GetButtonDown("BtnR") || has_chose)
		{
			return;
		}
		if (first_select)
		{
			first_select = false;
		}
		else
		{
			this_index++;
			if (this_index > 7)
			{
				this_index = 0;
			}
		}
		GetChoice(this_index);
	}

	public void GetChoicePet()
	{
		ProCamera2D.Instance.RemoveAllCameraTargets();
		ProCamera2D.Instance.AddCameraTarget(pet.transform, 1f, 1f, 0f, new Vector2(0f, 0.6f));
		anim.SetBool("show_ui_pet", true);
		anim_camera.SetTrigger("narrow");
		awake = true;
		hero_name.text = ScriptLocalization.Get("Pet_name_" + (this_pet_index + 1));
		temp_pet_index = this_pet_index;
		btn_confirm.gameObject.SetActive(false);
		btn_levelup.gameObject.SetActive(false);
		pet_mode = true;
	}

	public void PetBtnNext(int value)
	{
		if (value > 0)
		{
			temp_pet_index++;
			if (temp_pet_index > 4)
			{
				temp_pet_index = 0;
			}
		}
		else
		{
			temp_pet_index--;
			if (temp_pet_index < 0)
			{
				temp_pet_index = 4;
			}
		}
		if (RGSaveManager.GetInstance().pet_list[temp_pet_index])
		{
			pet.GetComponent<RGPetController>().GrayBack();
			btn_confirm.gameObject.SetActive(false);
			btn_levelup.gameObject.SetActive(false);
			this_pet_index = temp_pet_index;
		}
		else
		{
			btn_confirm.gameObject.SetActive(false);
			btn_levelup.gameObject.SetActive(true);
			text_levelup_1.text = ScriptLocalization.Get("UNLOCK");
			text_levelup_2.text = "g" + RGSaveManager.GetInstance().pet_gems;
			pet.GetComponent<RGPetController>().GetGray();
		}
		hero_name.text = ScriptLocalization.Get("Pet_name_" + (temp_pet_index + 1));
		pet.GetComponent<RGPetController>().anim.SetInteger("index", temp_pet_index + 1);
		pet.GetComponent<RGPetController>().anim.SetTrigger("reset");
	}

	public void GetChoice(int value)
	{
		awake = true;
		pet_mode = false;
		int level = RGSaveManager.GetInstance().char_list[value].level;
		if (RGSaveManager.GetInstance().char_list[value].unlock)
		{
			btn_confirm.gameObject.SetActive(true);
			if (level < 5)
			{
				btn_levelup.gameObject.SetActive(true);
				text_levelup_1.text = ScriptLocalization.Get("UPGRADE");
				text_levelup_2.text = "g" + RGSaveManager.GetInstance().c_levelup_gems[level];
			}
			else
			{
				btn_levelup.gameObject.SetActive(false);
			}
		}
		else
		{
			btn_confirm.gameObject.SetActive(false);
			btn_levelup.gameObject.SetActive(true);
			text_levelup_1.text = ScriptLocalization.Get("UNLOCK");
			if (value > 4)
			{
				text_levelup_2.text = ScriptLocalization.Get("buy1");
			}
			else
			{
				text_levelup_2.text = "g" + RGSaveManager.GetInstance().c_gems[value];
			}
			text_level.text = ScriptLocalization.Get("LEVEL") + RGSaveManager.GetInstance().char_list[value].level;
		}
		ProCamera2D.Instance.RemoveAllCameraTargets();
		ProCamera2D.Instance.AddCameraTarget(hero_list[value].transform, 1f, 1f, 0f, new Vector2(0f, 1f));
		anim.SetBool("show_ui", true);
		anim_camera.SetTrigger("narrow");
		hero_name.text = ScriptLocalization.Get("Character" + (value + 1) + "_name");
		skill_name.text = ScriptLocalization.Get("Character" + (value + 1) + "_skill_name");
		skill_info.text = ScriptLocalization.Get("Character" + (value + 1) + "_skill_info");
		if (level == 5)
		{
			skill_info.text = skill_info.text + "\n" + ScriptLocalization.Get("Character" + (value + 1) + "_skill_x");
		}
		skill_icon.sprite = skill_icons[value];
		hero_info.GetChoice(value, RGSaveManager.GetInstance().char_list[value].level);
		level_bar.ShowLevelBar(RGSaveManager.GetInstance().char_list[value].level, value);
		anim.SetBool("show_star_bar", true);
		temp_index = value;
		hero_list[temp_index].GetComponent<Animator>().enabled = true;
	}

	public void BtnBack()
	{
		if (awake)
		{
			ProCamera2D.Instance.RemoveAllCameraTargets();
			ProCamera2D.Instance.AddCameraTarget(temp_target, 1f, 1f, 0f, new Vector2(0f, 1f));
			anim_camera.SetTrigger("enlarge");
			awake = false;
			if (pet_mode)
			{
				pet.GetComponent<RGPetController>().anim.SetInteger("index", this_pet_index + 1);
				pet.GetComponent<RGPetController>().anim.SetTrigger("reset");
				pet.GetComponent<RGPetController>().GrayBack();
				anim.SetBool("show_ui_pet", false);
			}
			else
			{
				hero_list[temp_index].GetComponent<Animator>().enabled = false;
				anim.SetBool("show_ui", false);
				anim.SetBool("show_star_bar", false);
			}
			RGMusicManager.GetInstance().PlayEffect(8);
		}
	}

	public void BtnConfirm()
	{
		if (awake)
		{
			anim.SetBool("show_ui", false);
			anim.SetBool("show_star_bar", false);
			UICanvas.GetInstance().HideGem();
			anim_camera.SetTrigger("enlarge");
			awake = false;
			if (RGSaveManager.GetInstance().char_list[temp_index].unlock)
			{
				this_index = temp_index;
				GetChoice();
			}
			Object.Destroy(base.gameObject, 1f);
			base.enabled = false;
			RGMusicManager.GetInstance().PlayEffect(start_clip);
		}
	}

	public void BtnLevelUp()
	{
		if (!awake)
		{
			return;
		}
		if (pet_mode)
		{
			if (RGSaveManager.GetInstance().PetUnLock(temp_pet_index))
			{
				UICanvas.GetInstance().UpdateGemText();
				btn_levelup.gameObject.SetActive(false);
				pet.GetComponent<RGPetController>().GrayBack();
				this_pet_index = temp_pet_index;
				GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect05);
				gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
				gameObject.transform.position = pet.transform.position;
				RGGameManager.GetInstance().ShowUIWinowObject(pet_sprite[temp_pet_index], ScriptLocalization.Get("Pet_name_" + (temp_pet_index + 1)));
				GoogleAnalyticsV4.instance.LogEvent("Game", "unlock_pet", "pet" + temp_pet_index, 1L);
			}
			else
			{
				RGGameManager.GetInstance().ShowUIWinowShop(this);
			}
		}
		else if (RGSaveManager.GetInstance().char_list[temp_index].unlock)
		{
			int level = RGSaveManager.GetInstance().char_list[temp_index].level;
			if (RGSaveManager.GetInstance().HeroLevelUp(temp_index))
			{
				RGGameManager.GetInstance().ShowMessage(ScriptLocalization.Get("C_level_up_" + level), 1f);
				level = RGSaveManager.GetInstance().char_list[temp_index].level;
				text_level.text = ScriptLocalization.Get("LEVEL") + level;
				UICanvas.GetInstance().UpdateGemText();
				hero_info.GetChoice(temp_index, RGSaveManager.GetInstance().char_list[temp_index].level);
				level_bar.ShowLevelBar(RGSaveManager.GetInstance().char_list[temp_index].level, temp_index);
				if (level < 5)
				{
					text_levelup_1.text = ScriptLocalization.Get("UPGRADE");
					text_levelup_2.text = "g" + RGSaveManager.GetInstance().c_levelup_gems[level];
				}
				else
				{
					skill_info.text = skill_info.text + "\n" + ScriptLocalization.Get("Character" + (temp_index + 1) + "_skill_x");
					btn_levelup.gameObject.SetActive(false);
				}
				GameObject gameObject2 = Object.Instantiate(RGGameManager.GetInstance().effect05);
				gameObject2.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
				gameObject2.transform.position = hero_list[temp_index].transform.position;
				RGMusicManager.GetInstance().PlayEffect(levelup_clip);
				GoogleAnalyticsV4.instance.LogEvent("Game", "level_up_player", "player" + (temp_index + 1) + "_" + level, 1L);
			}
			else
			{
				RGGameManager.GetInstance().ShowUIWinowShop(this);
			}
		}
		else if (temp_index > 4)
		{
			if (temp_index == 5)
			{
				Singleton<SDKManager>.Inst.BuyRole("engineer", UnLockRole5);
			}
			if (temp_index == 6)
			{
				Singleton<SDKManager>.Inst.BuyRole("vampire", UnLockRole6);
			}
			if (temp_index == 7)
			{
				Singleton<SDKManager>.Inst.BuyRole("paladin", UnLockRole7);
			}
		}
		else if (RGSaveManager.GetInstance().HeroUnLock(temp_index))
		{
			UICanvas.GetInstance().UpdateGemText();
			text_levelup_1.text = ScriptLocalization.Get("UPGRADE");
			text_levelup_2.text = "g" + RGSaveManager.GetInstance().c_levelup_gems[0];
			btn_confirm.gameObject.SetActive(true);
			hero_list[temp_index].GetComponent<RGCharGray>().UnLockChar();
			GameObject gameObject3 = Object.Instantiate(RGGameManager.GetInstance().effect05);
			gameObject3.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject3.transform.position = hero_list[temp_index].transform.position;
			RGGameManager.GetInstance().ShowUIWinowObject(hero_sprite[temp_index], ScriptLocalization.Get("Character" + (temp_index + 1) + "_name"));
			GoogleAnalyticsV4.instance.LogEvent("Game", "unlock_player", "player" + (temp_index + 1), 1L);
		}
		else
		{
			RGGameManager.GetInstance().ShowUIWinowShop(this);
		}
	}

	public void GetChoice()
	{
		if (!RGSaveManager.GetInstance().pet_list[this_pet_index] || !RGSaveManager.GetInstance().char_list[this_index].unlock)
		{
			return;
		}
		ProCamera2D.Instance.HorizontalFollowSmoothness = 0.3f;
		ProCamera2D.Instance.VerticalFollowSmoothness = 0.3f;
		ProCamera2D.Instance.RemoveAllCameraTargets();
		RGGameProcess.GetInstance().player_index = this_index + 1;
		RGGameProcess.GetInstance().pet_index = this_pet_index + 1;
		RGSaveManager.GetInstance().SaveLastPetIndex(this_pet_index);
		UICanvas.GetInstance().SetWindowPausePlayer();
		hero_list[this_index].name = "player";
		hero_list[this_index].transform.localScale = new Vector3(1f, 1f, 1f);
		RGGameManager.GetInstance().player = hero_list[this_index].transform;
		hero_list[this_index].transform.Find("talk").gameObject.SetActive(false);
		RGGameManager.GetInstance().controller = hero_list[this_index].GetComponent<RGController>();
		RGGameManager.GetInstance().controller.GetChose();
		GameObject.Find("/pet").GetComponent<RGPetController>().master_tf = hero_list[this_index].transform;
		GameObject.Find("/pet").GetComponent<RGPetController>().awake = true;
		GameObject.Find("/pet").GetComponent<RGPetController>().Scout();
		GameObject.Find("/Canvas").GetComponent<Animator>().SetBool("show", true);
		GameObject.Find("/Canvas").GetComponent<UICanvas>().ShowControlUIEnd();
		for (int i = 0; i < 8; i++)
		{
			if (i != this_index)
			{
				hero_list[i].GetComponent<RGController>().NotChose();
				hero_list[i].GetComponent<RGCharGray>().UnLockChar();
			}
		}
		RGGameProcess.GetInstance().coin_value = PlayerPrefs.GetInt("furniture_safe_level", 0) * 2;
		RGGameManager.GetInstance().UpdateCoin();
		Object.Destroy(GameObject.Find("Canvas_world/hero_btn"));
	}

	private void UnLockRole5(bool value)
	{
		UnLockRole(value, 5);
	}

	private void UnLockRole6(bool value)
	{
		UnLockRole(value, 6);
	}

	private void UnLockRole7(bool value)
	{
		UnLockRole(value, 7);
	}

	private void UnLockRole(bool value, int index)
	{
		if (value && RGSaveManager.GetInstance().HeroUnLock(index))
		{
			UICanvas.GetInstance().UpdateGemText();
			text_levelup_1.text = ScriptLocalization.Get("UPGRADE");
			text_levelup_2.text = "g" + RGSaveManager.GetInstance().c_levelup_gems[0];
			btn_confirm.gameObject.SetActive(true);
			hero_list[temp_index].GetComponent<RGCharGray>().UnLockChar();
			GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect05);
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
			gameObject.transform.position = hero_list[temp_index].transform.position;
			RGGameManager.GetInstance().ShowUIWinowObject(hero_sprite[temp_index], ScriptLocalization.Get("Character" + (temp_index + 1) + "_name"));
			GoogleAnalyticsV4.instance.LogEvent("Game", "unlock_player", "player" + temp_index, 1L);
		}
	}
}
