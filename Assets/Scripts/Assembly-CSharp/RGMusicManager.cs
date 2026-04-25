using UnityEngine;

public class RGMusicManager : MonoBehaviour
{
	private AudioSource bgm;

	private AudioSource effect;

	[HideInInspector]
	public bool open_effect = true;

	[HideInInspector]
	public bool open_bgm = true;

	public AudioClip[] effect_list;

	private static RGMusicManager instance;

	private void Awake()
	{
		bgm = base.transform.Find("bgm").GetComponent<AudioSource>();
		effect = base.transform.Find("effect").GetComponent<AudioSource>();
		open_bgm = bool.Parse(PlayerPrefs.GetString("open_bgm", "true"));
		open_effect = bool.Parse(PlayerPrefs.GetString("open_effect", "true"));
		bgm.volume = 0.06f * (float)PlayerPrefs.GetInt("bgm_Volume", 10);
		effect.volume = 0.1f * (float)PlayerPrefs.GetInt("effect_Volume", 10);
		GetInstance();
	}

	public static RGMusicManager GetInstance()
	{
		if (instance == null)
		{
			instance = (RGMusicManager)Object.FindObjectOfType(typeof(RGMusicManager));
			Object.DontDestroyOnLoad(instance);
		}
		return instance;
	}

	public void PlayBGM(AudioClip the_audio)
	{
		bgm.clip = the_audio;
		if (open_bgm)
		{
			bgm.Play();
		}
	}

	public void PlayEffect(AudioClip the_audio)
	{
		if (open_effect)
		{
			effect.PlayOneShot(the_audio);
		}
	}

	public void PlayEffect(int index)
	{
		if (open_effect)
		{
			effect.PlayOneShot(effect_list[index]);
		}
	}

	public void SetVolume(int volume_value, bool isbgm)
	{
		if (isbgm)
		{
			bgm.volume = 0.05f * (float)volume_value;
		}
		else
		{
			effect.volume = 0.1f * (float)volume_value;
		}
	}

	public void StopBgm()
	{
		bgm.Stop();
	}

	public bool SwitchBgmOpen()
	{
		open_bgm = !open_bgm;
		PlayerPrefs.SetString("open_bgm", open_bgm.ToString());
		if (open_bgm)
		{
			bgm.Play();
		}
		else
		{
			bgm.Pause();
		}
		return open_bgm;
	}

	public bool SwitchEffectOpen()
	{
		open_effect = !open_effect;
		PlayerPrefs.SetString("open_effect", open_effect.ToString());
		return open_effect;
	}
}
