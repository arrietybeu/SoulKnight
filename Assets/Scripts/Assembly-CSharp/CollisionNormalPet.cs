using UnityEngine;

public class CollisionNormalPet : MonoBehaviour
{
	private RGPetController the_controller;

	private void Start()
	{
		the_controller = base.transform.parent.GetComponent<RGPetController>();
	}

	private void OnCollisionEnter2D(Collision2D col)
	{
		if (the_controller != null && !col.gameObject.tag.Equals("Pet"))
		{
			the_controller.TurnTo(col.contacts[0].normal);
		}
	}
}
