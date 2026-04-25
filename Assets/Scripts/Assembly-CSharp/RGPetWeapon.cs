using UnityEngine;

public class RGPetWeapon : MonoBehaviour
{
	public AudioClip audio_clip;

	public bool activate = true;

	public int atk = 1;

	public float repel = 3f;

	public GameObject bullet;

	public float bullet_speed = 24f;

	protected Transform gun_point;

	public int deviation = 5;

	public bool can_through;

	public bool need_lock = true;

	[HideInInspector]
	public int facing = 1;

	protected Animator anim;

	protected RGPetController controller;

	public bool fx_play_alone;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		controller = base.transform.parent.parent.parent.GetComponent<RGPetController>();
	}

	public virtual void SetAttack(bool value1)
	{
		if (activate || !value1)
		{
			anim.SetBool("atk_b", value1);
			if (value1 && !fx_play_alone)
			{
				RGMusicManager.GetInstance().PlayEffect(audio_clip);
			}
		}
	}

	public virtual void SetAttackTrigger()
	{
		if (activate)
		{
			anim.SetTrigger("atk_t");
			if (!fx_play_alone)
			{
				RGMusicManager.GetInstance().PlayEffect(audio_clip);
			}
		}
	}
}
