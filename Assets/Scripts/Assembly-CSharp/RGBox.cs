using UnityEngine;

public class RGBox : MonoBehaviour
{
	public int hp = 3;

	public GameObject explode;

	private GameObject source_object;

	public virtual void Hit(int damage, GameObject source_object)
	{
		hp -= damage;
		if (hp <= 0)
		{
			GameObject gameObject = Object.Instantiate(explode);
			gameObject.transform.position = base.transform.position;
			gameObject.transform.localScale = base.transform.localScale;
			int num = Random.Range(0, 100);
			RGMusicManager.GetInstance().PlayEffect(0);
			int num2 = 10;
			if (RGGameProcess.GetInstance().buff_box_rate)
			{
				num2 = 20;
			}
			if (num < num2)
			{
				CreateItem();
			}
			Object.Destroy(base.gameObject);
		}
	}

	private void CreateItem()
	{
		if (RGGameProcess.GetInstance().buff_box_rate)
		{
			if (Random.Range(0, 100) < 12)
			{
				GameObject gameObject = Object.Instantiate(Resources.Load("Item/health_pot")) as GameObject;
				gameObject.transform.position = base.transform.position;
			}
			else
			{
				GameObject gameObject2 = Object.Instantiate(RGGameManager.GetInstance().energy);
				gameObject2.transform.position = base.transform.position;
			}
		}
		else
		{
			GameObject gameObject3 = Object.Instantiate(RGGameManager.GetInstance().energy);
			gameObject3.transform.position = base.transform.position;
		}
	}
}
