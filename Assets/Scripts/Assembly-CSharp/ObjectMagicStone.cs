using I2.Loc;
using UnityEngine;

public class ObjectMagicStone : MonoBehaviour, ItemInterface
{
	private bool can_trigger = true;

	public AudioClip audio_clip;

	public AudioClip flash_clip;

	private Transform magic_stone;

	private Animator light1;

	private Animator light2;

	private Animator light3;

	private Animator light4;

	private void Awake()
	{
		magic_stone = base.transform.Find("magic_stone");
		light1 = base.transform.Find("magic_stone/line1").GetComponent<Animator>();
		light2 = base.transform.Find("magic_stone/line2").GetComponent<Animator>();
		light3 = base.transform.Find("magic_stone/line3").GetComponent<Animator>();
		light4 = base.transform.Find("magic_stone/line4").GetComponent<Animator>();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 4f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_magic_stone"));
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
		if (can_trigger)
		{
			PlayerPrefs.SetString("has_save_date", "false");
			RGGameManager.GetInstance().controller.PausePlayer();
			RGMusicManager.GetInstance().PlayBGM(audio_clip);
			Invoke("PlayFlash", 5f);
			Invoke("StateMents", 7.5f);
			can_trigger = false;
		}
		magic_stone.gameObject.SetActive(true);
		Invoke("Light1Play", 0.5f);
		Invoke("Light2Play", 0.75f);
		Invoke("Light3Play", 1f);
		Invoke("Light4Play", 1.25f);
		controller.SetItemtf(null);
	}

	private void PlayFlash()
	{
		RGMusicManager.GetInstance().StopBgm();
		RGMusicManager.GetInstance().PlayEffect(flash_clip);
		UICanvas.GetInstance().anim.SetTrigger("shutter");
	}

	private void StateMents()
	{
		RGGameProcess.GetInstance().StateMents();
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

	private void Light1Play()
	{
		light1.SetBool("play", true);
	}

	private void Light2Play()
	{
		light2.SetBool("play", true);
	}

	private void Light3Play()
	{
		light3.SetBool("play", true);
	}

	private void Light4Play()
	{
		light4.SetBool("play", true);
	}
}
