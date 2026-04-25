using UnityEngine;

public class RGSaveManager : MonoBehaviour
{
	public bool set_at_start;

	public int gems = 200;

	public RGCharacterInfo[] char_list;

	public bool[] pet_list;

	[HideInInspector]
	public int[] c_levelup_gems = new int[5] { 500, 1000, 1500, 2000, 2500 };

	[HideInInspector]
	public int[] c_gems = new int[8] { 2000, 2000, 3000, 4000, 5000, 0, 0, 0 };

	[HideInInspector]
	public int pet_gems = 1000;

	private static RGSaveManager instance;

	public static RGSaveManager GetInstance()
	{
		if (instance == null)
		{
			instance = (RGSaveManager)Object.FindObjectOfType(typeof(RGSaveManager));
		}
		return instance;
	}

	private void Awake()
	{
		if (PlayerPrefs.GetInt("first_play", 0) == 0)
		{
			Save();
			PlayerPrefs.SetInt("first_play", 1);
		}
		if (set_at_start)
		{
			PlayerPrefs.SetInt("achievement_lv1", 0);
			PlayerPrefs.SetInt("achievement_lv2", 0);
			PlayerPrefs.SetInt("achievement_lv3", 0);
			PlayerPrefs.SetInt("achievement_weapon", 0);
			PlayerPrefs.SetInt("achievement_character", 1);
			PlayerPrefs.SetInt("last_play_time", 0);
			PlayerPrefs.SetInt("room_level", 0);
			PlayerPrefs.SetInt("first_game", 0);
			PlayerPrefs.SetInt("first_in_room", 0);
			PlayerPrefs.SetInt("furniture_safe_level", 0);
			PlayerPrefs.SetInt("furniture_plant_level", 0);
			PlayerPrefs.SetInt("furniture_book_level", 0);
			PlayerPrefs.SetInt("furniture_pet_food_level", 0);
			PlayerPrefs.SetInt("furniture_chest", 0);
			Save();
			SaveLastPetIndex(0);
		}
		Load();
	}

	public void Save()
	{
		PlayerPrefs.SetInt("gems", gems);
		for (int i = 0; i < char_list.Length; i++)
		{
			PlayerPrefs.SetString("c" + i + "_unlock", char_list[i].unlock.ToString());
			PlayerPrefs.SetInt("c" + i + "_level", char_list[i].level);
		}
		for (int j = 0; j < pet_list.Length; j++)
		{
			PlayerPrefs.SetString("p" + j + "_unlock", pet_list[j].ToString());
		}
	}

	public void Load()
	{
		gems = PlayerPrefs.GetInt("gems", 0);
		for (int i = 0; i < char_list.Length; i++)
		{
			char_list[i].unlock = bool.Parse(PlayerPrefs.GetString("c" + i + "_unlock"));
			char_list[i].level = PlayerPrefs.GetInt("c" + i + "_level", 0);
		}
		for (int j = 0; j < pet_list.Length; j++)
		{
			pet_list[j] = bool.Parse(PlayerPrefs.GetString("p" + j + "_unlock", "false"));
		}
	}

	public int LoadLastPetIndex()
	{
		return PlayerPrefs.GetInt("last_pet_index", 0);
	}

	public void SaveLastPetIndex(int value)
	{
		PlayerPrefs.SetInt("last_pet_index", value);
	}

	public bool HeroUnLock(int id)
	{
		if (gems >= c_gems[id])
		{
			gems -= c_gems[id];
			char_list[id].unlock = true;
			PlayerPrefs.SetInt("achievement_character", PlayerPrefs.GetInt("achievement_character", 1) + 1);
			if (PlayerPrefs.GetInt("achievement_character", 1) == 8)
			{
				RGGameProcess.GetInstance().GetAchievement("CgkIkLDp6O4CEAIQAQ");
			}
			Save();
			return true;
		}
		return false;
	}

	public bool PetUnLock(int id)
	{
		if (gems >= pet_gems)
		{
			gems -= pet_gems;
			pet_list[id] = true;
			Save();
			return true;
		}
		return false;
	}

	public bool HeroLevelUp(int id)
	{
		if (gems >= c_levelup_gems[char_list[id].level])
		{
			gems -= c_levelup_gems[char_list[id].level];
			char_list[id].level++;
			Save();
			return true;
		}
		return false;
	}

	public bool ConsumeGem(int value)
	{
		if (gems >= value)
		{
			gems -= value;
			PlayerPrefs.SetInt("gems", gems);
			return true;
		}
		return false;
	}

	public void AddGem(int value)
	{
		gems += value;
		PlayerPrefs.SetInt("gems", gems);
	}
}
