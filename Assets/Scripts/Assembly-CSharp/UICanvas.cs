using UnityEngine;
using UnityEngine.UI;

public class UICanvas : MonoBehaviour
{
	private RGJoyBtn joy_btn;

	private RGJoyStick joy_stick;

	private RGJoyControl joy_control;

	private UISettingBar ui_setting_bar;

	private UIWindowPause ui_window_pause;

	private Animator anim_gem;

	private UIBtnRec btn_rec;

	private Text text_gems;

	[HideInInspector]
	public Animator anim;

	[HideInInspector]
	public int control_mode;

	[HideInInspector]
	public int axis_mode;

	private static UICanvas instance;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		anim_gem = GameObject.Find("/Canvas/text_gems").GetComponent<Animator>();
		text_gems = GameObject.Find("Canvas/text_gems/Text").GetComponent<Text>();
		joy_btn = base.transform.Find("control/btn_atk").GetComponent<RGJoyBtn>();
		joy_stick = base.transform.Find("control/joystick/btn").GetComponent<RGJoyStick>();
		joy_control = base.transform.GetComponent<RGJoyControl>();
		ui_setting_bar = base.transform.Find("setting_bar").GetComponent<UISettingBar>();
		ui_window_pause = base.transform.Find("window_pause").GetComponent<UIWindowPause>();
		btn_rec = base.transform.Find("btn_rec").GetComponent<UIBtnRec>();
		control_mode = PlayerPrefs.GetInt("control_mode", 0);
		axis_mode = PlayerPrefs.GetInt("axis_mode", 0);
	}

	private void Start()
	{
		joy_stick.SwitchControl(control_mode);
		joy_stick.SwitchAxis(axis_mode);
		base.transform.GetComponent<RectMask2D>().enabled = true;
	}

	public static UICanvas GetInstance()
	{
		if (instance == null)
		{
			instance = (UICanvas)Object.FindObjectOfType(typeof(UICanvas));
		}
		return instance;
	}

	public void ShowControlUIEnd()
	{
		anim.SetBool("show", true);
		joy_stick.SetupControl();
		joy_btn.SetupControl();
		joy_control.SetupControl();
	}

	public void ShowUISettingBar(bool value1)
	{
		ui_setting_bar.ShowBar(value1);
	}

	public int SwitchControlMode()
	{
		if (control_mode == 0)
		{
			control_mode = 1;
		}
		else
		{
			control_mode = 0;
		}
		joy_stick.SwitchControl(control_mode);
		PlayerPrefs.SetInt("control_mode", control_mode);
		return control_mode;
	}

	public int SwitchAxisMode()
	{
		if (axis_mode == 0)
		{
			axis_mode = 1;
		}
		else
		{
			axis_mode = 0;
		}
		joy_stick.SwitchAxis(axis_mode);
		PlayerPrefs.SetInt("axis_mode", axis_mode);
		return axis_mode;
	}

	public void ShowWindowPause()
	{
		ui_window_pause.ShowWindow();
		btn_rec.ShowBtn();
	}

	public void HideWindowPause()
	{
		ui_window_pause.BtnContinueClick();
	}

	public void HideBtnRec()
	{
		btn_rec.HideBtn();
	}

	public void SetWindowPausePlayer()
	{
		ui_window_pause.SetPlayerImg();
	}

	public void ShowGem()
	{
		anim_gem.SetBool("show", true);
	}

	public void HideGem()
	{
		anim_gem.SetBool("show", false);
	}

	public void UpdateGemText()
	{
		text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
	}
}
