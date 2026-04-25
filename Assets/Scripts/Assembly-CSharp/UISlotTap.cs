using UnityEngine;
using UnityEngine.UI;

public class UISlotTap : MonoBehaviour
{
	public Sprite[] spr_list;

	public int this_index;

	private UISlot the_slot;

	private Image img_1;

	private Image img_2;

	private Image img_3;

	private Animator anim;

	private int lowdow;

	private float a_speed = 3f;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		img_1 = base.transform.Find("img_1").GetComponent<Image>();
		img_2 = base.transform.Find("img_2").GetComponent<Image>();
		img_3 = base.transform.Find("img_3").GetComponent<Image>();
	}

	private void Start()
	{
		the_slot = base.transform.parent.parent.GetComponent<UISlot>();
	}

	public void StartRoll()
	{
		lowdow = 0;
		a_speed = 2f;
		anim.speed = a_speed;
		anim.SetBool("play", true);
		Invoke("LowDown", 2f + 0.5f * (float)this_index);
	}

	private void LowDown()
	{
		lowdow = 1;
	}

	private void Update()
	{
		if (lowdow == 1)
		{
			a_speed *= 0.95f;
			anim.speed = a_speed;
			if (a_speed <= 0.5f)
			{
				lowdow = 2;
				a_speed = 0.5f;
				anim.speed = a_speed;
			}
		}
	}

	public void ChangeImg(int value)
	{
		if (lowdow == 2 && value == 1)
		{
			anim.speed = a_speed;
			img_1.sprite = spr_list[the_slot.reslut[this_index]];
			lowdow = 3;
			return;
		}
		if (lowdow == 3 && value == 2)
		{
			the_slot.EndRoll();
			anim.SetBool("play", false);
			return;
		}
		int num = Random.Range(0, 6);
		switch (value)
		{
		case 0:
			img_1.sprite = spr_list[num];
			break;
		case 1:
			img_2.sprite = spr_list[num];
			break;
		case 2:
			img_3.sprite = spr_list[num];
			break;
		}
	}
}
