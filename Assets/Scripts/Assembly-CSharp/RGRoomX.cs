using System.Collections.Generic;
using UnityEngine;

public class RGRoomX : MonoBehaviour
{
	public int process;

	public int room_width = 15;

	public int room_height = 15;

	public int room_type;

	private int wall_level;

	private int obstacle_level;

	public bool random_room = true;

	private EnemyMaker e_maker;

	public int room_y;

	public int room_x = 1;

	public int[] entrance = new int[4];

	[HideInInspector]
	public int[,] map;

	[HideInInspector]
	public List<Vector2> floor_list;

	private Transform wall_group;

	[HideInInspector]
	public Transform floor_group;

	private RGAisle aisle_n;

	private RGAisle aisle_e;

	private RGAisle aisle_w;

	private RGAisle aisle_s;

	[HideInInspector]
	public int room_x_offset;

	[HideInInspector]
	public int room_y_offset;

	private void Awake()
	{
		wall_group = base.transform.Find("wall_group");
		floor_group = base.transform.Find("floor_group");
		aisle_n = base.transform.Find("aisle_n").GetComponent<RGAisle>();
		aisle_e = base.transform.Find("aisle_e").GetComponent<RGAisle>();
		aisle_w = base.transform.Find("aisle_w").GetComponent<RGAisle>();
		aisle_s = base.transform.Find("aisle_s").GetComponent<RGAisle>();
		e_maker = base.transform.GetComponent<EnemyMaker>();
		if (random_room)
		{
			if (room_width < 15)
			{
				int[] array = new int[3] { 15, 21, 25 };
				if (RGGameProcess.GetInstance().this_index % 5 == 1)
				{
					room_width = array[Random.Range(0, 2)];
					room_height = array[Random.Range(0, 2)];
				}
				else
				{
					room_width = array[Random.Range(0, 3)];
					room_height = array[Random.Range(0, 3)];
				}
			}
			wall_level = Random.Range(0, 4);
			obstacle_level = Random.Range(0, 4);
		}
		room_x_offset = (41 - room_width) / 2;
		room_y_offset = (41 - room_height) / 2;
		map = new int[room_width, room_height];
		floor_list = new List<Vector2>();
	}

	private void Start()
	{
		aisle_e.SetDirection(0, this);
		aisle_s.SetDirection(1, this);
		aisle_w.SetDirection(2, this);
		aisle_n.SetDirection(3, this);
		if (random_room)
		{
			SetUpRoom();
		}
		else
		{
			LoadRoom();
		}
		if (room_type == 0)
		{
			process = 2;
			RGGameManager.GetInstance().OnGameStateChange(2);
		}
	}

	public void StartRoom()
	{
		if (e_maker.level != 0 || e_maker.this_count != 0)
		{
			if (room_type == 2)
			{
				GameObject.Find("/Canvas/boss_info").GetComponent<BossInfo>().ShowBossInfo();
			}
			else
			{
				RGGameManager.GetInstance().OnGameStateChange(1);
			}
			RGMusicManager.GetInstance().PlayEffect(4);
		}
		else
		{
			process = 2;
		}
	}

	public void ClearRoom()
	{
		process = 2;
		RGMusicManager.GetInstance().PlayEffect(4);
		if (room_type == 1)
		{
			GetRoomReward();
		}
	}

	public void LoadRoom()
	{
		CreateAisle();
		CreateFloor();
		CreateWall();
		for (int i = 0; i < base.transform.Find("b_point").childCount; i++)
		{
			Vector2 item = (Vector2)base.transform.Find("b_point").GetChild(i).localPosition - new Vector2(room_x_offset, room_y_offset);
			floor_list.Add(item);
		}
	}

