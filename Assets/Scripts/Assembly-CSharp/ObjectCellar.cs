using I2.Loc;
using UnityEngine;

public class ObjectCellar : MonoBehaviour, ItemInterface
{
	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 3f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_cellar"));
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
		controller.transform.position = new Vector3(0f, -52f, 0f);
		controller.role_attribute.speed_rate += 0.5f;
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
