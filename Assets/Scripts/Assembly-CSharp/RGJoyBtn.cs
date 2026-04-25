using UnityEngine;
using UnityEngine.EventSystems;

public class RGJoyBtn : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
	public enum BtnAction
	{
		Attack = 0,
		Skill = 1
	}

	public BtnAction action = BtnAction.Attack;

	public float joyStickRadius;

	private RGController controller;

	public bool awake;

	public void SetupControl()
	{
		controller = RGGameManager.GetInstance().controller;
		awake = true;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (!awake || controller == null)
		{
			return;
		}
		if (action == BtnAction.Skill)
		{
			controller.BtnSkillClick();
		}
		else
		{
			controller.RoleAtk(true);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (!awake || controller == null)
		{
			return;
		}
		if (action == BtnAction.Attack)
		{
			controller.RoleAtk(false);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!awake || controller == null)
		{
			return;
		}
		if (action == BtnAction.Attack && eventData.pointerPress == base.gameObject)
		{
			controller.RoleAtk(false);
		}
	}
}
