using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
	private int room_count = 105;

	public string level = "1-1";

	public int chest_level;

	[HideInInspector]
	public int this_room_x = 2;

	[HideInInspector]
	public int this_room_y = 2;

	public static MapManager instance;

	[HideInInspector]
	public RGRoomX the_room;

	[HideInInspector]
	public Transform room_tf;

	public AudioClip bgm_clip;

	private int[,] room_relation = new int[5, 5];

	private List<Vector2> map_list = new List<Vector2>();

	public int map_long;

	private bool has_special;

	public GameObject[] type0_list;

	public GameObject[] type1_list;

	public GameObject[] type2_list;

	public GameObject[] type3_list;

	public GameObject[] floor_list;

	public GameObject[] wall_list;

	public GameObject[] obstacle_list;

	public GameObject[] enemy_list;

	public GameObject[] ex_enemy_list;

	public static MapManager GetInstance()
	{
		if (instance == null)
		{
			instance = (MapManager)Object.FindObjectOfType(typeof(MapManager));
		}
		return instance;
	}

	private void Start()
	{
		if (RGGameProcess.GetInstance().this_index > 0)
		{
			CreateMap();
			RGGameManager.GetInstance().ShowMessage(level, 1.5f);
			AddDelegate();
			for (int i = 0; i < 5; i++)
			{
				string text = string.Empty;
				for (int j = 0; j < 5; j++)
				{
					text += room_relation[i, j];
				}
			}
		}
		else if (RGGameProcess.GetInstance().this_index == -1)
		{
			room_relation = new int[5, 5]
			{
				{ 0, 0, 0, 0, 0 },
				{ 0, 0, 0, 0, 0 },
				{ 0, 0, 1, 2, 3 },
				{ 0, 0, 0, 0, 0 },
				{ 0, 0, 0, 0, 0 }
			};
		}
		RGMusicManager.GetInstance().PlayBGM(bgm_clip);
	}

	private void CreateMap()
	{
		int num = 2;
		int num2 = 2;
		this_room_x = num;
		this_room_y = num2;
		Camera.main.transform.position = new Vector3(41 * this_room_x + 30, 41 * this_room_y + 25, -20f);
		room_relation[num, num2] = 1;
		map_list.Add(new Vector2(num, num2));
		for (int i = 0; i < map_long; i++)
		{
			List<Vector2> list = new List<Vector2>();
			if (num - 1 >= 0 && IsInMapList(num - 1, num2))
			{
				list.Add(new Vector2(num - 1, num2));
			}
			if (num + 1 < 5 && IsInMapList(num + 1, num2))
			{
				list.Add(new Vector2(num + 1, num2));
			}
			if (num2 - 1 >= 0 && IsInMapList(num, num2 - 1))
			{
				list.Add(new Vector2(num, num2 - 1));
			}
			if (num2 + 1 < 5 && IsInMapList(num, num2 + 1))
			{
				list.Add(new Vector2(num, num2 + 1));
			}
			if (list.Count != 0)
			{
				int index = Random.Range(0, list.Count);
				room_relation[(int)list[index].x, (int)list[index].y] = i + 2;
				num = (int)list[index].x;
				num2 = (int)list[index].y;
				map_list.Add(new Vector2(num, num2));
			}
			else
			{
				Vector2 vector = map_list[map_list.Count - 1];
				Vector2 vector2 = map_list[map_list.Count - 2];
				room_relation[(int)vector.x, (int)vector.y] = 0;
				map_list.RemoveAt(map_list.Count - 1);
				num = (int)vector2.x;
				num2 = (int)vector2.y;
				i -= 2;
			}
		}
		List<Vector2> list2 = new List<Vector2>();
		int[,] array = new int[5, 5];
		for (int j = 1; j < map_list.Count - 1; j++)
		{
			int num3 = (int)map_list[j].x;
			int num4 = (int)map_list[j].y;
			if (num3 > 0 && room_relation[num3 - 1, num4] == 0)
			{
				list2.Add(new Vector2(num3 - 1, num4));
				array[num3 - 1, num4] = room_relation[num3, num4];
			}
			if (num4 > 0 && room_relation[num3, num4 - 1] == 0)
			{
				list2.Add(new Vector2(num3, num4 - 1));
				array[num3, num4 - 1] = room_relation[num3, num4];
			}
			if (num3 < 4 && room_relation[num3 + 1, num4] == 0)
			{
				list2.Add(new Vector2(num3 + 1, num4));
				array[num3 + 1, num4] = room_relation[num3, num4];
			}
			if (num4 < 4 && room_relation[num3, num4 + 1] == 0)
			{
				list2.Add(new Vector2(num3, num4 + 1));
				array[num3, num4 + 1] = room_relation[num3, num4];
			}
		}
		if (list2.Count > 0)
		{
			int index2 = Random.Range(0, list2.Count);
			room_relation[(int)list2[index2].x, (int)list2[index2].y] = array[(int)list2[index2].x, (int)list2[index2].y];
			map_list.Add(list2[index2]);
			list2.RemoveAt(index2);
		}
		int num5 = 0;
		for (int k = 0; k < list2.Count; k++)
		{
			int num6 = Random.Range(0, 100);
			if (num6 < 70 - 30 * num5 && room_relation[(int)list2[k].x, (int)list2[k].y] == 0)
			{
				room_relation[(int)list2[k].x, (int)list2[k].y] = array[(int)list2[k].x, (int)list2[k].y];
				map_list.Add(list2[k]);
				num5++;
			}
		}
		for (int l = 0; l < map_list.Count; l++)
		{
			int room_type = 0;
			if (l > 0 && l < map_long)
			{
				room_type = 1;
			}
			if (l == map_long)
			{
				room_type = 2;
			}
			if (l == map_long + 1)
			{
				room_type = 3;
			}
			if (l > map_long + 1)
			{
				room_type = 4;
			}
			CreateRoom((int)map_list[l].x, (int)map_list[l].y, room_type);
		}
	}

	private bool IsInMapList(int tx, int ty)
	{
		bool result = true;
		for (int i = 0; i < map_list.Count; i++)
		{
			if ((int)map_list[i].x == tx && (int)map_list[i].y == ty)
			{
				result = false;
			}
		}
		return result;
	}

	private void CreateRoom(int vx, int vy, int room_type)
	{
		GameObject gameObject = base.gameObject;
		switch (room_type)
		{
		case 0:
		{
			int num12 = Random.Range(0, type0_list.Length);
			gameObject = Object.Instantiate(type0_list[num12]);
			break;
		}
		case 1:
		{
			int num7 = Random.Range(0, 100);
			if (num7 < 50)
			{
				gameObject = Object.Instantiate(Resources.Load("Room/r1_random")) as GameObject;
				break;
			}
			int num8 = Random.Range(1, room_count);
			gameObject = Object.Instantiate(Resources.Load("Room/r1_" + num8)) as GameObject;
			break;
		}
		case 2:
		{
			int num11 = Random.Range(0, type2_list.Length);
			gameObject = Object.Instantiate(type2_list[num11]);
			break;
		}
		case 3:
		{
			int num9 = Random.Range(0, 100);
			int num10 = 0;
			if (num9 < 50 || RGGameProcess.GetInstance().coin_value <= 10)
			{
				num10 = Random.Range(1, type1_list.Length);
			}
			gameObject = Object.Instantiate(type1_list[num10]);
			break;
		}
		case 4:
		{
			if (has_special)
			{
				int num = Random.Range(0, 100);
				if (num < 50)
				{
					gameObject = Object.Instantiate(Resources.Load("Room/r1_random")) as GameObject;
					break;
				}
				int num2 = Random.Range(1, room_count);
				gameObject = Object.Instantiate(Resources.Load("Room/r1_" + num2)) as GameObject;
				break;
			}
			int num3 = Random.Range(0, 100);
			if (num3 > 50)
			{
				int min = 0;
				if (RGGameProcess.GetInstance().mercenary != "null")
				{
					min = 1;
				}
				int num4 = Random.Range(min, type3_list.Length);
				gameObject = Object.Instantiate(type3_list[num4]);
				has_special = true;
			}
			else
			{
				int num5 = Random.Range(0, 100);
				if (num5 < 50)
				{
					gameObject = Object.Instantiate(Resources.Load("Room/r1_random")) as GameObject;
					break;
				}
				int num6 = Random.Range(1, room_count);
				gameObject = Object.Instantiate(Resources.Load("Room/r1_" + num6)) as GameObject;
			}
			break;
		}
		}
		gameObject.name = "room" + vx + "_" + vy;
		gameObject.transform.position = new Vector3(41 * vx, 41 * vy);
		gameObject.transform.parent = base.transform;
		room_tf = gameObject.transform;
		the_room = gameObject.GetComponent<RGRoomX>();
		the_room.room_x = vx;
		the_room.room_y = vy;
		if (vx > 0 && Mathf.Abs(room_relation[vx, vy] - room_relation[vx - 1, vy]) <= 1 && room_relation[vx - 1, vy] > 0)
		{
			the_room.entrance[2] = 1;
		}
		if (vy > 0 && Mathf.Abs(room_relation[vx, vy] - room_relation[vx, vy - 1]) <= 1 && room_relation[vx, vy - 1] > 0)
		{
			the_room.entrance[1] = 1;
		}
		if (vx < 4 && Mathf.Abs(room_relation[vx, vy] - room_relation[vx + 1, vy]) <= 1 && room_relation[vx + 1, vy] > 0)
		{
			the_room.entrance[0] = 1;
		}
		if (vy < 4 && Mathf.Abs(room_relation[vx, vy] - room_relation[vx, vy + 1]) <= 1 && room_relation[vx, vy + 1] > 0)
		{
			the_room.entrance[3] = 1;
		}
	}

	public void IntoAisle(int value)
	{
		switch (value)
		{
		case 0:
			this_room_x++;
			break;
		case 1:
			this_room_y--;
			break;
		case 2:
			this_room_x--;
			break;
		case 3:
			this_room_y++;
			break;
		}
	}

	public void AddDelegate()
	{
		RGGameManager.GetInstance().GSDelegate += OnGameStateChange;
	}

	public void RemoveDelegate()
	{
		RGGameManager.GetInstance().GSDelegate -= OnGameStateChange;
	}

	public void OnGameStateChange(int game_state)
	{
		switch (game_state)
		{
		}
	}

	public int[,] GetRelation()
	{
		return room_relation;
	}

	public void CreateWeapon(Vector3 point, int add_level)
	{
		int num = ((chest_level + add_level <= 5) ? (chest_level + add_level) : 5);
		ChestInfo chestInfo = ChestXmlReader.GetInstance().GetChestInfo(num);
		int num2 = 0;
		for (int i = 0; i < chestInfo.rates.Length; i++)
		{
			num2 += chestInfo.rates[i];
		}
		int num3 = Random.Range(0, num2);
		int num4 = 0;
		int num5 = 0;
		for (int j = 0; j < chestInfo.rates.Length; j++)
		{
			num4 += chestInfo.rates[j];
			if (num3 < num4)
			{
				num5 = j;
				break;
			}
		}
		GameObject gameObject = Object.Instantiate(Resources.Load(chestInfo.items[num5]), point, Quaternion.identity) as GameObject;
		gameObject.name = chestInfo.items[num5].Substring(chestInfo.items[num5].LastIndexOf("/") + 1);
		gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
	}
}
