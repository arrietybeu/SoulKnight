using UnityEngine;

public class RGDoorTrigger : MonoBehaviour
{
	private RGDoor the_door;

	private void Start()
	{
		the_door = base.transform.parent.GetComponent<RGDoor>();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.tag.Equals("Body_P") && the_door.open && RGGameManager.GetInstance().game_state == 2)
		{
			if (the_door.the_room.process == 0)
			{
				the_door.the_room.process = 1;
				MapManager.GetInstance().the_room = the_door.the_room;
				MapManager.GetInstance().this_room_x = the_door.the_room.room_x;
				MapManager.GetInstance().this_room_y = the_door.the_room.room_y;
				MapManager.GetInstance().room_tf = base.transform.parent.parent;
				the_door.the_room.StartRoom();
			}
			RGGameManager.GetInstance().UpdateMap();
		}
	}
}
