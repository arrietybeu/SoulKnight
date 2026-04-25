using UnityEngine;

public class BuffStatue : MonoBehaviour
{
	public float cd = 5f;

	public AudioClip audio_clip;

	protected float this_time;

	protected SpriteRenderer buff_img;

	public virtual void UseSkill()
	{
	}
}
