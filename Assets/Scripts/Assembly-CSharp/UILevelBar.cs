using UnityEngine;
using UnityEngine.UI;

public class UILevelBar : MonoBehaviour
{
	private Image[] star_list = new Image[5];

	private Image img_bg;

	public Color[] color_list;

	private void Awake()
	{
		for (int i = 0; i < 5; i++)
		{
			star_list[i] = base.transform.GetChild(i).GetComponent<Image>();
		}
		img_bg = base.transform.GetComponent<Image>();
	}

	public void ShowLevelBar(int level, int color_index)
	{
		img_bg.color = color_list[color_index];
		for (int i = 0; i < 5; i++)
		{
			if (i < level)
			{
				star_list[i].color = new Color(1f, 1f, 1f);
			}
			else
			{
				star_list[i].color = new Color(0.2f, 0.2f, 0.2f);
			}
		}
	}
}
