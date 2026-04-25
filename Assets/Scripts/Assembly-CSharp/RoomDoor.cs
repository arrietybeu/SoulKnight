using I2.Loc;
using UnityEngine;

public class RoomDoor : MonoBehaviour, ItemInterface
{
	public AudioClip audio_clip;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 3f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_room_door"));
			RGGameManager.GetInstance().HideItemInfo();
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P") && other.GetComponent<RGController>().CompareItem(base.transform))
		{
			other.GetComponent<RGController>().SetItemtf(null);
			RGGameManager.GetInstance().HideObjectInfo();
		}
	}

	public void ItemTrigger(RGController controller)
	{
		RGGameProcess.GetInstance().SetUpPlayerInfo();
		RGGameProcess.GetInstance().NextScene();
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		controller.SetItemtf(null);
	}

	public int GetItemValue()
	{
		return 0;
	}

	public string GetItemName()
	{
		return "name";
	}

	public int GetItemLevel()
	{
		return 0;
	}
}
