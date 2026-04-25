using UnityEngine;
using UnityEngine.UI;

public class BossInfo : MonoBehaviour
{
	private Animator anim;

	private Animator hp_anim;

	private Image img;

	private Image bg;

	private Text boss_name;

	private Image boss_hp;

	private AudioClip audio_clip;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		hp_anim = base.transform.Find("boss_hp").GetComponent<Animator>();
		img = base.transform.Find("Image").GetComponent<Image>();
		bg = base.transform.Find("bg").GetComponent<Image>();
		boss_name = base.transform.Find("Text1").GetComponent<Text>();
		boss_hp = base.transform.Find("boss_hp/hp").GetComponent<Image>();
	}

	public void ShowBossInfo()
	{
		Time.timeScale = 0f;
		anim.SetTrigger("play");
		RGMusicManager.GetInstance().PlayBGM(audio_clip);
	}

	public void EndAnim()
	{
		Time.timeScale = 1f;
		RGGameManager.GetInstance().OnGameStateChange(1);
		hp_anim.SetBool("show", true);
	}

	public void SetUpBossInfo(Sprite value1, string value2, Color value3, AudioClip value4)
	{
		img.sprite = value1;
		boss_name.text = value2;
		bg.color = value3;
		audio_clip = value4;
	}

	public void UpDateBossHp(int value1, int value2)
	{
		boss_hp.rectTransform.sizeDelta = new Vector2(400f * (float)value1 / (float)value2, 25f);
	}

	public void HideHpBar()
	{
		hp_anim.SetBool("show", false);
	}
}
