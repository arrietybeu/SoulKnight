using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class ObjectTV : MonoBehaviour, ItemInterface, UIBtnInterface
{
	private Text text_gems;

	public AudioClip award_clip;

	public Sprite gems_icon;

	private void Awake()
	{
		text_gems = GameObject.Find("/Canvas/text_gems/Text").GetComponent<Text>();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 5f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_tv"));
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(null);
			RGGameManager.GetInstance().HideObjectInfo();
		}
	}

	public void ItemTrigger(RGController controller)
	{
		if (Singleton<SDKManager>.Inst.isRewardVideoReady)
		{
			GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().ui_switch);
			gameObject.transform.SetParent(RGGameManager.GetInstance().temp_ui);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
			gameObject.GetComponent<UISwitch>().SetQuestionText(this, ScriptLocalization.Get("Object_tv") + "?");
			RGGameManager.GetInstance().ShowTempUI();
			RGGameManager.GetInstance().HideObjectInfo();
			controller.SetItemtf(null);
		}
	}

	public int GetItemValue()
	{
		return 0;
	}

	public string GetItemName()
	{
		return "name";
	}

	public int GetItemLevel()
	{
		return 0;
	}

	public void BtnClick1()
	{
		if (Singleton<SDKManager>.Inst.isRewardVideoReady)
		{
			Singleton<SDKManager>.Inst.SetVideoCompleteListener(OnAdRewardSuccess);
			Singleton<SDKManager>.Inst.ShowRewardVideo();
		}
		RGGameManager.GetInstance().HideTempUI();
	}

	public void BtnClick2()
	{
		RGGameManager.GetInstance().HideTempUI();
	}

	private void OnAdRewardSuccess(bool value)
	{
		if (value)
		{
			RGSaveManager.GetInstance().AddGem(200);
			text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
			RGGameManager.GetInstance().ShowUIWinowObject(gems_icon, "200G");
			RGMusicManager.GetInstance().PlayEffect(award_clip);
			RGGameManager.GetInstance().HideTempUI();
		}
	}
}
