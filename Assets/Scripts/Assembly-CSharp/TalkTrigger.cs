using I2.Loc;
using UnityEngine;

public class TalkTrigger : MonoBehaviour, ItemInterface
{
	public string npc_name = "npc";

	public string[] talk_list;

	public int[] talk_time;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 1.6f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get(npc_name), 0);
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
		int num = Random.Range(0, talk_list.Length);
		RGMusicManager.GetInstance().PlayEffect(10);
		RGGameManager.GetInstance().ShowTextTalk(base.transform.parent, ScriptLocalization.Get(talk_list[num]), 2f, talk_time[num]);
		RGGameManager.GetInstance().HideObjectInfo();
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
