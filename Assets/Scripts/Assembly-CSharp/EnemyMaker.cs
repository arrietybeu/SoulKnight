using Com.LuisPedroFonseca.ProCamera2D;
using UnityEngine;

public class EnemyMaker : MonoBehaviour
{
	public int room_size = 12;

	public int level = 1;

	private int enemy_point;

	public int this_count;

	private int part;

	[HideInInspector]
	public RGRoomX the_room;

	private Transform enemy_group;

	private int enemy_total_count;

	private void Awake()
	{
		enemy_group = base.transform.Find("enemy_group");
		the_room = base.transform.GetComponent<RGRoomX>();
	}

	private void Start()
	{
		AddDelegate();
		if (the_room.random_room && level > 0)
		{
			float num = 1f;
			if (the_room.room_width > 15)
			{
				num += 0.5f;
				if (the_room.room_width > 21)
				{
					num += 0.5f;
				}
			}
			if (the_room.room_height > 15)
			{
				num += 0.5f;
				if (the_room.room_height > 21)
				{
					num += 0.5f;
				}
			}
			level = (int)num;
		}
		if (level == 0)
		{
			enemy_point = 0;
			return;
		}
		if (level == 1)
		{
			enemy_point = Random.Range(8, 15);
		}
		else if (level == 2)
		{
			enemy_point = Random.Range(15, 24);
		}
		else if (level == 3)
		{
			enemy_point = Random.Range(24, 36);
		}
		else if (level == 5)
		{
			enemy_point = 50;
		}
		else if (level == -1)
		{
			enemy_point = 9999;
		}
		if (this_count == 0)
		{
			CreatePart();
		}
		else
		{
			part = 1;
		}
	}

	public void EnemyDead()
	{
		this_count--;
		ProCamera2DShake.Instance.ShakeUsingPreset("s_shake");
		if (this_count <= 0)
		{
			if (enemy_point > 0)
			{
				CreatePart();
				return;
			}
			RGGameManager.GetInstance().OnGameStateChange(2);
			RGGameManager.GetInstance().ShowSignpost();
			the_room.ClearRoom();
		}
	}

	private void CreatePart()
	{
		room_size = 12;
		while (room_size > 0)
		{
			CreateEnemy();
			this_count++;
			if (enemy_point <= 0)
			{
				break;
			}
		}
		if (part != 0)
		{
			Invoke("ShowUpEffect", 0.8f);
		}
		part++;
		if (RGGameProcess.GetInstance().this_index == -1 && GameObject.Find("/Canvas").transform.Find("ui_teaching") != null)
		{
			if (!RGGameManager.GetInstance().controller.SkillReady())
			{
				RGGameManager.GetInstance().controller.SetSkillReady();
			}
			GameObject.Find("/Canvas").transform.Find("ui_teaching").gameObject.SetActive(true);
			Time.timeScale = 0f;
		}
	}

	private void CreateEnemy()
	{
		if (part == 0)
		{
			GameObject gameObject = base.gameObject;
			int num = Random.Range(0, 200);
			if (num < 2)
			{
				int num2 = Random.Range(0, MapManager.GetInstance().ex_enemy_list.Length);
				gameObject = Object.Instantiate(MapManager.GetInstance().ex_enemy_list[num2]);
			}
			else
			{
				int num3 = Random.Range(0, MapManager.GetInstance().enemy_list.Length);
				gameObject = Object.Instantiate(MapManager.GetInstance().enemy_list[num3]);
			}
			enemy_point -= gameObject.GetComponent<RGEController>().consume;
			room_size -= gameObject.GetComponent<RGEController>().e_size;
			gameObject.transform.parent = enemy_group;
			enemy_total_count++;
			gameObject.name = the_room.name + "_" + enemy_total_count;
			int index = Random.Range(0, the_room.floor_list.Count);
			Vector2 vector = the_room.floor_list[index];
			vector.x += the_room.room_x_offset;
			vector.y += the_room.room_y_offset;
			gameObject.transform.localPosition = vector;
			return;
		}
		GameObject gameObject2 = Object.Instantiate(RGGameManager.GetInstance().lock_target);
		gameObject2.transform.parent = enemy_group;
		enemy_total_count++;
		int num4 = Random.Range(0, 200);
		if (num4 < 2)
		{
			int num5 = Random.Range(0, MapManager.GetInstance().ex_enemy_list.Length);
			gameObject2.GetComponent<TargetEffect>().SetTarget(MapManager.GetInstance().ex_enemy_list[num5], the_room.name + "_" + enemy_total_count);
			enemy_point -= MapManager.GetInstance().ex_enemy_list[num5].GetComponent<RGEController>().consume;
			room_size -= MapManager.GetInstance().ex_enemy_list[num5].GetComponent<RGEController>().e_size;
		}
		else
		{
			int num6 = Random.Range(0, MapManager.GetInstance().enemy_list.Length);
			gameObject2.GetComponent<TargetEffect>().SetTarget(MapManager.GetInstance().enemy_list[num6], the_room.name + "_" + enemy_total_count);
			enemy_point -= MapManager.GetInstance().enemy_list[num6].GetComponent<RGEController>().consume;
			room_size -= MapManager.GetInstance().enemy_list[num6].GetComponent<RGEController>().e_size;
		}
		int index2 = Random.Range(0, the_room.floor_list.Count);
		Vector2 vector2 = the_room.floor_list[index2];
		vector2.x += the_room.room_x_offset;
		vector2.y += the_room.room_y_offset;
		gameObject2.transform.localPosition = vector2;
	}

	private void ShowUpEffect()
	{
		RGMusicManager.GetInstance().PlayEffect(7);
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
		}
	}
}
