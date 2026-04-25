using I2.Loc;
using UnityEngine;

public class RGEnergyPot : MonoBehaviour, ItemInterface
{
	public int energy = 50;

	public int item_value = 20;

	public string item_name = "Energy Pot";

	public AudioClip audio_clip;

	private void Start()
	{
		if (RGGameProcess.GetInstance().buff_digestive)
		{
			energy += 40;
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 1.5f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get(item_name), 0);
			RGGameManager.GetInstance().HideItemInfo();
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
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		controller.role_attribute.energy += energy;
		RGGameManager.GetInstance().ShowTextEnergy(controller.transform.position, energy, 2f, "player");
		if (controller.role_attribute.energy > controller.role_attribute.max_energy)
		{
			controller.role_attribute.energy = controller.role_attribute.max_energy;
		}
		RGGameManager.GetInstance().UpdateEnergyBar();
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect02);
		gameObject.transform.SetParent(controller.transform, false);
		RGGameManager.GetInstance().HideObjectInfo();
		controller.SetItemtf(null);
		Object.Destroy(base.gameObject);
	}

	public int GetItemValue()
	{
		return item_value;
	}

	public string GetItemName()
	{
		return ScriptLocalization.Get(item_name);
	}

	public int GetItemLevel()
	{
		return 0;
	}
}
