using UnityEngine;
using UnityEngine.SceneManagement;

public class RGGameProcess : MonoBehaviour
{
	private static RGGameProcess instance;

	public string[] scene_list;

	public int this_index;

	public GoogleGameCenter google_play;

	[HideInInspector]
	public int player_index = 1;

	[HideInInspector]
	public int pet_index = 1;

	[HideInInspector]
	public int p_hp = -1;

	[HideInInspector]
	public int p_energy = -1;

	public string weapon1 = "weapon_00";

	public string weapon2 = "null";

	public int coin_value;

	[HideInInspector]
	public bool need_ad;

	[HideInInspector]
	public bool has_reborn;

	[HideInInspector]
	public string mercenary = "null";

	[HideInInspector]
	public int statue_index;

	[HideInInspector]
	public float start_time;

	[HideInInspector]
	public int kill_count;

	[HideInInspector]
	public int buff_count;

	[HideInInspector]
	public int[] buff_index_list = new int[5];

	public bool buff_master_gun;

	public bool buff_master_laser;

	public bool buff_master_shotgun;

	public bool buff_master_sword;

	public bool buff_absorbed;

	public bool buff_armor;

	public bool buff_immune_sting;

	public bool buff_immune_gas;

	public bool buff_immune_fire;

	public bool buff_bargain;

	public bool buff_vampire_hp;

	public bool buff_digestive;

	public bool buff_energy;

	public bool buff_pick_far;

	public bool buff_room_reward;

	public bool buff_hp_max;

	public bool buff_master_pet;

	public bool buff_blast;

	public bool buff_box_rate;

	public bool buff_accurate;

	public static RGGameProcess GetInstance()
	{
		if (instance == null)
		{
			instance = (RGGameProcess)Object.FindObjectOfType(typeof(RGGameProcess));
			Object.DontDestroyOnLoad(instance);
		}
		return instance;
	}

	private void Start()
	{
		google_play = base.transform.GetComponent<GoogleGameCenter>();
		google_play.Authenticate();
		GetInstance();
		pet_index = RGSaveManager.GetInstance().LoadLastPetIndex() + 1;
		Application.targetFrameRate = 60;
		Screen.sleepTimeout = -1;
	}

	public void SetUpPlayerInfo()
	{
		int hp = RGGameManager.GetInstance().controller.role_attribute.hp;
		int energy = RGGameManager.GetInstance().controller.role_attribute.energy;
		string text = RGGameManager.GetInstance().player.Find("img/h1").GetChild(0).name;
		string text2 = "null";
		if (RGGameManager.GetInstance().player.Find("img/back").childCount > 0)
		{
			text2 = RGGameManager.GetInstance().player.Find("img/back").GetChild(0).name;
		}
		p_hp = hp;
		p_energy = energy;
		weapon1 = text;
		weapon2 = text2;
		UpdateGameTime();
		SaveThisGame();
	}

	public void UpdateGameTime()
	{
		float num = PlayerPrefs.GetFloat("game_time", 0f);
		PlayerPrefs.SetFloat("game_time", num + Time.time - start_time);
		start_time = Time.time;
	}

	public int GetPlayerIndex()
	{
		return player_index;
	}

	public int GetPlayerHp()
	{
		return p_hp;
	}

	public int GetPlayerEnergy()
	{
		return p_energy;
	}

	public string GetWeapon1()
	{
		return weapon1;
	}

	public string GetWeapon2()
	{
		return weapon2;
	}

	public void NextScene()
	{
		this_index++;
		if (this_index >= scene_list.Length)
		{
			GetInstance().this_index--;
			SceneManager.LoadScene("Statements");
		}
		else
		{
			SceneManager.LoadScene("Loading");
		}
		if (this_index == 1)
		{
			kill_count = 0;
			start_time = Time.time;
			PlayerPrefs.SetFloat("game_time", 0f);
		}
	}

	public void StateMents()
	{
		UpdateGameTime();
		SceneManager.LoadScene("Statements");
	}

	public void GameFail()
	{
		if (this_index < 0)
		{
			PlayerPrefs.SetInt("first_game", 0);
			RGGameManager.GetInstance().BtnRetryClick();
		}
		else
		{
			StateMents();
			RGGameManager.GetInstance().HideTempUI();
		}
	}

	public string GetManagerName()
	{
		if (this_index == -1)
		{
			return "map_Scene_toturial";
		}
		if (this_index == -2)
		{
			return "map_Scene_test";
		}
		return scene_list[this_index];
	}

	public void ReSetInfo()
	{
		this_index = 0;
		p_hp = -1;
		p_energy = -1;
		weapon1 = "weapon_000";
		weapon2 = "null";
		mercenary = "null";
		statue_index = 0;
		coin_value = 0;
		need_ad = false;
		has_reborn = false;
		buff_count = 0;
		buff_index_list = new int[5];
		buff_master_gun = false;
		buff_master_laser = false;
		buff_master_shotgun = false;
		buff_master_sword = false;
		buff_absorbed = false;
		buff_armor = false;
		buff_immune_sting = false;
		buff_immune_gas = false;
		buff_immune_fire = false;
		buff_bargain = false;
		buff_vampire_hp = false;
		buff_digestive = false;
		buff_energy = false;
		buff_pick_far = false;
		buff_room_reward = false;
		buff_hp_max = false;
		buff_master_pet = false;
		buff_blast = false;
		buff_box_rate = false;
		buff_accurate = false;
	}

