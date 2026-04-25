using UnityEngine;

public class RGAim : MonoBehaviour
{
	private Vector2 direction;

	public AudioClip audio_clip;

	private void Start()
	{
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
	}

	private void Update()
	{
		RaycastHit2D raycastHit2D = Physics2D.Raycast(base.transform.position, base.transform.TransformDirection(Vector2.right), 50f, (1 << LayerMask.NameToLayer("Wall")) | (1 << LayerMask.NameToLayer("Door")));
		if (raycastHit2D.collider != null)
		{
			float x = Vector2.Distance(raycastHit2D.point, base.transform.position);
			base.transform.localScale = new Vector3(x, 0.05f, 1f);
		}
		else
		{
			base.transform.localScale = new Vector3(30f, 0.05f, 1f);
		}
	}
}
