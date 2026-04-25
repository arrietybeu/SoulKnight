using I2.Loc;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIPlot : MonoBehaviour
{
	private Animator anim;

	private bool can_click;

	public Sprite[] img_list;

	private Image bg_img;

	private Text text_info;

	private void Start()
	{
		bg_img = base.transform.Find("Image").GetComponent<Image>();
		anim = base.transform.GetComponent<Animator>();
		text_info = base.transform.Find("Text").GetComponent<Text>();
		Invoke("Tap1", 4f);
	}

	public void ShowText()
	{
		can_click = true;
		GameObject.Find("/Canvas/Button/Text").GetComponent<Text>().enabled = true;
		Invoke("Tap1", 4f);
	}

	public void BtnClick()
	{
		if (can_click)
		{
			Tap1();
		}
	}

	public void Tap1()
	{
		CancelInvoke("Tap1");
		anim.SetBool("show_mubu", true);
		Invoke("DoTap1", 0.5f);
	}

	private void DoTap1()
	{
		bg_img.sprite = img_list[0];
		text_info.text = ScriptLocalization.Get("I_plot2");
		anim.SetBool("show_mubu", false);
		Invoke("Tap2", 4f);
	}

	public void Tap2()
	{
		CancelInvoke("Tap2");
		anim.SetBool("show_mubu", true);
		Invoke("DoTap2", 0.5f);
	}

	private void DoTap2()
	{
		bg_img.enabled = false;
		anim.SetBool("show_mubu", false);
		text_info.text = ScriptLocalization.Get("I_plot3");
		Invoke("Tap3", 3f);
	}

	public void Tap3()
	{
		SceneManager.LoadScene("Scene_Tutorial");
	}
}
