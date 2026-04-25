using UnityEngine;

public class ReloadClip : MonoBehaviour
{
	public Transform player_tf;

	private bool reloading;

	private Animator anim;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
	}

	public void PlayReloadAnim(float time)
	{
		if (!reloading)
		{
			anim.speed = 1f / time;
			anim.SetTrigger("play");
			reloading = true;
		}
	}

	public void EndReload()
	{
		anim.SetTrigger("hide");
	}

	private void Update()
	{
		base.transform.position = player_tf.position;
	}

	public void FlnishReload()
	{
		reloading = false;
	}
}
