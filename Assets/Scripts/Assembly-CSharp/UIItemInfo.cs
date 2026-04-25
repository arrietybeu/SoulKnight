using UnityEngine;
using UnityEngine.UI;

public class UIItemInfo : MonoBehaviour
{
	public Sprite[] sprite_list;

	private Image[] img_list = new Image[4];

	private Text[] text_list = new Text[4];

	private void Awake()
	{
		for (int i = 1; i <= 4; i++)
		{
			img_list[i - 1] = base.transform.Find("bg/value" + i).GetComponent<Image>();
			text_list[i - 1] = base.transform.Find("bg/value" + i + "/Text").GetComponent<Text>();
		}
	}

	private void Update()
	{
	}

	public void SetItemInfo(int[] icons, string[] values)
	{
		for (int i = 0; i < 4; i++)
		{
			img_list[i].sprite = sprite_list[icons[i]];
			text_list[i].text = values[i];
		}
	}
}
