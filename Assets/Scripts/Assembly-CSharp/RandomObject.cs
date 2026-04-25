using UnityEngine;

public class RandomObject : MonoBehaviour
{
	public GameObject[] object_list;

	private void Start()
	{
		int num = Random.Range(0, object_list.Length);
		GameObject gameObject = Object.Instantiate(object_list[num]);
		gameObject.name = object_list[num].name;
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = new Vector3(20f, 20f, 0f);
	}
}
