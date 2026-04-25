using UnityEngine;

public class UIBtnChoseHero : MonoBehaviour
{
	private UIChoseHero chose_hero;

	public int index;

	private void Start()
	{
		chose_hero = GameObject.Find("/Canvas/ui_chose").GetComponent<UIChoseHero>();
	}

	public void BtnClick()
	{
		chose_hero.GetChoice(index);
	}
}
