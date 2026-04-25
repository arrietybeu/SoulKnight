using I2.Loc;
using UnityEngine;

public class TalkMercenary : MonoBehaviour, ItemInterface
{
	public AudioClip audio_clip;

	public string talk_string;

	public string talk_not_money;

	public int item_value = 10;

	private int state;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 2f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get(talk_string), 0);
			state = 0;
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(null);
			RGGameManager.GetInstance().HideObjectInfo();
		}
	}

	public void ItemTrigger(RGController controller)
	{
		RGMusicManager.GetInstance().PlayEffect(10);
		if (state == 0)
		{
			Vector3 position = base.transform.position;
			position.y += 2f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("I_hire_npc") + "<color=#ffff00ff>" + item_value + "G</color>", 0);
			state++;
			return;
		}
		if (RGGameProcess.GetInstance().coin_value >= item_value)
		{
			RGGameProcess.GetInstance().coin_value -= item_value;
			RGGameManager.GetInstance().ShowTextTalk(controller.transform, "-" + item_value + "G", 2.5f, 1f);
			RGGameManager.GetInstance().UpdateCoin();
			RGGameManager.GetInstance().HideObjectInfo();
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
			base.transform.parent.GetComponent<RGPetController>().master_tf = controller.transform;
			base.transform.parent.SendMessage("GetMercenary");
			Object.Destroy(base.gameObject);
		}
		else
		{
			RGGameManager.GetInstance().ShowTextTalk(controller.transform, ScriptLocalization.Get("I_no_money"), 2.5f, 1f);
			RGGameManager.GetInstance().HideObjectInfo();
			Invoke("NoMoney", 1f);
		}
		controller.SetItemtf(null);
	}

	private void NoMoney()
	{
		RGGameManager.GetInstance().ShowTextTalk(base.transform, ScriptLocalization.Get(talk_not_money), 2.5f, 1f);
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
