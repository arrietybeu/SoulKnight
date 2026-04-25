using I2.Loc;
using UnityEngine;

public class ObjectExhibition : MonoBehaviour, ItemInterface
{
	public enum ExhibitionType
	{
		Weapon = 0,
		Enemy = 1
	}

	public ExhibitionType object_type;

	public string item_id = string.Empty;

	public int item_level;

	public string item_info = string.Empty;

	public int[] level_clause;

	private int item_score;

	private SpriteRenderer item_icon;

	private string the_name;

	private string the_info;

	private int the_level;

	private void Start()
	{
		item_icon = base.transform.Find("icon").GetComponent<SpriteRenderer>();
		item_score = PlayerPrefs.GetInt("score_" + item_id, 0);
		the_level = 0;
		for (int i = 0; i < 5 && item_score >= level_clause[i]; i++)
		{
			the_level++;
		}
		if (the_level != 0)
		{
			if (the_level == 5)
			{
				if (object_type == ExhibitionType.Enemy)
				{
					the_info = ScriptLocalization.Get("I_kill") + item_score;
				}
				else
				{
					the_info = ScriptLocalization.Get("I_get") + item_score;
				}
			}
			else
			{
				the_info = ScriptLocalization.Get("I_next_level") + item_score + "/" + level_clause[the_level];
			}
			if (object_type == ExhibitionType.Enemy)
			{
				the_name = ScriptLocalization.Get(item_id);
			}
			else
			{
				the_name = ScriptLocalization.Get("weapon/" + item_id);
			}
		}
		else
		{
			item_icon.color = new Color(0f, 0f, 0f);
			the_name = "?";
			item_level = 0;
			the_info = ScriptLocalization.Get("I_did_not_found");
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 3f;
			RGGameManager.GetInstance().ShowObjectInfo(position, the_name, item_level);
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P") && other.GetComponent<RGController>().CompareItem(base.transform))
		{
			other.GetComponent<RGController>().SetItemtf(null);
			RGGameManager.GetInstance().HideObjectInfo();
			RGGameManager.GetInstance().HideItemInfo();
		}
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

	public void ItemTrigger(RGController controller)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("UI/window_exhibition")) as GameObject;
		gameObject.transform.SetParent(UICanvas.GetInstance().transform, false);
		gameObject.GetComponent<UIWinodwExhibition>().ShowWindow(item_icon.sprite, the_name, the_info, the_level);
		RGGameManager.GetInstance().HideObjectInfo();
		controller.SetItemtf(null);
	}
}
