using I2.Loc;
using UnityEngine;

public class RGChestAppoint : MonoBehaviour, ItemInterface
{
	public AudioClip audio_clip;

	private Transform item;

	private Animator anim;

	public GameObject[] object_list;

	private void Start()
	{
		anim = base.transform.GetComponent<Animator>();
		item = base.transform.Find("box05/item");
	}

	public void OpenChest()
	{
		int num = Random.Range(0, object_list.Length);
		base.transform.GetComponent<BoxCollider2D>().enabled = false;
		RGGameManager.GetInstance().HideObjectInfo();
		base.transform.Find("box04").GetComponent<SpriteRenderer>().sortingLayerName = "Wall";
		base.transform.Find("box03").GetComponent<SpriteRenderer>().sortingLayerName = "Wall";
		GameObject gameObject = Object.Instantiate(object_list[num], item.position, Quaternion.identity) as GameObject;
		gameObject.name = object_list[num].name;
		gameObject.transform.parent = item.transform;
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		anim.SetBool("OPEN", true);
		Vector2 vector = base.transform.position;
		vector.y -= 0.2f;
		Object.Instantiate(RGGameManager.GetInstance().effect03, vector, Quaternion.identity);
		RGMusicManager.GetInstance().PlayEffect(audio_clip);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 2f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_chest"), 0);
			RGGameManager.GetInstance().HideItemInfo();
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P") && other.GetComponent<RGController>().CompareItem(base.transform))
		{
			other.GetComponent<RGController>().SetItemtf(null);
			RGGameManager.GetInstance().HideObjectInfo();
		}
	}

	public void ItemTrigger(RGController controller)
	{
		OpenChest();
		controller.SetItemtf(null);
	}

	public int GetItemValue()
	{
		return 0;
	}

	public string GetItemName()
	{
		return ScriptLocalization.Get("Object_chest");
	}

	public int GetItemLevel()
	{
		return 0;
	}
}
