using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class ObjectPostman : MonoBehaviour, ItemInterface
{
	private int state;

	public AudioClip award_clip;

	public Sprite gems_icon;

	private Text text_gems;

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
			position.y += 2f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_postman"), 0);
			state = 0;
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
		if (state == 0)
		{
			Vector3 position = base.transform.position;
			position.y += 2f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_postman_talk"), 0);
			state++;
			return;
		}
		base.transform.Find("package").gameObject.SetActive(false);
		RGSaveManager.GetInstance().AddGem(500);
		text_gems.text = string.Empty + RGSaveManager.GetInstance().gems;
		RGGameManager.GetInstance().ShowUIWinowObject(gems_icon, ScriptLocalization.Get("I_get_daily_reward") + " 500G");
		RGMusicManager.GetInstance().PlayEffect(award_clip);
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		RGGameManager.GetInstance().HideTempUI();
		RGGameManager.GetInstance().HideObjectInfo();
		PlayerPrefs.SetInt("show_post_man", 0);
		controller.SetItemtf(null);
		Invoke("PostmanGone", 4f);
	}

	private void PostmanGone()
	{
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		base.transform.GetComponent<SpriteRenderer>().enabled = false;
		RGGameManager.GetInstance().ShowTextTalk(base.transform, ScriptLocalization.Get("Object_postman_gone"), 2f, 2f);
		GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().effect05, base.transform.position, Quaternion.identity) as GameObject;
		Object.Destroy(base.gameObject, 2.5f);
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
}