	public void SetUpRoom()
	{
		for (int i = 0; i < room_width; i++)
		{
			map[i, 0] = -1;
			map[i, room_height - 1] = -1;
		}
		for (int j = 0; j < room_height; j++)
		{
			map[0, j] = -1;
			map[room_width - 1, j] = -1;
		}
		CreateAisle();
		CreateFloor();
		CreateWall();
		CreateObstacle();
	}

	private void CreateFloor()
	{
		int[,] array = new int[room_width, room_height];
		int[,] array2 = new int[room_width, room_height];
		for (int i = 0; i < room_width; i++)
		{
			for (int j = 0; j < room_height; j++)
			{
				int num = Random.Range(0, 2);
				array[i, j] = num;
			}
		}
		for (int k = 0; k < room_width; k++)
		{
			for (int l = 0; l < room_height; l++)
			{
				int num2 = 0;
				if (array[k, l] == 0)
				{
					num2++;
				}
				if (k > 0 && array[k - 1, l] == 0)
				{
					num2++;
				}
				if (k < room_width - 1 && array[k + 1, l] == 0)
				{
					num2++;
				}
				if (l > 0 && array[k, l - 1] == 0)
				{
					num2++;
				}
				if (l < room_height - 1 && array[k, l + 1] == 0)
				{
					num2++;
				}
				array2[k, l] = num2;
			}
		}
		for (int m = 0; m < room_width; m++)
		{
			for (int n = 0; n < room_height; n++)
			{
				int num3 = 0;
				if (array2[m, n] > 0 && array2[m, n] < 3)
				{
					int num4 = Random.Range(0, 4);
					if (num4 > 2)
					{
						num3 = 1;
					}
				}
				else if (array2[m, n] < 4)
				{
					num3 = Random.Range(2, 4);
				}
				else
				{
					int num5 = Random.Range(0, 4);
					num3 = ((num5 <= 2) ? 5 : 4);
				}
				GameObject gameObject = Object.Instantiate(MapManager.GetInstance().floor_list[num3]);
				gameObject.transform.parent = floor_group;
				gameObject.transform.localPosition = new Vector3(room_x_offset + m, room_y_offset + n, 0f);
			}
		}
	}

	private void CreateAisle()
	{
		if (entrance[0] == 1)
		{
			aisle_e.CreateAisle();
			for (int i = 0; i < 5; i++)
			{
				map[room_width - 1, (room_height - 5) / 2 + i] = -2;
				map[room_width - 2, (room_height - 5) / 2 + i] = -2;
			}
			map[room_width - 1, (room_height - 5) / 2 - 1] = 7;
			map[room_width - 1, (room_height - 5) / 2 + 5] = 7;
		}
		else
		{
			aisle_e.CreateWall();
		}
		if (entrance[1] == 1)
		{
			aisle_s.CreateAisle();
			for (int j = 0; j < 5; j++)
			{
				map[(room_width - 5) / 2 + j, 0] = -2;
				map[(room_width - 5) / 2 + j, 1] = -2;
			}
			map[(room_width - 5) / 2 - 1, 0] = 7;
			map[(room_width - 5) / 2 + 5, 0] = 7;
		}
		else
		{
			aisle_s.CreateWall();
		}
		if (entrance[2] == 1)
		{
			aisle_w.CreateAisle();
			for (int k = 0; k < 5; k++)
			{
				map[0, (room_height - 5) / 2 + k] = -2;
				map[1, (room_height - 5) / 2 + k] = -2;
			}
			map[0, (room_height - 5) / 2 - 1] = 7;
			map[0, (room_height - 5) / 2 + 5] = 7;
		}
		else
		{
			aisle_w.CreateWall();
		}
		if (entrance[3] == 1)
		{
			aisle_n.CreateAisle();
			for (int l = 0; l < 5; l++)
			{
				map[(room_width - 5) / 2 + l, room_height - 1] = -2;
				map[(room_width - 5) / 2 + l, room_height - 2] = -2;
			}
			map[(room_width - 5) / 2 - 1, room_height - 1] = 7;
			map[(room_width - 5) / 2 + 5, room_height - 1] = 7;
		}
		else
		{
			aisle_n.CreateWall();
		}
	}

