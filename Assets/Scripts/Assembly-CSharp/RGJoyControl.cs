using UnityEngine;

public class RGJoyControl : MonoBehaviour
{
	private RGController controller;

	public bool awake;

	protected Vector2 joy_R = Vector2.right;

	protected bool is_3rdAxisR;

	protected bool is_3rdAxisL;

	private UIWindowPause window_pause;

	public bool in_using;

	public MovementInput joystickInputRight { get; private set; }

	public void SetupControl()
	{
		controller = RGGameManager.GetInstance().controller;
		window_pause = base.transform.Find("window_pause").GetComponent<UIWindowPause>();
		awake = true;
	}

	private void Update()
	{
		if (!awake)
		{
			return;
		}
		MovementInput keyboardMovementInput = GetKeyboardMovementInput();
		if (keyboardMovementInput.dir.magnitude == 0f)
		{
			MovementInput joystickMovementInput = GetJoystickMovementInput();
			if (joystickMovementInput.dir.magnitude != 0f)
			{
				controller.RoleMove(joystickMovementInput);
				if (!in_using)
				{
					in_using = true;
				}
			}
			else if (in_using)
			{
				controller.RoleMove(new MovementInput
				{
					dir = Vector2.zero,
					weight = 0f
				});
				in_using = false;
			}
		}
		else
		{
			controller.RoleMove(keyboardMovementInput);
			if (!in_using)
			{
				in_using = true;
			}
		}
		if (Input.GetButtonDown("BtnY"))
		{
			if (window_pause.awake)
			{
				window_pause.BtnContinueClick();
			}
			else if (controller.awake)
			{
				window_pause.ShowWindow();
			}
		}
		if (Input.GetButtonDown("BtnA"))
		{
			controller.RoleAtk(true);
		}
		if (Input.GetButtonUp("BtnA"))
		{
			controller.RoleAtk(false);
		}
		if (Input.GetButtonDown("BtnB"))
		{
			controller.SwitchWeapon();
		}
		if (Input.GetButtonDown("BtnX"))
		{
			controller.RoleSkill();
		}
		if (Input.GetButtonDown("BtnL2"))
		{
			controller.RoleSkill();
		}
		if (Input.GetButtonDown("BtnR2"))
		{
			controller.RoleAtk(true);
		}
		if (Input.GetButtonUp("BtnR2"))
		{
			controller.RoleAtk(false);
		}
		if (Input.GetAxis("3rdAxis") > 0.1f && !is_3rdAxisR)
		{
			controller.RoleAtk(true);
			is_3rdAxisR = true;
		}
		if (Input.GetAxis("3rdAxis") < 0.1f && is_3rdAxisR)
		{
			controller.RoleAtk(false);
			is_3rdAxisR = false;
		}
		if (Input.GetAxis("3rdAxis") < -0.1f && !is_3rdAxisL)
		{
			controller.RoleSkill();
			is_3rdAxisL = true;
		}
		if (Input.GetAxis("3rdAxis") < -0.1f && is_3rdAxisL)
		{
			is_3rdAxisL = false;
		}
		joy_R.x = Input.GetAxis("HorizontalR");
		joy_R.y = Input.GetAxis("VerticalR");
	}

	private MovementInput GetKeyboardMovementInput()
	{
		Vector2 zero = Vector2.zero;
		zero.y += (Input.GetKey(KeyCode.W) ? 1 : 0);
		zero.y -= (Input.GetKey(KeyCode.S) ? 1 : 0);
		zero.x += (Input.GetKey(KeyCode.D) ? 1 : 0);
		zero.x -= (Input.GetKey(KeyCode.A) ? 1 : 0);
		return new MovementInput
		{
			dir = zero.normalized,
			weight = 1f
		};
	}

	private MovementInput GetJoystickMovementInput()
	{
		Vector2 dir = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
		float weight = Mathf.Min(dir.magnitude * 1.5f, 1f);
		return new MovementInput
		{
			dir = dir,
			weight = weight
		};
	}

	public void SwitchControllMode(int mode)
	{
	}
}
