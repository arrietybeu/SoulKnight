using UnityEngine;

public class UITeaching : MonoBehaviour
{
	private int index;

	private float fixed_x;

	private float fixed_y;

	public string[] tip_list;

	public Vector2[] point_list;

	private RectTransform the_button;

	private UIChoseHero ui_chose_hero;

	private void Start()
	{
		Vector2 sizeDelta = base.transform.parent.GetComponent<RectTransform>().sizeDelta;
		fixed_x = sizeDelta.x / 1280f;
		fixed_y = sizeDelta.y / 720f;
		the_button = base.transform.Find("Button").GetComponent<RectTransform>();
		the_button.localPosition = new Vector2(point_list[0].x * fixed_x, point_list[0].y * fixed_y);
		if (RGGameProcess.GetInstance().this_index != -1)
		{
			ui_chose_hero = base.transform.parent.Find("ui_chose").GetComponent<UIChoseHero>();
		}
		else
		{
			RGGameManager.GetInstance().ShowTempMessage(tip_list[0], -1f);
		}
	}

	public void OnBtnClick()
	{
		if (RGGameProcess.GetInstance().this_index == -1)
		{
			RGGameManager.GetInstance().UseSkill();
			RGGameManager.GetInstance().EndTempMessage();
			Object.Destroy(base.gameObject);
			Time.timeScale = 1f;
			return;
		}
		if (index == 0)
		{
			ui_chose_hero.GetChoice(0);
		}
		if (index == 1)
		{
			ui_chose_hero.BtnConfirm();
		}
		index++;
		if (index == 2)
		{
			RGGameManager.GetInstance().ShowTempMessage(tip_list[index], -1f);
			GameObject gameObject = Object.Instantiate(Resources.Load("Item/target_point")) as GameObject;
			gameObject.transform.SetParent(RGGameManager.GetInstance().temp_objects_parent);
			Object.Destroy(base.gameObject);
		}
		else
		{
			the_button.localPosition = new Vector2(point_list[index].x * fixed_x, point_list[index].y * fixed_y);
		}
	}
}
