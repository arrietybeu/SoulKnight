using UnityEngine;

public class RGAutoDestory : MonoBehaviour
{
	public float d_time = 1f;

	private void Start()
	{
		Invoke("DoDestory", d_time);
	}

	private void DoDestory()
	{
		Object.Destroy(base.gameObject);
	}
}
