using UnityEngine;

public class RGDoor : MonoBehaviour
{
	public bool open = true;

	[HideInInspector]
	public RGRoomX the_room;

	private Animator anim;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		the_room = base.transform.parent.parent.GetComponent<RGRoomX>();
	}

	private void Start()
	{
		AddDelegate();
	}

	public void OpenDoor()
	{
		open = true;
		anim.SetBool("open", true);
	}

	public void CloseDoor()
	{
		open = false;
		anim.SetBool("open", false);
	}

	public void AddDelegate()
	{
		RGGameManager.GetInstance().GSDelegate += OnGameStateChange;
	}

	public void RemoveDelegate()
	{
		RGGameManager.GetInstance().GSDelegate -= OnGameStateChange;
	}

	public void OnGameStateChange(int value)
	{
		switch (value)
		{
		case 1:
			if (the_room.process == 1)
			{
				CloseDoor();
			}
			break;
		case 2:
			if (the_room.process == 1)
			{
				OpenDoor();
			}
			break;
		}
	}
}
