using UnityEngine;

public class CollisionNormal : MonoBehaviour
{
	private RGEController the_controller;

	private void Start()
	{
		the_controller = base.transform.parent.GetComponent<RGEController>();
	}

	private void Update()
	{
	}

	private void OnCollisionEnter2D(Collision2D col)
	{
		if (the_controller != null && !col.gameObject.tag.Equals("Pet"))
		{
			the_controller.TurnTo(col.contacts[0].normal);
		}
	}
}
