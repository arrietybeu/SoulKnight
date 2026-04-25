using UnityEngine;

public class ObjectSting : MonoBehaviour
{
	private Animator anim;

	public int damage = 2;

	public float offet_time;

	public float show_time = 1f;

	public float hide_time = 2f;

	public bool hit_player = true;

	public bool hit_enemy = true;

	public RGRoomX the_room;

	private bool show_sting;

	private bool can_hit;

	private void Awake()
	{
		anim = base.transform.GetComponent<Animator>();
		the_room = base.transform.parent.parent.GetComponent<RGRoomX>();
	}

	private void Start()
	{
		AddDelegate();
	}

	private void Update()
	{
		if (!show_sting || !can_hit)
		{
			return;
		}
		can_hit = false;
		Vector2 origin = base.transform.position;
		origin.y += 0.5f;
		RaycastHit2D[] array = Physics2D.BoxCastAll(origin, new Vector2(1f, 1f), 0f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_E"));
		if (hit_enemy)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i].transform.GetComponent<RGEController>().GetHurt(damage / 2, base.gameObject);
			}
		}
		if (!hit_player || RGGameProcess.GetInstance().buff_immune_sting)
		{
			return;
		}
		array = Physics2D.CircleCastAll(origin, 0.4f, new Vector2(0f, 0f), 0f, 1 << LayerMask.NameToLayer("Body_P"));
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].transform.GetComponent<RGController>() != null)
			{
				array[j].transform.GetComponent<RGController>().GetHurt(damage, base.gameObject);
			}
		}
	}

	private void TurnCanHit()
	{
		can_hit = true;
		Invoke("TurnCanHit", 0.3f);
	}

	private void ShowSting()
	{
		show_sting = true;
		TurnCanHit();
		anim.SetBool("show", true);
		Invoke("HideSting", show_time);
	}

	private void HideSting()
	{
		show_sting = false;
		CancelInvoke();
		anim.SetBool("show", false);
		Invoke("ShowSting", hide_time);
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
				Invoke("ShowSting", offet_time);
			}
			break;
		}
	}
}
