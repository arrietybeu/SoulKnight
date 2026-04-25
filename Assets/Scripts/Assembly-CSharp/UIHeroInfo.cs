using UnityEngine;
using UnityEngine.UI;

public class UIHeroInfo : MonoBehaviour
{
	private Image[] img_list = new Image[4];

	private Text[] text_list = new Text[4];

	private int[,] hero_info = new int[8, 4]
	{
		{ 4, 3, 3, 2 },
		{ 3, 2, 3, 4 },
		{ 2, 3, 4, 1 },
		{ 3, 3, 3, 4 },
		{ 3, 3, 3, 2 },
		{ 3, 3, 3, 2 },
		{ 2, 2, 2, 1 },
		{ 1, 4, 2, 1 }
	};

	private int[,] hero_value = new int[8, 4]
	{
		{ 6, 5, 180, 5 },
		{ 5, 3, 180, 10 },
		{ 3, 5, 240, 0 },
		{ 4, 4, 180, 10 },
		{ 5, 5, 180, 5 },
		{ 5, 5, 180, 5 },
		{ 3, 4, 120, 0 },
		{ 1, 8, 120, 0 }
	};

	private void Awake()
	{
		for (int i = 0; i < 4; i++)
		{
			img_list[i] = base.transform.Find("value" + (i + 1) + "/Image").GetComponent<Image>();
			text_list[i] = base.transform.Find("value" + (i + 1) + "/Text").GetComponent<Text>();
		}
	}

	public void GetChoice(int value, int level)
	{
		int[] array = new int[4];
		for (int i = 0; i < 4; i++)
		{
			array[i] = hero_value[value, i];
		}
		if (level > 0)
		{
			array[0]++;
			if (level > 1)
			{
				array[1]++;
				if (level > 2)
				{
					array[2] += 20;
				}
			}
		}
		for (int j = 0; j < 4; j++)
		{
			img_list[j].rectTransform.sizeDelta = new Vector2(150f * (float)hero_info[value, j] / 4f, 24f);
			text_list[j].text = string.Empty + array[j];
		}
	}
}