	private void CreateWall()
	{
		for (int i = room_x_offset - 1; i < room_x_offset + room_width + 1; i++)
		{
			if (i <= 17 || i >= 23)
			{
				int num = Random.Range(0, 100);
				int num2 = 0;
				if (num < 6)
				{
					num2 = 1;
				}
				int num3 = Random.Range(0, 100);
				int num4 = 0;
				if (num3 < 6)
				{
					num4 = 1;
				}
				GameObject gameObject = Object.Instantiate(MapManager.GetInstance().wall_list[num2]);
				gameObject.transform.parent = wall_group;
				GameObject gameObject2 = Object.Instantiate(MapManager.GetInstance().wall_list[num4]);
				gameObject2.transform.parent = wall_group;
				gameObject.transform.localPosition = new Vector3(i, room_y_offset - 1, 0f);
				gameObject2.transform.localPosition = new Vector3(i, room_y_offset + room_height, 0f);
			}
		}
		for (int j = room_y_offset; j < room_y_offset + room_height; j++)
		{
			if (j <= 17 || j >= 23)
			{
				int num5 = Random.Range(0, 100);
				int num6 = 0;
				if (num5 < 6)
				{
					num6 = 1;
				}
				int num7 = Random.Range(0, 100);
				int num8 = 0;
				if (num7 < 6)
				{
					num8 = 1;
				}
				GameObject gameObject3 = Object.Instantiate(MapManager.GetInstance().wall_list[num6]);
				gameObject3.transform.parent = wall_group;
				GameObject gameObject4 = Object.Instantiate(MapManager.GetInstance().wall_list[num8]);
				gameObject4.transform.parent = wall_group;
				gameObject3.transform.localPosition = new Vector3(room_x_offset - 1, j, 0f);
				gameObject4.transform.localPosition = new Vector3(room_x_offset + room_width, j, 0f);
			}
		}
	}