	public void SaveThisGame()
	{
		PlayerPrefs.SetString("has_save_date", "true");
		PlayerPrefs.SetInt("this_index", this_index);
		PlayerPrefs.SetInt("player_index", player_index);
		PlayerPrefs.SetInt("p_hp", p_hp);
		PlayerPrefs.SetInt("p_energy", p_energy);
		PlayerPrefs.SetString("weapon1", weapon1);
		PlayerPrefs.SetString("weapon2", weapon2);
		PlayerPrefs.SetString("need_ad", need_ad.ToString());
		PlayerPrefs.SetString("has_reborn", has_reborn.ToString());
		PlayerPrefs.SetString("mercenary", mercenary);
		PlayerPrefs.SetInt("statue_index", statue_index);
		PlayerPrefs.SetInt("coin_value", coin_value);
		PlayerPrefs.SetInt("pet_index", pet_index);
		PlayerPrefs.SetInt("buff_count", buff_count);
		PlayerPrefs.SetInt("kill_count", kill_count);
		string value = string.Empty + buff_index_list[0] + "," + buff_index_list[1] + "," + buff_index_list[2] + "," + buff_index_list[3] + "," + buff_index_list[4];
		PlayerPrefs.SetString("buff_index_list", value);
	}

	public void LoadSavedGame()
	{
		PlayerPrefs.SetString("has_save_date", "false");
		this_index = PlayerPrefs.GetInt("this_index", 0);
		player_index = PlayerPrefs.GetInt("player_index", 0);
		p_hp = PlayerPrefs.GetInt("p_hp", 1);
		p_energy = PlayerPrefs.GetInt("p_energy", 0);
		weapon1 = PlayerPrefs.GetString("weapon1", "weapon_00");
		weapon2 = PlayerPrefs.GetString("weapon2", "null");
		need_ad = bool.Parse(PlayerPrefs.GetString("need_ad", "false"));
		has_reborn = bool.Parse(PlayerPrefs.GetString("has_reborn", "false"));
		mercenary = PlayerPrefs.GetString("mercenary", "null");
		statue_index = PlayerPrefs.GetInt("statue_index", 0);
		coin_value = PlayerPrefs.GetInt("coin_value", 0);
		pet_index = PlayerPrefs.GetInt("pet_index", 0);
		buff_count = PlayerPrefs.GetInt("buff_count", 0);
		kill_count = PlayerPrefs.GetInt("kill_count", 0);
		start_time = Time.time;
		string[] array = PlayerPrefs.GetString("buff_index_list", "0,0,0,0,0").Split(',');
		for (int i = 0; i < 5; i++)
		{
			buff_index_list[i] = int.Parse(array[i]);
			GetBuff(buff_index_list[i]);
		}
		NextScene();
	}

	public void GetBuff(int index)
	{
		if (index - 1 == 0)
		{
			buff_master_gun = true;
		}
		if (index - 1 == 1)
		{
			buff_master_laser = true;
		}
		if (index - 1 == 2)
		{
			buff_master_shotgun = true;
		}
		if (index - 1 == 3)
		{
			buff_master_sword = true;
		}
		if (index - 1 == 4)
		{
			buff_absorbed = true;
		}
		if (index - 1 == 5)
		{
			buff_armor = true;
		}
		if (index - 1 == 6)
		{
			buff_immune_sting = true;
		}
		if (index - 1 == 7)
		{
			buff_immune_gas = true;
		}
		if (index - 1 == 8)
		{
			buff_immune_fire = true;
		}
		if (index - 1 == 9)
		{
			buff_bargain = true;
		}
		if (index - 1 == 10)
		{
			buff_vampire_hp = true;
		}
		if (index - 1 == 11)
		{
			buff_digestive = true;
		}
		if (index - 1 == 12)
		{
			buff_energy = true;
		}
		if (index - 1 == 13)
		{
			buff_pick_far = true;
		}
		if (index - 1 == 14)
		{
			buff_room_reward = true;
		}
		if (index - 1 == 15)
		{
			buff_hp_max = true;
		}
		if (index - 1 == 16)
		{
			buff_master_pet = true;
		}
		if (index - 1 == 17)
		{
			buff_blast = true;
		}
		if (index - 1 == 18)
		{
			buff_box_rate = true;
		}
		if (index - 1 == 19)
		{
			buff_accurate = true;
		}
	}

	public void LoginGooglePlay()
	{
		if (google_play.Authenticated)
		{
			google_play.SignOut();
		}
		else
		{
			google_play.Authenticate(DoOnSignIn);
		}
	}

	public void GetAchievement(string value)
	{
		google_play.UnlockAchievement(value);
	}

	public void ShowAchievement()
	{
		google_play.ShowAchievementsUI();
	}

	public void DoOnSignIn(bool value)
	{
		if (value)
		{
			if (PlayerPrefs.GetInt("achievement_lv1", 0) != 0)
			{
				GetAchievement(GoogleGameCenter.Achivements["achievement_lv1"]);
			}
			if (PlayerPrefs.GetInt("achievement_lv2", 0) != 0)
			{
				GetAchievement(GoogleGameCenter.Achivements["achievement_lv2"]);
			}
			if (PlayerPrefs.GetInt("achievement_lv3", 0) != 0)
			{
				GetAchievement(GoogleGameCenter.Achivements["achievement_lv3"]);
			}
			if (PlayerPrefs.GetInt("achievement_weapon", 0) == 120)
			{
				GetAchievement(GoogleGameCenter.Achivements["achievement_weapon"]);
			}
			if (PlayerPrefs.GetInt("achievement_character", 1) == 8)
			{
				GetAchievement(GoogleGameCenter.Achivements["achievement_character"]);
			}
		}
	}
}
