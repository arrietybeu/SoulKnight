using System;
using UnityEngine;

public class RoomObjectManager : MonoBehaviour
{
	private void Start()
	{
		int num = (DateTime.Now.Year - 2000) * 365 + DateTime.Now.DayOfYear;
		int num2 = PlayerPrefs.GetInt("last_play_time", 0);
		if (num2 != 0)
		{
			if (num > num2)
			{
				PlayerPrefs.SetInt("show_post_man", 1);
			}
		}
		else
		{
			PlayerPrefs.SetInt("show_post_man", 1);
		}
		if (PlayerPrefs.GetInt("show_post_man", 0) == 1)
		{
			base.transform.Find("objects/postman").gameObject.SetActive(true);
		}
		PlayerPrefs.SetInt("last_play_time", num);
		int num3 = PlayerPrefs.GetInt("room_level", 0);
		if (num3 <= 0)
		{
			return;
		}
		base.transform.Find("objects/safe").gameObject.SetActive(true);
		if (num3 <= 1)
		{
			return;
		}
		base.transform.Find("objects/cellar").gameObject.SetActive(true);
		if (num3 <= 2)
		{
			return;
		}
		base.transform.Find("objects/books").gameObject.SetActive(true);
		if (num3 > 3)
		{
			base.transform.Find("objects/pet_food").gameObject.SetActive(true);
			if (num3 > 4)
			{
				base.transform.Find("objects/plant").gameObject.SetActive(true);
			}
		}
	}
}
