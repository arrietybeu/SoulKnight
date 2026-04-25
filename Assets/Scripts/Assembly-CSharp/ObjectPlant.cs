using I2.Loc;
using UnityEngine;

public class ObjectPlant : MonoBehaviour, ItemInterface, UIBtnInterface
{
	public Sprite img_1;

	public Sprite img_2;

	public GameObject ui_window;

	private UIWindowFurniture the_window;

	public int max_level = 5;

	private string[] info_list;

	private int[] gem_list = new int[5] { 200, 500, 800, 1200, 1800 };

	private int this_level;

	private void Start()
	{
		info_list = new string[6]
		{
			"0/5\n" + ScriptLocalization.Get("A_speed") + "+0",
			"1/5\n" + ScriptLocalization.Get("A_speed") + "+0.2",
			"2/5\n" + ScriptLocalization.Get("A_speed") + "+0.4",
			"3/5\n" + ScriptLocalization.Get("A_speed") + "+0.6",
			"4/5\n" + ScriptLocalization.Get("A_speed") + "+0.8",
			"5/5\n" + ScriptLocalization.Get("A_speed") + "+1"
		};
		this_level = PlayerPrefs.GetInt("furniture_plant_level", 0);
		if (this_level == 5)
		{
			GetComponent<SpriteRenderer>().sprite = img_2;
		}
		else if (this_level >= 2)
		{
			GetComponent<SpriteRenderer>().sprite = img_1;
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 2.5f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_plant"));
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
		GameObject gameObject = Object.Instantiate(ui_window);
		gameObject.transform.SetParent(UICanvas.GetInstance().transform);
		gameObject.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		the_window = gameObject.GetComponent<UIWindowFurniture>();
		if (this_level < max_level)
		{
			the_window.SetInfo(GetComponent<SpriteRenderer>().sprite, ScriptLocalization.Get("Object_plant"), info_list[this_level], ScriptLocalization.Get("UPGRADE"), gem_list[this_level], this);
		}
		else
		{
			the_window.SetInfo(GetComponent<SpriteRenderer>().sprite, ScriptLocalization.Get("Object_plant"), info_list[this_level], this);
			the_window.HideBtnYes(this);
		}
		the_window.ShowWindow();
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

	public void BtnClick1()
	{
		this_level++;
		PlayerPrefs.SetInt("furniture_plant_level", this_level);
		if (this_level == 5)
		{
			GetComponent<SpriteRenderer>().sprite = img_2;
		}
		else if (this_level >= 2)
		{
			GetComponent<SpriteRenderer>().sprite = img_1;
		}
		if (this_level < max_level)
		{
			the_window.SetInfo(GetComponent<SpriteRenderer>().sprite, ScriptLocalization.Get("Object_plant"), info_list[this_level], ScriptLocalization.Get("UPGRADE"), gem_list[this_level], this);
		}
		else
		{
			the_window.HideBtnYes(this);
		}
	}

	public void BtnClick2()
	{
		Invoke("DestroyWindow", 0.5f);
	}

	private void DestroyWindow()
	{
		Object.Destroy(the_window.gameObject);
		the_window = null;
	}
}
