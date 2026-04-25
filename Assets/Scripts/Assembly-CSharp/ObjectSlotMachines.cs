using I2.Loc;
using UnityEngine;

public class ObjectSlotMachines : MonoBehaviour, ItemInterface
{
	public GameObject slot_ui;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 5f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_slot_machine"));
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
		GameObject gameObject = Object.Instantiate(slot_ui);
		gameObject.transform.SetParent(RGGameManager.GetInstance().temp_ui);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		gameObject.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		RGGameManager.GetInstance().ShowTempUI();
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
