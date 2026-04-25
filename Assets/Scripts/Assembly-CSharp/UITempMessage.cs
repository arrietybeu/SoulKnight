using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class UITempMessage : MonoBehaviour
{
	public void SetMessage(string value, float e_time)
	{
		RGMusicManager.GetInstance().PlayEffect(10);
		base.transform.Find("temp_message").GetComponent<Text>().text = ScriptLocalization.Get(value);
		if (e_time > 0f)
		{
			CancelInvoke("EndMessage");
			Invoke("EndMessage", e_time);
		}
	}

	public void EndMessage()
	{
		base.transform.GetComponent<Animator>().SetBool("show", false);
		base.gameObject.name = "Destorying_temp_message";
		Object.Destroy(base.gameObject, 1f);
	}
}
