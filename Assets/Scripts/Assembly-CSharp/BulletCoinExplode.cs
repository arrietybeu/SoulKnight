using UnityEngine;

public class BulletCoinExplode : MonoBehaviour, OffensiveInterface
{
	private GameObject source_object;

	public void SetSourceObject(GameObject value)
	{
		source_object = value;
		base.transform.GetComponent<Animator>().SetTrigger("play");
		RaycastHit2D[] array = Physics2D.CircleCastAll(base.transform.position, 6f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
		for (int i = 0; i < array.Length; i++)
		{
			array[i].transform.GetComponent<RGEController>().GetHurt(1, source_object);
			if (Random.Range(0, 100) > 50)
			{
				GameObject gameObject = Object.Instantiate(RGGameManager.GetInstance().coin[2]);
				gameObject.transform.position = array[i].transform.position;
				float x = Random.Range(-1f, 1f);
				float y = Random.Range(-1f, 1f);
				int num = Random.Range(5, 15);
				gameObject.GetComponent<RGCoin>().GetForce(new Vector2(x, y), num);
			}
		}
		Object.Destroy(base.gameObject, 1f);
	}
}
