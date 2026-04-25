using UnityEngine;

public class RGAisle : MonoBehaviour
{
	private Transform wall_group;

	private Transform floor_group;

	private Transform door_group;

	private int direction;

	private RGRoomX the_room;

	private void Awake()
	{
		wall_group = base.transform.Find("wall");
		floor_group = base.transform.Find("floor");
		door_group = base.transform.Find("door");
	}

	public void CreateAisle()
	{
		if (direction == 0)
		{
			door_group.transform.localPosition = new Vector3(the_room.room_x_offset + the_room.room_width, 20f, 0f);
		}
		else if (direction == 2)
		{
			door_group.transform.localPosition = new Vector3(the_room.room_x_offset - 1, 20f, 0f);
		}
		else if (direction == 1)
		{
			door_group.transform.localPosition = new Vector3(20f, the_room.room_y_offset - 1, 0f);
		}
		else if (direction == 3)
		{
			door_group.transform.localPosition = new Vector3(20f, the_room.room_y_offset + the_room.room_height, 0f);
		}
		CreateFloor();
		CreateAisleWall();
	}

	private void CreateAisleWall()
	{
		if (direction == 0 || direction == 2)
		{
			for (int i = 0; i < the_room.room_x_offset - 1; i++)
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
				int num5 = 0;
				num5 = ((direction != 0) ? i : (the_room.room_x_offset + the_room.room_width + 1 + i));
				gameObject.transform.localPosition = new Vector3(num5, 17f, 0f);
				gameObject2.transform.localPosition = new Vector3(num5, 23f, 0f);
			}
			return;
		}
		for (int j = 0; j < the_room.room_y_offset - 1; j++)
		{
			int num6 = Random.Range(0, 100);
			int num7 = 0;
			if (num6 < 6)
			{
				num7 = 1;
			}
			int num8 = Random.Range(0, 100);
			int num9 = 0;
			if (num8 < 6)
			{
				num9 = 1;
			}
			GameObject gameObject3 = Object.Instantiate(MapManager.GetInstance().wall_list[num7]);
			gameObject3.transform.parent = wall_group;
			GameObject gameObject4 = Object.Instantiate(MapManager.GetInstance().wall_list[num9]);
			gameObject4.transform.parent = wall_group;
			int num10 = 0;
			num10 = ((direction != 3) ? j : (the_room.room_y_offset + the_room.room_height + 1 + j));
			gameObject3.transform.localPosition = new Vector3(17f, num10, 0f);
			gameObject4.transform.localPosition = new Vector3(23f, num10, 0f);
		}
	}

	private void CreateFloor()
	{
		int num = 0;
		int num2 = 0;
		if (direction == 0 || direction == 2)
		{
			num = the_room.room_x_offset - 1;
			num2 = 5;
		}
		else
		{
			num = 5;
			num2 = the_room.room_y_offset - 1;
		}
		int[,] array = new int[num, num2];
		int[,] array2 = new int[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				int num3 = Random.Range(0, 2);
				array[i, j] = num3;
			}
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num2; l++)
			{
				int num4 = 0;
				if (array[k, l] == 0)
				{
					num4++;
				}
				if (k > 0 && array[k - 1, l] == 0)
				{
					num4++;
				}
				if (k < num - 1 && array[k + 1, l] == 0)
				{
					num4++;
				}
				if (l > 0 && array[k, l - 1] == 0)
				{
					num4++;
				}
				if (l < num2 - 1 && array[k, l + 1] == 0)
				{
					num4++;
				}
				array2[k, l] = num4;
			}
		}
		for (int m = 0; m < num; m++)
		{
			for (int n = 0; n < num2; n++)
			{
				int num5 = 0;
				if (array2[m, n] > 0 && array2[m, n] < 3)
				{
					int num6 = Random.Range(0, 4);
					if (num6 > 2)
					{
						num5 = 1;
					}
				}
				else if (array2[m, n] < 4)
				{
					num5 = Random.Range(2, 4);
				}
				else
				{
					int num7 = Random.Range(0, 4);
					num5 = ((num7 <= 2) ? 5 : 4);
				}
				GameObject gameObject = Object.Instantiate(MapManager.GetInstance().floor_list[num5]);
				gameObject.transform.parent = floor_group;
				int num8 = 0;
				int num9 = 0;
				if (direction == 0)
				{
					num8 = the_room.room_x_offset + the_room.room_width + 1 + m;
					num9 = 18 + n;
				}
				else if (direction == 2)
				{
					num8 = m;
					num9 = 18 + n;
				}
				else if (direction == 1)
				{
					num8 = 18 + m;
					num9 = n;
				}
				else if (direction == 3)
				{
					num8 = 18 + m;
					num9 = the_room.room_y_offset + the_room.room_height + 1 + n;
				}
				gameObject.transform.localPosition = new Vector3(num8, num9, 0f);
			}
		}
	}

	public void CreateWall()
	{
		door_group.gameObject.SetActive(false);
		for (int i = 0; i < 5; i++)
		{
			int num = Random.Range(0, 100);
			int num2 = 0;
			if (num < 6)
			{
				num2 = 1;
			}
			int num3 = 0;
			int num4 = 0;
			if (direction == 0)
			{
				num3 = the_room.room_x_offset + the_room.room_width;
				num4 = 18 + i;
			}
			else if (direction == 2)
			{
				num3 = the_room.room_x_offset - 1;
				num4 = 18 + i;
			}
			else if (direction == 1)
			{
				num3 = 18 + i;
				num4 = the_room.room_y_offset - 1;
			}
			else if (direction == 3)
			{
				num3 = 18 + i;
				num4 = the_room.room_height + the_room.room_y_offset;
			}
			GameObject gameObject = Object.Instantiate(MapManager.GetInstance().wall_list[num2]);
			gameObject.transform.parent = wall_group;
			gameObject.transform.localPosition = new Vector3(num3, num4, 0f);
		}
	}

	public void SetDirection(int value1, RGRoomX value2)
	{
		direction = value1;
		the_room = value2;
	}
}