	private void CreateObstacle()
	{
		if (wall_level != 0)
		{
			int num = 0;
			if (wall_level == 1)
			{
				num = Random.Range(2, 5);
			}
			else if (wall_level == 2)
			{
				num = Random.Range(5, 8);
			}
			else if (wall_level == 3)
			{
				num = Random.Range(8, 12);
			}
			for (int i = 0; i < num; i++)
			{
				int num2 = Random.Range(0, 2);
				int num3 = Random.Range(2, 5);
				int num4 = 0;
				int num5 = 0;
				if (num2 == 0)
				{
					num4 = 2;
					num5 = num3;
				}
				else
				{
					num4 = num3;
					num5 = 2;
				}
				int num6 = Random.Range(0, room_width - num4);
				int num7 = Random.Range(0, room_height - num5);
				if (!IsWallIntersect(num6, num7, num4, num5))
				{
					continue;
				}
				for (int j = num6 - 1; j < num6 + num4 + 2; j++)
				{
					for (int k = num7 - 1; k < num7 + num5 + 2; k++)
					{
						if (j >= 0 && k >= 0 && j < room_width && k < room_height)
						{
							if (j < num6 || j > num6 + num4 - 1)
							{
								map[j, k] = -1;
							}
							else if (k < num7 || k > num7 + num5 - 1)
							{
								map[j, k] = -1;
							}
							else if (num4 == num5 && num5 == 2)
							{
								map[num6 + 1, num7] = 6;
							}
							else
							{
								map[j, k] = 1;
							}
						}
					}
				}
			}
		}
		if (obstacle_level != 0)
		{
			int num8 = 0;
			if (obstacle_level == 1)
			{
				num8 = Random.Range(1, 4);
			}
			else if (obstacle_level == 2)
			{
				num8 = Random.Range(4, 7);
			}
			else if (obstacle_level == 3)
			{
				num8 = Random.Range(7, 10);
			}
			for (int l = 0; l < num8; l++)
			{
				int num9 = Random.Range(1, 4);
				int num10 = Random.Range(1, 4);
				int num11 = Random.Range(0, room_width - num9);
				int num12 = Random.Range(0, room_height - num10);
				for (int m = num11; m < num11 + num9; m++)
				{
					for (int n = num12; n < num12 + num10; n++)
					{
						if (map[m, n] == 0 || map[m, n] == -1)
						{
							map[m, n] = 2;
						}
					}
				}
			}
		}
		for (int num13 = 0; num13 < room_width; num13++)
		{
			for (int num14 = 0; num14 < room_height; num14++)
			{
				if (map[num13, num14] == 1)
				{
					GameObject gameObject = Object.Instantiate(MapManager.GetInstance().wall_list[0]);
					gameObject.transform.parent = wall_group;
					gameObject.transform.localPosition = new Vector3(room_x_offset + num13, room_y_offset + num14, 0f);
				}
				else if (map[num13, num14] == 2)
				{
					int num15 = Random.Range(0, 2);
					int num16 = Random.Range(0, 100);
					if (num16 < 8)
					{
						num15 = Random.Range(2, 5);
					}
					GameObject gameObject2 = Object.Instantiate(MapManager.GetInstance().obstacle_list[num15]);
					gameObject2.transform.parent = wall_group;
					gameObject2.transform.localPosition = new Vector3(room_x_offset + num13, room_y_offset + num14, 0f);
				}
				else if (map[num13, num14] == 0 || map[num13, num14] == -1)
				{
					floor_list.Add(new Vector2(num13, num14));
				}
				else if (map[num13, num14] > 2)
				{
					GameObject gameObject3 = Object.Instantiate(MapManager.GetInstance().obstacle_list[map[num13, num14]]);
					gameObject3.transform.parent = wall_group;
					gameObject3.transform.localPosition = new Vector3(room_x_offset + num13, room_y_offset + num14, 0f);
				}
			}
		}
	}

	private bool IsWallIntersect(int rx, int ry, int rw, int rh)
	{
		bool result = true;
		for (int i = rx - 1; i < rx + rw + 2; i++)
		{
			for (int j = ry - 1; j < ry + rh + 2; j++)
			{
				if (i >= 0 && j >= 0 && i < room_width && j < room_height && map[i, j] != 0)
				{
					result = false;
				}
			}
		}
		return result;
	}

	private void GetRoomReward()
	{
		int num = Random.Range(0, 100);
		float num2 = 1f;
		if (room_width > 15)
		{
			num2 += 0.5f;
			if (room_width > 21)
			{
				num2 += 0.5f;
			}
		}
		if (room_height > 15)
		{
			num2 += 0.5f;
			if (room_height > 21)
			{
				num2 += 0.5f;
			}
		}
		if (num < 50)
		{
			for (int i = 0; i < (int)num2 * 2; i++)
			{
				GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().energy);
				float x = Random.Range(-1f, 1f);
				float y = Random.Range(-1f, 1f);
				int num3 = Random.Range(5, 15);
				gameObject.GetComponent<RGCoin>().GetForce(new Vector2(x, y), num3);
				gameObject.transform.position = RGGameManager.GetInstance().player.position;
			}
		}
		else
		{
			for (int j = 0; j < (int)num2; j++)
			{
				GameObject gameObject2 = Object.Instantiate(RGGameManager.GetInstance().coin[2]);
				float x2 = Random.Range(-1f, 1f);
				float y2 = Random.Range(-1f, 1f);
				int num4 = Random.Range(5, 15);
				gameObject2.GetComponent<RGCoin>().GetForce(new Vector2(x2, y2), num4);
				gameObject2.transform.position = RGGameManager.GetInstance().player.position;
			}
		}
	}
}
