using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class UIMessageBar : MonoBehaviour
{
	private Animator anim;

	private Text the_text;

	private bool showing;

	private void Awake()
	{
		anim = base.gameObject.GetComponent<Animator>();
		the_text = base.transform.Find("Text").GetComponent<Text>();
	}

	public void ShowMessage(string message, float time)
	{
		the_text.text = message;
		if (showing)
		{
			CancelInvoke("HideMessage");
			Invoke("HideMessage", time);
		}
		else
		{
			anim.SetBool("show", true);
			Invoke("HideMessage", time);
			showing = true;
		}
	}

	private void HideMessage()
	{
		anim.SetBool("show", false);
		showing = false;
	}

	public void ShowSignpost()
	{
		the_text.text = ScriptLocalization.Get("I_clear");
		anim.SetTrigger("show_signpost");
	}
}
