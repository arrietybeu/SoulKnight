using UnityEngine;
using UnityEngine.UI;

public class UITextInfo : MonoBehaviour
{
	public int text_value;

	private Text the_text;

	private Animator anim;

	private Transform target;

	private float offset;

	public Color[] color_list;

	private bool has_target;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		the_text = base.transform.Find("Text").GetComponent<Text>();
	}

	private void Update()
	{
		if (has_target)
		{
			Vector3 position = target.position;
			position.y += offset;
			base.transform.GetComponent<RectTransform>().localPosition = position;
		}
	}

	public void ShowTextHurt(Transform value1, int value2, float value3)
	{
		target = value1;
		has_target = true;
		AddHurtValue(value2);
		the_text.color = color_list[1];
		offset = value3;
	}

	public void ShowTextEnergy(int value)
	{
		AddValue(value, string.Empty, 0.3f);
		the_text.color = color_list[2];
	}

	public void ShowTextCoin(int value)
	{
		AddValue(value, "G", 0.3f);
		the_text.color = color_list[3];
	}

	public void ShowTextHp(int value)
	{
		AddValue(value, string.Empty, 0.3f);
		the_text.color = color_list[1];
	}

	public void ShowTextInfo(string value, float value2)
	{
		the_text.text = value;
		the_text.color = color_list[0];
		Invoke("EndShowTime", value2);
	}

	public void ShowTalk(Transform value1, string value2, float value3, float value4)
	{
		target = value1;
		has_target = true;
		the_text.text = value2;
		the_text.color = color_list[0];
		offset = value3;
		Invoke("EndShowTime", value4);
	}

	public void ShowTalk(Transform value1, string value2, float value3, float value4, Color value5)
	{
		target = value1;
		has_target = true;
		the_text.text = value2;
		the_text.color = value5;
		offset = value3;
		Invoke("EndShowTime", value4);
	}

	public void AddHurtValue(int value)
	{
		text_value += value;
		the_text.text = string.Empty + text_value;
		anim.SetTrigger("show_info");
		CancelInvoke("EndShowTime");
		Invoke("EndShowTime", 0.2f);
	}

	public void AddValue(int value1, string value2, float value3)
	{
		text_value += value1;
		the_text.text = "+" + text_value + value2;
		anim.SetTrigger("show_info");
		CancelInvoke("EndShowTime");
		Invoke("EndShowTime", value3);
	}

	public void ChangeTalk(string value1, float value2)
	{
		the_text.text = value1;
		the_text.color = color_list[0];
		CancelInvoke("EndShowTime");
		Invoke("EndShowTime", value2);
	}

	public void ChangeTalk(string value1, float value2, Color value3)
	{
		the_text.text = value1;
		the_text.color = value3;
		CancelInvoke("EndShowTime");
		Invoke("EndShowTime", value2);
	}

	private void EndShowTime()
	{
		base.gameObject.name = "text_info";
		anim.SetTrigger("text_info_end");
		Object.Destroy(base.gameObject, 0.5f);
	}
}
