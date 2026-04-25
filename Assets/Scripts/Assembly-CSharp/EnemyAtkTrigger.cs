using UnityEngine;

public class EnemyAtkTrigger : MonoBehaviour
{
	public int damage;

	public GameObject hit_object;

	[HideInInspector]
	public Vector2 direction;

	public GameObject source_object;

	private void OnTriggerEnter2D(Collider2D other)
	{
		bool flag = false;
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.gameObject.GetComponent<RGController>().GetForce(base.transform.TransformDirection(Vector2.right), damage * 3);
			other.gameObject.GetComponent<RGController>().GetHurt(damage, source_object);
			flag = true;
		}
		else if (other.gameObject.CompareTag("Pet"))
		{
			other.gameObject.GetComponent<RGPetController>().GetForce(base.transform.TransformDirection(Vector2.right), damage * 3);
			other.gameObject.GetComponent<RGPetController>().GetHurt(damage);
			flag = true;
		}
		else if (other.gameObject.CompareTag("Box"))
		{
			other.gameObject.GetComponent<RGBox>().Hit(damage, source_object);
			flag = true;
		}
		if (flag)
		{
			GameObject gameObject = Object.Instantiate(hit_object, base.transform.position, Quaternion.identity) as GameObject;
			gameObject.transform.parent = RGGameManager.GetInstance().temp_objects_parent;
		}
	}
}
