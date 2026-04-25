using UnityEngine;
using UnityEngine.UI;

public class UISettingBar : MonoBehaviour
{
	private Animator anim;

	public bool awake;

	private Color light_color = new Color(0.6901961f, 31f / 51f, 41f / 85f);

	private Color back_color = new Color(0.34509805f, 0.3019608f, 0.24313726f);

	private Image icon_bgm;

	private Image icon_effect;

	private Image icon_axis;

	private Image icon_control;

	public Sprite control_mode1;

	public Sprite control_mode2;

	public AudioClip btn_clip;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		icon_bgm = base.transform.Find("btn_bgm/Image").GetComponent<Image>();
		icon_effect = base.transform.Find("btn_effect/Image").GetComponent<Image>();
		icon_axis = base.transform.Find("btn_axis/Image").GetComponent<Image>();
		icon_control = base.transform.Find("btn_control/Image").GetComponent<Image>();
	}

	private void Start()
	{
		if (RGMusicManager.GetInstance().open_bgm)
		{
			icon_bgm.color = light_color;
		}
		else
		{
			icon_bgm.color = back_color;
		}
		if (RGMusicManager.GetInstance().open_effect)
		{
			icon_effect.color = light_color;
		}
		else
		{
			icon_effect.color = back_color;
		}
		if (UICanvas.GetInstance().control_mode == 0)
		{
			icon_control.sprite = control_mode1;
		}
		else
		{
			icon_control.sprite = control_mode2;
		}
		if (UICanvas.GetInstance().axis_mode == 0)
		{
			icon_axis.color = light_color;
		}
		else
		{
			icon_axis.color = back_color;
		}
	}

	public void BtnBgmClick()
	{
		if (awake)
		{
			if (RGMusicManager.GetInstance().SwitchBgmOpen())
			{
				icon_bgm.color = light_color;
			}
			else
			{
				icon_bgm.color = back_color;
			}
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
		}
	}

	public void BtnEffectClick()
	{
		if (awake)
		{
			if (RGMusicManager.GetInstance().SwitchEffectOpen())
			{
				icon_effect.color = light_color;
			}
			else
			{
				icon_effect.color = back_color;
			}
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
		}
	}

	public void BtnControlClick()
	{
		if (awake)
		{
			if (UICanvas.GetInstance().SwitchControlMode() == 0)
			{
				icon_control.sprite = control_mode1;
				RGGameManager.GetInstance().ShowTempMessage("I_joy_mode1", 2f);
			}
			else
			{
				icon_control.sprite = control_mode2;
				RGGameManager.GetInstance().ShowTempMessage("I_joy_mode2", 2f);
			}
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
		}
	}

	public void BtnAxisClick()
	{
		if (awake)
		{
			if (UICanvas.GetInstance().SwitchAxisMode() == 0)
			{
				icon_axis.color = light_color;
				RGGameManager.GetInstance().ShowTempMessage("I_axis_mode1", 2f);
			}
			else
			{
				icon_axis.color = back_color;
				RGGameManager.GetInstance().ShowTempMessage("I_axis_mode2", 2f);
			}
			RGMusicManager.GetInstance().PlayEffect(btn_clip);
		}
	}

	public void BtnShareClick()
	{
		if (awake)
		{
			NativeShare.Init();
			NativeShare.ShareTexture(CaptureCamera());
		}
	}

	public void ShowBar(bool value1)
	{
		if (awake != value1)
		{
			anim.SetBool("show", value1);
			awake = value1;
		}
	}

	private Texture2D CaptureCamera()
	{
		Rect source = new Rect(0f, 0f, Screen.width, Screen.height);
		Camera.main.transform.Find("camera").gameObject.SetActive(true);
		Camera component = Camera.main.transform.Find("camera").GetComponent<Camera>();
		RenderTexture active = (component.targetTexture = new RenderTexture((int)source.width, (int)source.height, 0));
		component.Render();
		RenderTexture.active = active;
		Texture2D texture2D = new Texture2D((int)source.width, (int)source.height, TextureFormat.RGB24, false);
		texture2D.ReadPixels(source, 0, 0);
		texture2D.Apply();
		Camera.main.transform.Find("camera").gameObject.SetActive(false);
		return texture2D;
	}
}
