using I2.Loc;
using UnityEngine;

public class TalkStatue : MonoBehaviour, ItemInterface
{
	private SpriteRenderer light_renderer;

	public AudioClip audio_clip;

	public string string_name;

	public string string_info;

	public int item_value = 10;

	public int statue_index;

	private bool has_use;

	private int state;

	private void Start()
	{
		light_renderer = base.transform.Find("light").GetComponent<SpriteRenderer>();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 5f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get(string_name), 0);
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
		if (has_use || statue_index == RGGameProcess.GetInstance().statue_index)
		{
			return;
		}
		if (state == 0)
		{
			Vector3 position = base.transform.position;
			position.y += 5f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("I_use_statue") + "<color=#ffff00ff>" + item_value + "G</color>", 0);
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
			light_renderer.enabled = false;
			if (controller.transform.Find("buff_statue") != null)
			{
				Object.Destroy(controller.transform.Find("buff_statue").gameObject);
			}
			GameObject gameObject = Object.Instantiate(Resources.Load("Effect/buff_statue_" + statue_index)) as GameObject;
			gameObject.name = "buff_statue";
			gameObject.transform.SetParent(controller.transform, false);
			RGGameProcess.GetInstance().statue_index = statue_index;
			has_use = true;
		}
		else
		{
			RGGameManager.GetInstance().ShowTextTalk(controller.transform, ScriptLocalization.Get("I_no_money"), 2.5f, 1f);
			RGGameManager.GetInstance().HideObjectInfo();
		}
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
