using I2.Loc;
using UnityEngine;

public class RGTransferGate : MonoBehaviour, ItemInterface
{
	public AudioClip audio_clip;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 2.7f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_transfer_gate"), 0);
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (!other.gameObject.CompareTag("Body_P"))
		{
			return;
		}
		RGController ctrl = other.GetComponent<RGController>();
		if (ctrl != null)
		{
			ctrl.SetItemtf(null);
		}
		RGGameManager mgr = RGGameManager.GetInstance();
		if (mgr != null)
		{
			mgr.HideObjectInfo();
		}
	}

	public void ItemTrigger(RGController controller)
	{
		RGGameProcess.GetInstance().SetUpPlayerInfo();
		RGGameProcess.GetInstance().NextScene();
		RGMusicManager.GetInstance().StopBgm();
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		controller.SetItemtf(null);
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
