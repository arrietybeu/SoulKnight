using UnityEngine;
using UnityEngine.UI;

public class UIMap : MonoBehaviour
{
	private Animator anim;

	private Transform map_manager;

	private int[,] room_relation;

	private int this_x;

	private int this_y;

	public Sprite boss_logo;

	public Color color_0;

	public Color color_1;

	public Color color_2;

	private Text text_level;

	private void Start()
	{
		anim = base.transform.GetComponent<Animator>();
		AddDelegate();
		map_manager = GameObject.Find("/map_manager").transform;
		text_level = base.transform.Find("Text").GetComponent<Text>();
		text_level.text = MapManager.GetInstance().level;
	}

	public void UpdateMap()
	{
		room_relation = MapManager.GetInstance().GetRelation();
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				if (room_relation[i, j] == 0 || map_manager.Find("room" + i + "_" + j).GetComponent<RGRoomX>().process <= 0)
				{
					continue;
				}
				base.transform.Find("room/room" + i + j).GetComponent<Image>().color = color_1;
				if (i > 0 && Mathf.Abs(room_relation[i, j] - room_relation[i - 1, j]) <= 1 && room_relation[i - 1, j] > 0)
				{
					if (map_manager.Find("room" + (i - 1) + "_" + j).GetComponent<RGRoomX>().process == 0)
					{
						base.transform.Find("room/room" + (i - 1) + j).GetComponent<Image>().color = color_2;
						base.transform.Find("room/room" + (i - 1) + j).gameObject.SetActive(true);
						if (map_manager.Find("room" + (i - 1) + "_" + j).GetComponent<RGRoomX>().room_type == 2)
						{
							if (RGGameProcess.GetInstance().this_index % 5 == 0)
							{
								base.transform.Find("target").GetComponent<Image>().sprite = boss_logo;
							}
							base.transform.Find("target").GetComponent<RectTransform>().localPosition = new Vector3(-170 + (i - 1) * 35, -70 + j * 35, 0f);
							base.transform.Find("target").GetComponent<Image>().color = color_0;
						}
					}
					int num = i - 1 + j * 5;
					int num2 = i + j * 5;
					base.transform.Find("a/a" + num + "_" + num2).GetComponent<Image>().color = color_1;
					base.transform.Find("a/a" + num + "_" + num2).gameObject.SetActive(true);
				}
				if (i < 4 && Mathf.Abs(room_relation[i, j] - room_relation[i + 1, j]) <= 1 && room_relation[i + 1, j] > 0)
				{
					if (map_manager.Find("room" + (i + 1) + "_" + j).GetComponent<RGRoomX>().process == 0)
					{
						base.transform.Find("room/room" + (i + 1) + j).GetComponent<Image>().color = color_2;
						base.transform.Find("room/room" + (i + 1) + j).gameObject.SetActive(true);
						if (map_manager.Find("room" + (i + 1) + "_" + j).GetComponent<RGRoomX>().room_type == 2)
						{
							if (RGGameProcess.GetInstance().this_index % 5 == 0)
							{
								base.transform.Find("target").GetComponent<Image>().sprite = boss_logo;
							}
							base.transform.Find("target").GetComponent<RectTransform>().localPosition = new Vector3(-170 + (i + 1) * 35, -70 + j * 35, 0f);
							base.transform.Find("target").GetComponent<Image>().color = color_0;
						}
					}
					int num3 = i + 1 + j * 5;
					int num4 = i + j * 5;
					base.transform.Find("a/a" + num4 + "_" + num3).GetComponent<Image>().color = color_1;
					base.transform.Find("a/a" + num4 + "_" + num3).gameObject.SetActive(true);
				}
				if (j > 0 && Mathf.Abs(room_relation[i, j] - room_relation[i, j - 1]) <= 1 && room_relation[i, j - 1] > 0)
				{
					if (map_manager.Find("room" + i + "_" + (j - 1)).GetComponent<RGRoomX>().process == 0)
					{
						base.transform.Find("room/room" + i + (j - 1)).GetComponent<Image>().color = color_2;
						base.transform.Find("room/room" + i + (j - 1)).gameObject.SetActive(true);
						if (map_manager.Find("room" + i + "_" + (j - 1)).GetComponent<RGRoomX>().room_type == 2)
						{
							if (RGGameProcess.GetInstance().this_index % 5 == 0)
							{
								base.transform.Find("target").GetComponent<Image>().sprite = boss_logo;
							}
							base.transform.Find("target").GetComponent<RectTransform>().localPosition = new Vector3(-170 + i * 35, -70 + (j - 1) * 35, 0f);
							base.transform.Find("target").GetComponent<Image>().color = color_0;
						}
					}
					int num5 = i + (j - 1) * 5;
					int num6 = i + j * 5;
					base.transform.Find("a/a" + num5 + "_" + num6).GetComponent<Image>().color = color_1;
					base.transform.Find("a/a" + num5 + "_" + num6).gameObject.SetActive(true);
				}
				if (j >= 4 || Mathf.Abs(room_relation[i, j] - room_relation[i, j + 1]) > 1 || room_relation[i, j + 1] <= 0)
				{
					continue;
				}
				if (map_manager.Find("room" + i + "_" + (j + 1)).GetComponent<RGRoomX>().process == 0)
				{
					base.transform.Find("room/room" + i + (j + 1)).GetComponent<Image>().color = color_2;
					base.transform.Find("room/room" + i + (j + 1)).gameObject.SetActive(true);
					if (map_manager.Find("room" + i + "_" + (j + 1)).GetComponent<RGRoomX>().room_type == 2)
					{
						if (RGGameProcess.GetInstance().this_index % 5 == 0)
						{
							base.transform.Find("target").GetComponent<Image>().sprite = boss_logo;
						}
						base.transform.Find("target").GetComponent<RectTransform>().localPosition = new Vector3(-170 + i * 35, -70 + (j + 1) * 35, 0f);
						base.transform.Find("target").GetComponent<Image>().color = color_0;
					}
				}
				int num7 = i + (j + 1) * 5;
				int num8 = i + j * 5;
				base.transform.Find("a/a" + num8 + "_" + num7).GetComponent<Image>().color = color_1;
				base.transform.Find("a/a" + num8 + "_" + num7).gameObject.SetActive(true);
			}
		}
		int num9 = (int)RGGameManager.GetInstance().player.position.x / 40;
		int num10 = (int)RGGameManager.GetInstance().player.position.y / 40;
		base.transform.Find("room/room" + num9 + num10).GetComponent<Image>().color = color_0;
	}

	private void HideMap()
	{
		anim.SetBool("show", false);
	}

	private void ShowMap()
	{
		anim.SetBool("show", true);
	}

	public void AddDelegate()
	{
		RGGameManager.GetInstance().GSDelegate += OnGameStateChange;
	}

	public void RemoveDelegate()
	{
		RGGameManager.GetInstance().GSDelegate -= OnGameStateChange;
	}

	public void OnGameStateChange(int value)
	{
		switch (value)
		{
		case 1:
			Invoke("HideMap", 2f);
			break;
		case 2:
			CancelInvoke("HideMap");
			ShowMap();
			break;
		}
	}
}
