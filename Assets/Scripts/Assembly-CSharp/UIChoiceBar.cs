using UnityEngine;
using UnityEngine.UI;

public class UIChoiceBar : MonoBehaviour
{
	public int item_count = 8;

	private RectTransform[] items;

	private RectTransform the_tag;

	private Image[] char_img_list = new Image[8];

	private void Awake()
	{
		the_tag = base.transform.Find("tag").GetComponent<RectTransform>();
		items = new RectTransform[item_count];
		for (int i = 0; i < item_count; i++)
		{
			items[i] = base.transform.Find("c" + (i + 1)).GetComponent<RectTransform>();
			char_img_list[i] = base.transform.Find("c" + (i + 1) + "/Image").GetComponent<Image>();
		}
	}

	private void Start()
	{
		for (int i = 0; i < item_count; i++)
		{
			if (RGSaveManager.GetInstance().char_list[i].unlock)
			{
				char_img_list[i].color = new Color(1f, 1f, 1f);
			}
		}
	}

	public void GetChoice(int value)
	{
		the_tag.localPosition = items[value].localPosition;
	}

	public void GetUnLock(int value)
	{
		char_img_list[value].color = new Color(1f, 1f, 1f);
	}
}
