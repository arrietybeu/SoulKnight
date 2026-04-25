using I2.Loc;
using UnityEngine;

public class ObjectSafe : MonoBehaviour, ItemInterface, UIBtnInterface
{
	public GameObject ui_window;

	private UIWindowFurniture the_window;

	public int max_level = 5;

	private int[] gem_list = new int[5] { 200, 500, 800, 1200, 1800 };

	private string[] info_list;

	private int this_level;

	private void Start()
	{
		info_list = new string[6]
		{
			"0/5\n" + ScriptLocalization.Get("Object_safe_info") + "+0",
			"1/5\n" + ScriptLocalization.Get("Object_safe_info") + "+2",
			"2/5\n" + ScriptLocalization.Get("Object_safe_info") + "+4",
			"3/5\n" + ScriptLocalization.Get("Object_safe_info") + "+6",
			"4/5\n" + ScriptLocalization.Get("Object_safe_info") + "+8",
			"5/5\n" + ScriptLocalization.Get("Object_safe_info") + "+10"
		};
		this_level = PlayerPrefs.GetInt("furniture_safe_level", 0);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 2.5f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_safe"));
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
		gameObject.GetComponent<RectTransform>().localPosition = new Vector3(0f, 720f, 0f);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		the_window = gameObject.GetComponent<UIWindowFurniture>();
		if (this_level < max_level)
		{
			the_window.SetInfo(GetComponent<SpriteRenderer>().sprite, ScriptLocalization.Get("Object_safe"), info_list[this_level], ScriptLocalization.Get("UPGRADE"), gem_list[this_level], this);
		}
		else
		{
			the_window.SetInfo(GetComponent<SpriteRenderer>().sprite, ScriptLocalization.Get("Object_safe"), info_list[this_level], this);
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
		PlayerPrefs.SetInt("furniture_safe_level", this_level);
		RGGameProcess.GetInstance().coin_value += 2;
		RGGameManager.GetInstance().UpdateCoin();
		if (this_level < max_level)
		{
			the_window.SetInfo(GetComponent<SpriteRenderer>().sprite, ScriptLocalization.Get("Object_safe"), info_list[this_level], ScriptLocalization.Get("UPGRADE"), gem_list[this_level], this);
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
