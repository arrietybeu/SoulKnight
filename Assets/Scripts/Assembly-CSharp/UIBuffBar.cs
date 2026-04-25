using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class UIBuffBar : MonoBehaviour
{
	public AudioClip audio_clip;

	private UILoading ui_loading;

	private RectTransform target;

	public Sprite[] buff_img_list;

	public string[] buff_tip_list;

	private RGGameProcess game_proccess;

	private List<int> random_list;

	private int[] buff_index = new int[3];

	private Image buff1;

	private Image buff2;

	private Image buff3;

	private Text text_tip;

	private Animator anim;

	public bool[] buff_list = new bool[15];

	private int focus_index = -1;

	private bool can_click;

	private void Awake()
	{
		ui_loading = GameObject.Find("/Loading_img").GetComponent<UILoading>();
		text_tip = base.transform.parent.Find("Tip").GetComponent<Text>();
		target = base.transform.Find("target").GetComponent<RectTransform>();
		buff1 = base.transform.Find("buff1").GetComponent<Image>();
		buff2 = base.transform.Find("buff2").GetComponent<Image>();
		buff3 = base.transform.Find("buff3").GetComponent<Image>();
		anim = base.transform.parent.GetComponent<Animator>();
	}

	private void Start()
	{
		random_list = new List<int>();
		game_proccess = RGGameProcess.GetInstance();
		GetBuffIndex();
		can_click = AddBuff();
	}

	private void Update()
	{
		if (Input.GetButtonDown("BtnR") && focus_index < 2)
		{
			BtnClick(focus_index + 1);
		}
		if (Input.GetButtonDown("BtnL"))
		{
			if (focus_index == -1)
			{
				BtnClick(0);
			}
			else if (focus_index > 0)
			{
				BtnClick(focus_index - 1);
			}
		}
		if (Input.GetButtonDown("BtnA"))
		{
			if (focus_index == -1)
			{
				BtnClick(0);
			}
			else
			{
				BtnClick(focus_index);
			}
		}
	}

	public void BtnClick(int value)
	{
		if (!can_click)
		{
			return;
		}
		if (value == focus_index)
		{
			RGMusicManager.GetInstance().PlayEffect(audio_clip);
			game_proccess.buff_index_list[game_proccess.buff_count] = buff_index[value] + 1;
			game_proccess.buff_count++;
			buff_list[buff_index[value]] = true;
			SaveBuffList();
			if (buff_index[value] == 15)
			{
				game_proccess.p_hp += 4;
			}
			can_click = false;
			if (focus_index == 0)
			{
				anim.SetTrigger("get_buff_1");
			}
			else if (focus_index == 1)
			{
				anim.SetTrigger("get_buff_2");
			}
			else
			{
				anim.SetTrigger("get_buff_3");
			}
			target.gameObject.SetActive(false);
			Invoke("StartLoad", 1f);
			GoogleAnalyticsV4.instance.LogEvent("Game", "select_buff", buff_tip_list[buff_index[value]], 1L);
		}
		else
		{
			focus_index = value;
			target.localPosition = new Vector3((value - 1) * 180, 50f, 0f);
			text_tip.text = ScriptLocalization.Get("Buff_info_" + string.Format("{0:D2}", buff_index[value]));
		}
	}

	private void StartLoad()
	{
		ui_loading.StartLoad();
	}

	private void GetBuffIndex()
	{
		LoadBuffList();
		for (int i = 0; i < buff_list.Length; i++)
		{
			if (!buff_list[i])
			{
				random_list.Add(i);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			int index = Random.Range(0, random_list.Count);
			buff_index[j] = random_list[index];
			random_list.RemoveAt(index);
		}
		buff1.sprite = buff_img_list[buff_index[0]];
		buff2.sprite = buff_img_list[buff_index[1]];
		buff3.sprite = buff_img_list[buff_index[2]];
	}

	private void LoadBuffList()
	{
		buff_list[0] = game_proccess.buff_master_gun;
		buff_list[1] = game_proccess.buff_master_laser;
		buff_list[2] = game_proccess.buff_master_shotgun;
		buff_list[3] = game_proccess.buff_master_sword;
		buff_list[4] = game_proccess.buff_absorbed;
		buff_list[5] = game_proccess.buff_armor;
		buff_list[6] = game_proccess.buff_immune_sting;
		buff_list[7] = game_proccess.buff_immune_gas;
		buff_list[8] = game_proccess.buff_immune_fire;
		buff_list[9] = game_proccess.buff_bargain;
		buff_list[10] = game_proccess.buff_vampire_hp;
		buff_list[11] = game_proccess.buff_digestive;
		buff_list[12] = game_proccess.buff_energy;
		buff_list[13] = game_proccess.buff_pick_far;
		buff_list[14] = game_proccess.buff_room_reward;
		buff_list[15] = game_proccess.buff_hp_max;
		buff_list[16] = game_proccess.buff_master_pet;
		buff_list[17] = game_proccess.buff_blast;
		buff_list[18] = game_proccess.buff_box_rate;
		buff_list[19] = game_proccess.buff_accurate;
	}

	private void SaveBuffList()
	{
		game_proccess.buff_master_gun = buff_list[0];
		game_proccess.buff_master_laser = buff_list[1];
		game_proccess.buff_master_shotgun = buff_list[2];
		game_proccess.buff_master_sword = buff_list[3];
		game_proccess.buff_absorbed = buff_list[4];
		game_proccess.buff_armor = buff_list[5];
		game_proccess.buff_immune_sting = buff_list[6];
		game_proccess.buff_immune_gas = buff_list[7];
		game_proccess.buff_immune_fire = buff_list[8];
		game_proccess.buff_bargain = buff_list[9];
		game_proccess.buff_vampire_hp = buff_list[10];
		game_proccess.buff_digestive = buff_list[11];
		game_proccess.buff_energy = buff_list[12];
		game_proccess.buff_pick_far = buff_list[13];
		game_proccess.buff_room_reward = buff_list[14];
		game_proccess.buff_hp_max = buff_list[15];
		game_proccess.buff_master_pet = buff_list[16];
		game_proccess.buff_blast = buff_list[17];
		game_proccess.buff_box_rate = buff_list[18];
		game_proccess.buff_accurate = buff_list[19];
	}

	private bool AddBuff()
	{
		if (RGGameProcess.GetInstance().buff_count < 5)
		{
			int this_index = RGGameProcess.GetInstance().this_index;
			if (this_index == 2 || this_index == 4 || this_index == 6 || this_index == 9 || this_index == 11)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
