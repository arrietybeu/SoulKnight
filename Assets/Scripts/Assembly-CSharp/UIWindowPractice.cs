using UnityEngine;
using UnityEngine.UI;

public class UIWindowPractice : RGUIWindow
{
	public Sprite[] player_sprite_list;

	public Sprite[] buff_sprite_list;

	public AudioClip btn_clip;

	public UIWindowPause winodw_pause;

	private Image[] img_buff_list = new Image[5];

	private Image img_player;

	private Image img_weapon;

	private int[] buff_index_list = new int[5];

	private int this_player_index;

	private int this_weapon_index;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		img_player = base.transform.Find("ui_player/img_hero/Image").GetComponent<Image>();
		img_weapon = base.transform.Find("ui_weapon/img_weapon").GetComponent<Image>();
		for (int i = 0; i < 5; i++)
		{
			img_buff_list[i] = base.transform.Find("buff_list/b" + (i + 1)).GetComponent<Image>();
		}
	}

	private void Start()
	{
		Invoke("ShowWinodw", 1f);
	}

	private void ShowWinodw()
	{
		anim.SetBool("show", true);
		awake = true;
	}

	public void BtnBuffClick(int index)
	{
		buff_index_list[index]++;
		if (buff_index_list[index] > 20)
		{
			buff_index_list[index] = 0;
		}
		for (int i = 0; i < 5; i++)
		{
			if (index != i && buff_index_list[i] == buff_index_list[index])
			{
				BtnBuffClick(index);
				return;
			}
		}
		img_buff_list[index].sprite = buff_sprite_list[buff_index_list[index]];
	}

	public void BtnHomeClick()
	{
		if (awake)
		{
			RGGameManager.GetInstance().BtnRetryClick();
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
		}
	}

	public void BtnContinueClick()
	{
		if (awake)
		{
			awake = false;
			anim.SetBool("show", false);
			for (int i = 0; i < 5; i++)
			{
				RGGameProcess.GetInstance().GetBuff(buff_index_list[i]);
				RGGameProcess.GetInstance().buff_index_list[i] = buff_index_list[i];
			}
			RGGameManager.GetInstance().CreatePlayer();
			RGGameManager.GetInstance().CreatePet();
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
			winodw_pause.UpdateInfo();
			Object.Destroy(base.gameObject, 1f);
		}
	}

	public void BtnPlayerClick(int value)
	{
		this_player_index += value;
		if (this_player_index > 7)
		{
			this_player_index = 0;
		}
		if (this_player_index < 0)
		{
			this_player_index = 7;
		}
		img_player.sprite = player_sprite_list[this_player_index];
		RGGameProcess.GetInstance().player_index = this_player_index + 1;
	}

	public void BtnWeaponClick(int value)
	{
		this_weapon_index += value;
		if (this_weapon_index > 119)
		{
			this_weapon_index = 0;
		}
		if (this_weapon_index < 0)
		{
			this_weapon_index = 119;
		}
		string text = "weapon_";
		if (this_weapon_index < 100)
		{
			text += "0";
		}
		if (this_weapon_index < 10)
		{
			text += "0";
		}
		text += this_weapon_index;
		img_weapon.sprite = (Resources.Load("Weapon/" + text) as GameObject).transform.Find("w").GetComponent<SpriteRenderer>().sprite;
		RGGameProcess.GetInstance().weapon2 = text;
	}
}
