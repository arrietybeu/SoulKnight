using I2.Loc;
using UnityEngine;

public class RGContainer : MonoBehaviour, ItemInterface
{
	public AudioClip audio_clip;

	private Transform item;

	private ItemInterface the_item;

	private GameObject sell_obj;

	private int item_value;

	public bool read_xml;

	public int level = 1;

	private ChestInfo chest_info;

	public GameObject[] object_list;

	public int[] object_rate;

	private int total;

	private void Start()
	{
		item = base.transform.Find("item");
		if (read_xml)
		{
			int num = MapManager.GetInstance().chest_level + level;
			if (num > 5)
			{
				num = 5;
			}
			if (level == 2)
			{
				chest_info = ChestXmlReader.GetInstance().GetChestInfo(6);
			}
			else
			{
				chest_info = ChestXmlReader.GetInstance().GetChestInfo(num);
			}
			for (int i = 0; i < chest_info.rates.Length - 2; i++)
			{
				total += chest_info.rates[i];
			}
		}
		else
		{
			for (int j = 0; j < object_rate.Length; j++)
			{
				total += object_rate[j];
			}
		}
		int num2 = Random.Range(0, total);
		int num3 = 0;
		int num4 = 0;
		if (read_xml)
		{
			for (int k = 0; k < chest_info.rates.Length; k++)
			{
				num3 += chest_info.rates[k];
				if (num2 < num3)
				{
					num4 = k;
					break;
				}
			}
			sell_obj = Object.Instantiate(Resources.Load(chest_info.items[num4]), item.position, Quaternion.identity) as GameObject;
			sell_obj.name = chest_info.items[num4].Substring(chest_info.items[num4].LastIndexOf("/") + 1);
		}
		else
		{
			for (int l = 0; l < object_rate.Length; l++)
			{
				num3 += object_rate[l];
				if (num2 < num3)
				{
					num4 = l;
					break;
				}
			}
			sell_obj = Object.Instantiate(object_list[num4], item.position, Quaternion.identity) as GameObject;
			sell_obj.name = object_list[num4].name;
		}
		sell_obj.transform.parent = item.transform;
		sell_obj.GetComponent<BoxCollider2D>().enabled = false;
		the_item = sell_obj.GetComponent<ItemInterface>();
		item_value = the_item.GetItemValue();
		float num5 = 0f;
		if (RGGameProcess.GetInstance().this_index > 3)
		{
			num5 += (float)(RGGameProcess.GetInstance().this_index - 2) * 0.1f;
		}
		if (num5 > 1f)
		{
			num5 = 1f;
		}
		if (RGGameProcess.GetInstance().buff_bargain)
		{
			num5 -= 0.4f;
		}
		item_value += (int)(num5 * (float)the_item.GetItemValue());
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 1.4f;
			RGGameManager.GetInstance().ShowObjectInfo(position, "<color=#ffff00ff>" + item_value + "G</color> " + the_item.GetItemName(), the_item.GetItemLevel());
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
		if (RGGameProcess.GetInstance().coin_value >= item_value)
		{
			RGGameProcess.GetInstance().coin_value -= item_value;
			RGGameManager.GetInstance().ShowTextTalk(controller.transform, "<color=#ffff00ff>-" + item_value + "G</color>", 2.5f, 1f);
			RGGameManager.GetInstance().UpdateCoin();
			the_item.ItemTrigger(controller);
			base.transform.GetComponent<BoxCollider2D>().enabled = false;
			RGGameManager.GetInstance().HideObjectInfo();
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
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
