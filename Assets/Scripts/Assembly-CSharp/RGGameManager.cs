using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RGGameManager : MonoBehaviour
{
	public delegate void GameStateDelegate(int gamestate);

	private static RGGameManager instance;

	[HideInInspector]
	public Transform player;

	[HideInInspector]
	public RGController controller;

	[HideInInspector]
	public Transform temp_objects_parent;

	private Image img_hp;

	private Text text_hp;

	private Image img_armor;

	private Text text_armor;

	private Image img_energy;

	private Text text_energy;

	private Text text_coin;

	private Image weapon_icon;

	private Text weapon_consume;

	private Image skill_icon_mask;

	private Transform canvas_world;

	private Transform object_tap;

	[HideInInspector]
	public Transform temp_ui;

	private UIMap ui_map;

	private UIItemInfo ui_item_info;

	private UIMessageBar message_bar;

	public int game_state = 2;

	public Color[] object_level;

	public GameObject lock_target;

	public GameObject transfer_gate;

	public GameObject explode;

	public GameObject energy;

	public GameObject sword;

	public GameObject effect01;

	public GameObject effect02;

	public GameObject effect03;

	public GameObject effect04;

	public GameObject effect05;

	public GameObject effect06;

	public GameObject effect_reborn;

	public GameObject blast;

	public GameObject ui_switch;

	public GameObject text_info;

	public GameObject smoke;

	public GameObject[] coin;

	public event GameStateDelegate GSDelegate;

	public static RGGameManager GetInstance()
	{
		if (instance == null)
		{
			instance = (RGGameManager)Object.FindObjectOfType(typeof(RGGameManager));
		}
		return instance;
	}

	private void Awake()
	{
		SetupInstance();
	}

	private void SetupInstance()
	{
		temp_objects_parent = GameObject.Find("/temp_objects_parent").transform;
		img_hp = GameObject.Find("/Canvas/state_bar/hp_bar/img").GetComponent<Image>();
		text_hp = GameObject.Find("/Canvas/state_bar/hp_bar/Text").GetComponent<Text>();
		img_armor = GameObject.Find("/Canvas/state_bar/armor_bar/img").GetComponent<Image>();
		text_armor = GameObject.Find("/Canvas/state_bar/armor_bar/Text").GetComponent<Text>();
		img_energy = GameObject.Find("/Canvas/state_bar/energy_bar/img").GetComponent<Image>();
		text_energy = GameObject.Find("/Canvas/state_bar/energy_bar/Text").GetComponent<Text>();
		text_coin = GameObject.Find("/Canvas/info_bar/coin/Text").GetComponent<Text>();
		skill_icon_mask = GameObject.Find("/Canvas/control/btn_skill/img").GetComponent<Image>();
		weapon_icon = GameObject.Find("/Canvas/control/btn_weapon/img").GetComponent<Image>();
		weapon_consume = GameObject.Find("/Canvas/control/btn_weapon/Text").GetComponent<Text>();
		message_bar = GameObject.Find("/Canvas/message_bar").GetComponent<UIMessageBar>();
		canvas_world = GameObject.Find("/Canvas_world").transform;
		ui_map = GameObject.Find("/Canvas/map_info").GetComponent<UIMap>();
		ui_item_info = GameObject.Find("/Canvas/item_info").GetComponent<UIItemInfo>();
		object_tap = GameObject.Find("/Canvas_world/object_tap").transform;
		temp_ui = GameObject.Find("/Canvas/temp_ui").transform;
		GameObject gameObject = Object.Instantiate(Resources.Load("map_manager/" + RGGameProcess.GetInstance().GetManagerName())) as GameObject;
		gameObject.name = "map_manager";
		if (RGGameProcess.GetInstance().this_index > 0 || RGGameProcess.GetInstance().this_index == -1)
		{
			Invoke("CreatePlayer", 1f);
			Invoke("CreatePet", 1.4f);
		}
	}

	public void CreatePlayer()
	{
		string text = "Player/c";
		if (RGGameProcess.GetInstance().player_index < 10)
		{
			text += "0";
		}
		text += RGGameProcess.GetInstance().player_index;
		GameObject gameObject = Object.Instantiate(Resources.Load(text), new Vector3(102f, 102f, 0f), Quaternion.identity) as GameObject;
		gameObject.name = "player";
		player = gameObject.transform;
		controller = player.GetComponent<RGController>();
		GameObject gameObject2 = Object.Instantiate(effect04, gameObject.transform.position, Quaternion.identity) as GameObject;
		gameObject2.transform.localScale = new Vector3(2f, 3f, 1f);
		UICanvas.GetInstance().ShowControlUIEnd();
		RGMusicManager.GetInstance().PlayEffect(7);
	}

	public void CreatePet()
	{
		string path = "Pet/pet";
		GameObject gameObject = Object.Instantiate(Resources.Load(path), new Vector3(100f, 102f, 0f), Quaternion.identity) as GameObject;
		gameObject.name = "pet";
		gameObject.GetComponent<RGPetController>().master_tf = GameObject.Find("/player").transform;
		Object.Instantiate(effect04, gameObject.transform.position, Quaternion.identity);
		if (RGGameProcess.GetInstance().mercenary != "null")
		{
			string path2 = "Pet/" + RGGameProcess.GetInstance().mercenary;
			GameObject gameObject2 = Object.Instantiate(Resources.Load(path2), new Vector3(104f, 102f, 0f), Quaternion.identity) as GameObject;
			gameObject2.name = RGGameProcess.GetInstance().mercenary;
			gameObject2.GetComponent<RGPetController>().awake = true;
			gameObject2.GetComponent<RGPetController>().master_tf = GameObject.Find("/player").transform;
			Object.Destroy(gameObject2.transform.Find("talk").gameObject);
			Object.Instantiate(effect04, gameObject2.transform.position, Quaternion.identity);
		}
		if (RGGameProcess.GetInstance().statue_index != 0)
		{
			GameObject gameObject3 = Object.Instantiate(Resources.Load("Effect/buff_statue_" + RGGameProcess.GetInstance().statue_index)) as GameObject;
			gameObject3.name = "buff_statue";
			gameObject3.transform.SetParent(GameObject.Find("/player").transform, false);
		}
		RGMusicManager.GetInstance().PlayEffect(7);
	}

	private void ReadyGame()
	{
	}

	private void StartGame()
	{
	}

	private void GameTimeOut()
	{
	}

	private void FinishGame()
	{
	}

	public void UpdateHpBar(int value1, int value2)
	{
		img_hp.rectTransform.sizeDelta = new Vector2(180f * (float)value1 / (float)value2, 25f);
		text_hp.text = string.Empty + value1 + "/" + value2;
	}

	public void UpdateHpBar()
	{
		img_hp.rectTransform.sizeDelta = new Vector2(180f * (float)controller.role_attribute.hp / (float)controller.role_attribute.max_hp, 25f);
		text_hp.text = string.Empty + controller.role_attribute.hp + "/" + controller.role_attribute.max_hp;
	}

	public void UpdateArmorBar(int value1, int value2)
	{
		img_armor.rectTransform.sizeDelta = new Vector2(180f * (float)value1 / (float)value2, 25f);
		text_armor.text = string.Empty + value1 + "/" + value2;
	}

	public void UpdateEnergyBar(int value1, int value2)
	{
		img_energy.rectTransform.sizeDelta = new Vector2(180f * (float)value1 / (float)value2, 25f);
		text_energy.text = string.Empty + value1 + "/" + value2;
	}

	public void UpdateEnergyBar()
	{
		img_energy.rectTransform.sizeDelta = new Vector2(180f * (float)controller.role_attribute.energy / (float)controller.role_attribute.max_energy, 25f);
		text_energy.text = string.Empty + controller.role_attribute.energy + "/" + controller.role_attribute.max_energy;
	}

	public void UpdateCoin()
	{
		text_coin.text = string.Empty + RGGameProcess.GetInstance().coin_value;
	}

	public void UpdateSkillMask(float value1, float value2)
	{
		skill_icon_mask.fillAmount = value1 / value2;
		if (value1 / value2 == 1f)
		{
			skill_icon_mask.color = new Color(0.28627452f, 0.8509804f, 1f);
		}
		else if (skill_icon_mask.color != Color.white)
		{
			skill_icon_mask.color = Color.white;
		}
	}

	public void ChangeWeaponIcon(Sprite icon, int consume)
	{
		weapon_icon.sprite = icon;
		weapon_consume.text = string.Empty + consume;
		weapon_icon.SetNativeSize();
	}

	public void UpdateMap()
	{
		ui_map.UpdateMap();
	}

	public void ShowTempUI()
	{
		controller.PausePlayer();
		UICanvas.GetInstance().anim.SetBool("show_temp_ui", true);
		UICanvas.GetInstance().anim.SetBool("show", false);
	}

	public void HideTempUI()
	{
		controller.awake = true;
		UICanvas.GetInstance().anim.SetBool("show_temp_ui", false);
		UICanvas.GetInstance().anim.SetBool("show", true);
		Invoke("DestroyTempUI", 0.5f);
	}

	private void DestroyTempUI()
	{
		if (temp_ui.childCount != 0)
		{
			Object.Destroy(temp_ui.GetChild(0).gameObject);
		}
	}

	public void ShowItemInfo(int[] value1, string[] value2)
	{
		ui_item_info.SetItemInfo(value1, value2);
		UICanvas.GetInstance().anim.SetBool("show_item_info", true);
	}

	public void HideItemInfo()
	{
		UICanvas.GetInstance().anim.SetBool("show_item_info", false);
	}

	public void ShowTempMessage(string value, float e_time)
	{
		if (GameObject.Find("/Canvas/temp_message") == null)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("UI/temp_message")) as GameObject;
			gameObject.transform.SetParent(UICanvas.GetInstance().transform, false);
			gameObject.name = "temp_message";
			gameObject.GetComponent<UITempMessage>().SetMessage(value, e_time);
		}
		else
		{
			GameObject.Find("/Canvas/temp_message").GetComponent<UITempMessage>().SetMessage(value, e_time);
		}
	}

	public void EndTempMessage()
	{
		if (GameObject.Find("/Canvas/temp_message") != null)
		{
			GameObject.Find("/Canvas/temp_message").GetComponent<UITempMessage>().EndMessage();
		}
	}

	public void ShowMessage(string message, float time)
	{
		message_bar.ShowMessage(message, time);
	}

	public void ShowSignpost()
	{
		message_bar.ShowSignpost();
	}

	public void ShowTextHurt(Transform value1, int value2, float value3, string value4)
	{
		if (GameObject.Find("/Canvas_world/hurt_" + value4) == null)
		{
			GameObject gameObject = Object.Instantiate(text_info, value1.position, Quaternion.identity) as GameObject;
			gameObject.transform.SetParent(canvas_world, false);
			gameObject.GetComponent<UITextInfo>().ShowTextHurt(value1, value2, value3);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.name = "hurt_" + value4;
		}
		else
		{
			GameObject.Find("/Canvas_world/hurt_" + value4).GetComponent<UITextInfo>().AddHurtValue(value2);
		}
	}

	public void ShowTextEnergy(Vector3 value1, int value2, float value3, string value4)
	{
		if (GameObject.Find("/Canvas_world/energy_" + value4) == null)
		{
			value1.y += value3;
			GameObject gameObject = Object.Instantiate(text_info, value1, Quaternion.identity) as GameObject;
			gameObject.transform.SetParent(canvas_world, false);
			gameObject.GetComponent<UITextInfo>().ShowTextEnergy(value2);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.name = "energy_" + value4;
		}
		else
		{
			GameObject.Find("/Canvas_world/energy_" + value4).GetComponent<UITextInfo>().AddValue(value2, string.Empty, 0.3f);
		}
	}

	public void ShowTextCoin(Vector3 value1, int value2, float value3, string value4)
	{
		if (GameObject.Find("/Canvas_world/coin_" + value4) == null)
		{
			value1.y += value3;
			GameObject gameObject = Object.Instantiate(text_info, value1, Quaternion.identity) as GameObject;
			gameObject.transform.SetParent(canvas_world, false);
			gameObject.GetComponent<UITextInfo>().ShowTextCoin(value2);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.name = "coin_" + value4;
		}
		else
		{
			GameObject.Find("/Canvas_world/coin_" + value4).GetComponent<UITextInfo>().AddValue(value2, "G", 0.3f);
		}
	}

	public void ShowTextHp(Vector3 value1, int value2, float value3, string value4)
	{
		if (GameObject.Find("/Canvas_world/hp_" + value4) == null)
		{
			value1.y += value3;
			GameObject gameObject = Object.Instantiate(text_info, value1, Quaternion.identity) as GameObject;
			gameObject.transform.SetParent(canvas_world, false);
			gameObject.GetComponent<UITextInfo>().ShowTextHp(value2);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.name = "hp_" + value4;
		}
		else
		{
			GameObject.Find("/Canvas_world/hp_" + value4).GetComponent<UITextInfo>().AddValue(value2, string.Empty, 0.3f);
		}
	}

	public void ShowTextInfo(Vector3 value1, string value2, float value3, float value4)
	{
		value1.y += value3;
		GameObject gameObject = Object.Instantiate(text_info, value1, Quaternion.identity) as GameObject;
		gameObject.transform.SetParent(canvas_world, false);
		gameObject.GetComponent<UITextInfo>().ShowTextInfo(value2, value4);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void ShowTextTalk(Transform value1, string value2, float value3, float value4)
	{
		if (GameObject.Find("/Canvas_world/talk_" + value1.name) == null)
		{
			GameObject gameObject = Object.Instantiate(text_info, value1.position + new Vector3(0f, value3, 0f), Quaternion.identity) as GameObject;
			gameObject.transform.SetParent(canvas_world, false);
			gameObject.GetComponent<UITextInfo>().ShowTalk(value1, value2, value3, value4);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.name = "talk_" + value1.name;
		}
		else
		{
			GameObject.Find("/Canvas_world/talk_" + value1.name).GetComponent<UITextInfo>().ChangeTalk(value2, value4);
		}
	}

	public void ShowTextTalk(Transform value1, string value2, float value3, float value4, int value5)
	{
		if (GameObject.Find("/Canvas_world/talk_" + value1.name) == null)
		{
			GameObject gameObject = Object.Instantiate(text_info, value1.position + new Vector3(0f, value3, 0f), Quaternion.identity) as GameObject;
			gameObject.transform.SetParent(canvas_world, false);
			gameObject.GetComponent<UITextInfo>().ShowTalk(value1, value2, value3, value4, object_level[value5]);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.name = "talk_" + value1.name;
		}
		else
		{
			GameObject.Find("/Canvas_world/talk_" + value1.name).GetComponent<UITextInfo>().ChangeTalk(value2, value4, object_level[value5]);
		}
	}

	public void ShowTextTalk(string value2, float value3, float value4, int value5)
	{
		if (GameObject.Find("/Canvas_world/talk_" + player.name) == null)
		{
			GameObject gameObject = Object.Instantiate(text_info);
			gameObject.transform.SetParent(canvas_world);
			gameObject.GetComponent<UITextInfo>().ShowTalk(player, value2, value3, value4, object_level[value5]);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.name = "talk_" + player.name;
		}
		else
		{
			GameObject.Find("/Canvas_world/talk_" + player.name).GetComponent<UITextInfo>().ChangeTalk(value2, value4, object_level[value5]);
		}
	}

	public void ShowObjectInfo(Vector3 value1, string value2)
	{
		object_tap.position = value1;
		object_tap.Find("Text").GetComponent<Text>().color = object_level[0];
		object_tap.Find("Text").GetComponent<Text>().text = value2;
		object_tap.GetComponent<Animator>().SetBool("show", true);
	}

	public void ShowObjectInfo(Vector3 value1, string value2, int value3)
	{
		object_tap.position = value1;
		object_tap.Find("Text").GetComponent<Text>().color = object_level[value3];
		object_tap.Find("Text").GetComponent<Text>().text = value2;
		object_tap.GetComponent<Animator>().SetBool("show", true);
	}

	public void HideObjectInfo()
	{
		object_tap.Find("Text").GetComponent<Text>().text = string.Empty;
		object_tap.GetComponent<Animator>().SetBool("show", false);
	}

	public void SwitchWeapon()
	{
		controller.SwitchWeapon();
	}

	public void UseSkill()
	{
		controller.RoleSkill();
	}

	public void ShowUIWinowShop(RGUIWindow value)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("UI/window_shop")) as GameObject;
		gameObject.transform.SetParent(UICanvas.GetInstance().transform, false);
		gameObject.GetComponent<UIWinodwShop>().ShowWindow(value);
	}

	public void ShowUIWinowObject(Sprite object_img, string object_name)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("UI/window_show_object")) as GameObject;
		gameObject.transform.SetParent(UICanvas.GetInstance().transform, false);
		gameObject.GetComponent<UIWinodwShowObject>().SetUpWindow(object_img, object_name);
	}

	public void CavansShutter()
	{
		UICanvas.GetInstance().anim.SetTrigger("shutter");
	}

	public void OnGameStateChange(int state)
	{
		game_state = state;
		if (this.GSDelegate != null)
		{
			this.GSDelegate(game_state);
		}
		if (game_state != 1 && game_state != 2 && game_state != 3 && game_state != 4)
		{
		}
	}

	public void ShowUIWinodReBorn()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("UI/window_reborn")) as GameObject;
		gameObject.transform.SetParent(UICanvas.GetInstance().transform, false);
		gameObject.GetComponent<UIWindowReborn>().ShowWindow();
	}

	public void BtnRetryClick()
	{
		RGGameProcess.GetInstance().ReSetInfo();
		SceneManager.LoadScene("Title");
	}
}
