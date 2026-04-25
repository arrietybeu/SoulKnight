using UnityEngine;

public class RGTBox : RGBox
{
	public override void Hit(int damage, GameObject source_object)
	{
		if (source_object != null)
		{
			GameObject gameObject = Object.Instantiate(explode);
			gameObject.transform.position = base.transform.position;
			gameObject.transform.localScale = base.transform.localScale;
			if (gameObject.GetComponent<OffensiveInterface>() != null)
			{
				gameObject.GetComponent<OffensiveInterface>().SetSourceObject(source_object);
			}
			Object.Destroy(base.gameObject);
		}
	}
}
