using System.Collections.Generic;
using UnityEngine;

public class RGBigRoom : RGRoomX
{
	private void Awake()
	{
		floor_group = base.transform.Find("floor_group");
		if (random_room && room_width < 15)
		{
			int[] array = new int[3] { 15, 21, 25 };
			room_width = array[Random.Range(0, 3)];
			room_height = array[Random.Range(0, 3)];
		}
		map = new int[room_width, room_height];
		floor_list = new List<Vector2>();
	}

	private void Start()
	{
	}
}
