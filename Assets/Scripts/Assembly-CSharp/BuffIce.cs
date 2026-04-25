using UnityEngine;

public class BuffIce : RGBuff, OffensiveInterface
{
	public Sprite ice_end;

	public AudioClip audio_clip;

	private GameObject source_object;

	private void Start()
	{
		if (is_enemy)
		{
			base.transform.localScale = base.transform.parent.Find("shadow_lock").localScale;
			base.transform.parent.GetComponent<RGEController>().Dizzy(buff_time * base.transform.parent.GetComponent<RGEController>().buff_immune);
			Invoke("BuffEnd", buff_time * base.transform.parent.GetComponent<RGEController>().buff_immune);
		}
		else
		{
			base.transform.localScale = base.transform.parent.Find("shadow_lock").localScale;
			base.transform.parent.GetComponent<RGController>().Dizzy(buff_time / 2f);
			Invoke("BuffEnd", buff_time / 2f);
		}
	}

	public void SetSourceObject(GameObject value)
	{
		source_object = value;
	}

	public void BuffEnd()
	{
		CancelInvoke("BuffEnd");
		base.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		base.transform.GetComponent<SpriteRenderer>().sprite = ice_end;
		base.transform.GetComponent<SpriteRenderer>().sortingLayerName = "Character";
		Invoke("Disappear", 2f);
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
		Object.Destroy(base.gameObject, 3.5f);
	}

	private void Disappear()
	{
		base.transform.GetComponent<Animator>().SetTrigger("trigger");
	}
}
