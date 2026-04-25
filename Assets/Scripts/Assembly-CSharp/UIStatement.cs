using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIStatement : MonoBehaviour
{
	private bool awake = true;

	private Text title_text;

	private Text level_text;

	private Text text_this_gems;

	private Text text_gems;

	private Text text_coin;

	private Text text_time;

	private Text text_kill;

	public Sprite[] player_imgs;

	private RectTransform player;

	private RectTransform cartons;

	private Image player_img;

	public string[] level_list;

	private Animator anim_gem;

	private Animator anim_switch;

	private int tap_count;

	private int gem_this_value;

	private int gem_total;

	public Sprite cartons_open;

	public Sprite[] object_img;

	public string[] object_name;

	private float game_time;

	private int keyframe_index;

	private int level_index;

	private int room_level;

	private float max_time;

	private float this_time;

	private void Awake()
	{
		title_text = base.transform.Find("mask_up/text_name").GetComponent<Text>();
		level_text = base.transform.Find("info/map/player/Text").GetComponent<Text>();
		text_this_gems = base.transform.Find("gem/Text").GetComponent<Text>();
		text_gems = base.transform.Find("text_gems/Text").GetComponent<Text>();
		text_coin = base.transform.Find("info/detial/coin/Text").GetComponent<Text>();
		text_time = base.transform.Find("info/detial/time/Text").GetComponent<Text>();
		text_kill = base.transform.Find("info/detial/kill/Text").GetComponent<Text>();
		player_img = base.transform.Find("info/map/player").GetComponent<Image>();
		player = base.transform.Find("info/map/player").GetComponent<RectTransform>();
		cartons = base.transform.Find("info/map/cartons").GetComponent<RectTransform>();
		anim_gem = base.transform.Find("text_gems").GetComponent<Animator>();
		anim_switch = base.transform.Find("info").GetComponent<Animator>();
	}

	private void Update()
	{
		if (Input.GetButtonDown("BtnR"))
		{
			OnBtnClick();
		}
		if (Input.GetButtonDown("BtnL"))
		{
			OnBtnClick();
		}
		if (keyframe_index < level_index)
		{
			this_time += Time.deltaTime;
			float num = ((!(1f - this_time / max_time < 1f)) ? 1f : (this_time / max_time));
			player.localPosition = new Vector3((float)(50 * level_index) * num - 375f, 0f, 0f);
			int num2 = (int)(player.localPosition.x + 375f) / 50;
			if (num2 > keyframe_index)
			{
				Keyframe();
			}
		}
	}

	private void Start()
	{
		anim_gem.SetBool("show", true);
		level_index = RGGameProcess.GetInstance().this_index;
		gem_total = RGSaveManager.GetInstance().gems;
		text_gems.text = string.Empty + gem_total;
		max_time = level_index / 5 + 1;
		if (level_index > 15)
		{
			title_text.text = "Victory";
		}
		player_img.sprite = player_imgs[RGGameProcess.GetInstance().player_index - 1];
		SetUpDetialInfo();
		room_level = PlayerPrefs.GetInt("room_level", 0);
		if (room_level < 5)
		{
			if (room_level == 4)
			{
				cartons.localPosition = new Vector3(175f, -62f, 0f);
			}
			else if (room_level == 3)
			{
				cartons.localPosition = new Vector3(125f, -62f, 0f);
			}
			else if (room_level == 2)
			{
				cartons.localPosition = new Vector3(25f, -62f, 0f);
			}
			else if (room_level == 1)
			{
				cartons.localPosition = new Vector3(-75f, -62f, 0f);
			}
			else
			{
				cartons.localPosition = new Vector3(-175f, -62f, 0f);
			}
		}
		else
		{
			cartons.gameObject.SetActive(false);
		}
		if (level_index > 5 && PlayerPrefs.GetInt("achievement_lv1", 0) == 0)
		{
			PlayerPrefs.SetInt("achievement_lv1", 1);
			RGGameProcess.GetInstance().GetAchievement("CgkIkLDp6O4CEAIQBQ");
		}
		if (level_index > 10 && PlayerPrefs.GetInt("achievement_lv2", 0) == 0)
		{
			PlayerPrefs.SetInt("achievement_lv2", 1);
			RGGameProcess.GetInstance().GetAchievement("CgkIkLDp6O4CEAIQBA");
		}
		if (level_index > 15 && PlayerPrefs.GetInt("achievement_lv3", 0) == 0)
		{
			PlayerPrefs.SetInt("achievement_lv3", 1);
			RGGameProcess.GetInstance().GetAchievement("CgkIkLDp6O4CEAIQAw");
		}
		GoogleAnalyticsV4.instance.LogEvent("Game", "use_player", "player" + RGGameProcess.GetInstance().player_index, 1L);
		GoogleAnalyticsV4.instance.LogEvent("Game", "game_over_level", level_list[level_index - 1], 1L);
	}

	public void OnBtnClick()
	{
		if (!awake || keyframe_index < level_index)
		{
			return;
		}
		if (tap_count == 0)
		{
			SwitchDetialView();
		}
		else
		{
			if (Singleton<RecordingManager>.Inst.status == RecordingManager.Status.Recording)
			{
				Singleton<RecordingManager>.Inst.StopRecording();
			}
			RGGameProcess.GetInstance().ReSetInfo();
			SceneManager.LoadScene("HeroRoom");
			awake = false;
		}
		RGMusicManager.GetInstance().PlayEffect(8);
	}

	private void SwitchDetialView()
	{
		AddGem();
		text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
		text_this_gems.text = "+" + gem_this_value;
		tap_count = 1;
		anim_switch.SetInteger("switch", 1);
	}

	private void SetUpDetialInfo()
	{
		text_coin.text = string.Empty + RGGameProcess.GetInstance().coin_value;
		text_kill.text = string.Empty + RGGameProcess.GetInstance().kill_count;
		game_time = PlayerPrefs.GetFloat("game_time", 0f);
		int num = (int)game_time / 3600;
		int num2 = ((int)game_time - num * 3600) / 60;
		int num3 = (int)game_time - num * 3600 - num2 * 60;
		text_time.text = string.Empty + num + ":" + num2 + ":" + num3;
	}

	private void AddGem()
	{
		gem_this_value = (level_index - 1) * 50;
		gem_this_value += 100 * ((level_index - 1) / 5);
		gem_this_value += RGGameProcess.GetInstance().coin_value;
		gem_this_value += RGGameProcess.GetInstance().kill_count / 2;
		if (RGGameProcess.GetInstance().buff_room_reward)
		{
			gem_this_value = (int)((float)gem_this_value * 1.2f);
		}
		RGSaveManager.GetInstance().AddGem(gem_this_value);
	}

	private void Keyframe()
	{
		level_text.text = level_list[keyframe_index];
		text_this_gems.text = "+" + (keyframe_index * 50 + 100 * (keyframe_index / 5));
		text_gems.text = string.Empty + (gem_total + keyframe_index * 50 + 100 * (keyframe_index / 5));
		if ((room_level == 0 && keyframe_index == 3) || (room_level == 1 && keyframe_index == 5) || (room_level == 2 && keyframe_index == 7) || (room_level == 3 && keyframe_index == 9) || (room_level == 4 && keyframe_index == 10))
		{
			UnLockObject();
		}
		keyframe_index++;
		if (keyframe_index >= level_index && RGGameProcess.GetInstance().need_ad && Singleton<SDKManager>.Inst.isRewardVideoReady)
		{
			RGMusicManager.GetInstance().StopBgm();
			Singleton<SDKManager>.Inst.ShowRewardVideo();
		}
	}

	private void UnLockObject()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("UI/window_show_object")) as GameObject;
		gameObject.transform.SetParent(base.transform, false);
		gameObject.GetComponent<UIWinodwShowObject>().SetUpWindow(object_img[room_level], object_name[room_level]);
		PlayerPrefs.SetInt("room_level", room_level + 1);
		cartons.GetComponent<Image>().sprite = cartons_open;
		GoogleAnalyticsV4.instance.LogEvent("Game", "game_process", "unlock_room_object" + (room_level + 1), 1L);
	}
}
