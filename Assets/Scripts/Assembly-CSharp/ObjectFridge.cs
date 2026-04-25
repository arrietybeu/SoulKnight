using I2.Loc;
using UnityEngine;

public class ObjectFridge : MonoBehaviour, ItemInterface
{
	public Sprite sprite_close;

	public Sprite sprite_open;

	private SpriteRenderer sprite_render;

	private bool open;

	private void Start()
	{
		sprite_render = base.gameObject.GetComponent<SpriteRenderer>();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(base.transform);
			Vector3 position = base.transform.position;
			position.y += 3f;
			RGGameManager.GetInstance().ShowObjectInfo(position, ScriptLocalization.Get("Object_fridge"));
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.gameObject.CompareTag("Body_P"))
		{
			other.GetComponent<RGController>().SetItemtf(null);
			RGGameManager.GetInstance().HideObjectInfo();
		}
	}

	public void ItemTrigger(RGController controller)
	{
		if (open)
		{
			sprite_render.sprite = sprite_close;
		}
		else
		{
			sprite_render.sprite = sprite_open;
		}
		RGGameProcess.GetInstance().ShowAchievement();
		open = !open;
	}

	private void AddLevel()
	{
		RGGameProcess.GetInstance().this_index++;
		if (RGGameProcess.GetInstance().this_index > 14)
		{
			RGGameProcess.GetInstance().this_index = 0;
		}
		RGGameManager.GetInstance().ShowTextTalk(RGGameManager.GetInstance().player, RGGameProcess.GetInstance().scene_list[RGGameProcess.GetInstance().this_index + 1], 2.5f, 1f);
	}

	public int GetItemValue()
	{
		return 0;
	}

	public string GetItemName()
	{
		return "name";
	}

	public int GetItemLevel()
	{
		return 0;
	}
}
