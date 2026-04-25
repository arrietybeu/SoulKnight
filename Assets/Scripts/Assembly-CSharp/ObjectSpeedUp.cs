using UnityEngine;

public class ObjectSpeedUp : MonoBehaviour
{
	public float speed_rate = 0.4f;

	private RGRoomX the_room;

	public bool speed_down;

	private void Awake()
	{
		the_room = base.transform.parent.parent.GetComponent<RGRoomX>();
	}

	private void Start()
	{
		GetTrigger();
	}

	private void GetTrigger()
	{
		if (the_room.process > 0)
		{
			Vector2 origin = base.transform.position;
			origin.y += 0.5f;
			RaycastHit2D[] array = Physics2D.BoxCastAll(origin, new Vector2(1f, 1f), 0f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
			for (int i = 0; i < array.Length; i++)
			{
				array[i].transform.GetComponent<RGEController>().role_attribute.ChangeSpeed("speedup", speed_rate / 2f, 1.5f);
			}
			if (!speed_down || !RGGameProcess.GetInstance().buff_immune_gas)
			{
				array = Physics2D.BoxCastAll(origin, new Vector2(1f, 1f), 0f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_P"));
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].transform.GetComponent<RGController>() != null)
					{
						array[j].transform.GetComponent<RGController>().role_attribute.ChangeSpeed("speedup", speed_rate, 1.5f);
					}
				}
			}
		}
		Invoke("GetTrigger", 0.1f);
	}
}
