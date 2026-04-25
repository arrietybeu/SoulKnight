using UnityEngine;
using UnityEngine.UI;

public class RGJoyStick : MonoBehaviour
{
	public float joyStickRadius;

	private RGController controller;

	private Transform centerBall;

	private int lastFingerID = -1;

	private bool centerBallMoving;

	public bool awake;

	private float move_value;

	private Image img_ball;

	private Image img_bg;

	private RectTransform bg_recttransform;

	private Vector2 screen_offset = new Vector2(640f, 360f);

	private float fixed_x;

	private float fixed_y;

	private bool free_mode = true;

	private bool axis_mode = true;

	private static Vector2[] MoveTable = new Vector2[8]
	{
		Vector2.left,
		new Vector2(-1f, -1f).normalized,
		Vector2.down,
		new Vector2(1f, -1f).normalized,
		Vector2.right,
		new Vector2(1f, 1f).normalized,
		Vector2.up,
		new Vector2(-1f, 1f).normalized
	};

	private void Awake()
	{
		img_ball = base.transform.GetComponent<Image>();
		img_bg = base.transform.parent.GetComponent<Image>();
		centerBall = base.transform;
		bg_recttransform = base.transform.parent.GetComponent<RectTransform>();
		fixed_x = 1280f / (float)Screen.width;
		fixed_y = 720f / (float)Screen.height;
	}

	private void Update()
	{
		if (awake)
		{
			if (free_mode)
			{
				JoyStickFree();
			}
			else
			{
				JoyStickStatic();
			}
		}
	}

	public void SetupControl()
	{
		controller = RGGameManager.GetInstance().controller;
		awake = true;
	}

	private void JoyStickFree()
	{
		int touchCount = Input.touchCount;
		for (int i = 0; i < touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			Vector2 vector = new Vector2(touch.position.x * fixed_x, touch.position.y * fixed_y);
			if (touch.phase == TouchPhase.Began && touch.position.x < (float)(Screen.width / 2))
			{
				bg_recttransform.localPosition = vector - screen_offset;
				lastFingerID = touch.fingerId;
				centerBallMoving = true;
			}
			Vector2 vector2 = vector - screen_offset - (Vector2)bg_recttransform.localPosition;
			if (touch.fingerId != lastFingerID || !centerBallMoving)
			{
				continue;
			}
			if (Mathf.Round(vector2.magnitude) <= joyStickRadius)
			{
				centerBall.GetComponent<RectTransform>().localPosition = vector - (Vector2)bg_recttransform.localPosition - screen_offset;
			}
			else
			{
				Vector2 vector3 = vector2;
				vector3.Normalize();
				centerBall.GetComponent<RectTransform>().localPosition = vector3 * joyStickRadius;
			}
			move_value = Mathf.Round(vector2.magnitude) / joyStickRadius * 2f;
			if (move_value > 1f)
			{
				move_value = 1f;
			}
			if (move_value > 0.2f)
			{
				if (axis_mode)
				{
					controller.RoleMove(new MovementInput
					{
						dir = vector2,
						weight = move_value
					});
				}
				else
				{
					controller.RoleMove(new MovementInput
					{
						dir = ClampVec8Way(vector2),
						weight = move_value
					});
				}
			}
			if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				centerBall.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
				controller.RoleMove(new MovementInput
				{
					dir = Vector2.zero,
					weight = 0f
				});
				centerBallMoving = false;
				lastFingerID = -1;
				move_value = 0f;
			}
		}

		if (touchCount == 0)
		{
			MouseStickFree();
		}
	}

	private void MouseStickFree()
	{
		Vector2 mousePos = new Vector2(Input.mousePosition.x * fixed_x, Input.mousePosition.y * fixed_y);
		if (Input.GetMouseButtonDown(0) && Input.mousePosition.x < (float)(Screen.width / 2))
		{
			bg_recttransform.localPosition = mousePos - screen_offset;
			lastFingerID = -2;
			centerBallMoving = true;
		}
		if (lastFingerID != -2 || !centerBallMoving)
		{
			return;
		}
		Vector2 delta = mousePos - screen_offset - (Vector2)bg_recttransform.localPosition;
		if (Mathf.Round(delta.magnitude) <= joyStickRadius)
		{
			centerBall.GetComponent<RectTransform>().localPosition = mousePos - (Vector2)bg_recttransform.localPosition - screen_offset;
		}
		else
		{
			Vector2 dirN = delta;
			dirN.Normalize();
			centerBall.GetComponent<RectTransform>().localPosition = dirN * joyStickRadius;
		}
		move_value = Mathf.Round(delta.magnitude) / joyStickRadius * 2f;
		if (move_value > 1f)
		{
			move_value = 1f;
		}
		if (move_value > 0.2f)
		{
			if (axis_mode)
			{
				controller.RoleMove(new MovementInput
				{
					dir = delta,
					weight = move_value
				});
			}
			else
			{
				controller.RoleMove(new MovementInput
				{
					dir = ClampVec8Way(delta),
					weight = move_value
				});
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			centerBall.GetComponent<RectTransform>().localPosition = Vector3.zero;
			controller.RoleMove(new MovementInput
			{
				dir = Vector2.zero,
				weight = 0f
			});
			centerBallMoving = false;
			lastFingerID = -1;
			move_value = 0f;
		}
	}

	private void JoyStickStatic()
	{
		int touchCount = Input.touchCount;
		if (touchCount == 0)
		{
			MouseStickStatic();
			return;
		}
		for (int i = 0; i < touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			Vector2 vector = new Vector2(touch.position.x * fixed_x, touch.position.y * fixed_y);
			Vector2 vector2 = vector - screen_offset - (Vector2)bg_recttransform.localPosition;
			if (touch.phase == TouchPhase.Began && Mathf.Round(vector2.magnitude) <= joyStickRadius * 2f)
			{
				lastFingerID = touch.fingerId;
				centerBallMoving = true;
			}
			if (touch.fingerId != lastFingerID || !centerBallMoving)
			{
				continue;
			}
			if (Mathf.Round(vector2.magnitude) <= joyStickRadius)
			{
				move_value = Mathf.Round(vector2.magnitude) / joyStickRadius * 2f;
				if (move_value > 1f)
				{
					move_value = 1f;
				}
				centerBall.GetComponent<RectTransform>().localPosition = vector - (Vector2)bg_recttransform.localPosition - screen_offset;
			}
			else
			{
				move_value = 1f;
				Vector2 vector3 = vector2;
				vector3.Normalize();
				centerBall.GetComponent<RectTransform>().localPosition = vector3 * joyStickRadius;
			}
			if (move_value > 0.2f)
			{
				if (axis_mode)
				{
					controller.RoleMove(new MovementInput
					{
						dir = vector2,
						weight = move_value
					});
				}
				else
				{
					controller.RoleMove(new MovementInput
					{
						dir = ClampVec8Way(vector2),
						weight = move_value
					});
				}
			}
			if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				centerBall.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
				controller.RoleMove(new MovementInput
				{
					dir = Vector2.zero,
					weight = 0f
				});
				centerBallMoving = false;
				lastFingerID = -1;
			}
		}
	}

	private void MouseStickStatic()
	{
		Vector2 mousePos = new Vector2(Input.mousePosition.x * fixed_x, Input.mousePosition.y * fixed_y);
		Vector2 delta = mousePos - screen_offset - (Vector2)bg_recttransform.localPosition;
		if (Input.GetMouseButtonDown(0) && Mathf.Round(delta.magnitude) <= joyStickRadius * 2f)
		{
			lastFingerID = -2;
			centerBallMoving = true;
		}
		if (lastFingerID != -2 || !centerBallMoving)
		{
			return;
		}
		if (Mathf.Round(delta.magnitude) <= joyStickRadius)
		{
			move_value = Mathf.Round(delta.magnitude) / joyStickRadius * 2f;
			if (move_value > 1f)
			{
				move_value = 1f;
			}
			centerBall.GetComponent<RectTransform>().localPosition = mousePos - (Vector2)bg_recttransform.localPosition - screen_offset;
		}
		else
		{
			move_value = 1f;
			Vector2 dirN = delta;
			dirN.Normalize();
			centerBall.GetComponent<RectTransform>().localPosition = dirN * joyStickRadius;
		}
		if (move_value > 0.2f)
		{
			if (axis_mode)
			{
				controller.RoleMove(new MovementInput
				{
					dir = delta,
					weight = move_value
				});
			}
			else
			{
				controller.RoleMove(new MovementInput
				{
					dir = ClampVec8Way(delta),
					weight = move_value
				});
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			centerBall.GetComponent<RectTransform>().localPosition = Vector3.zero;
			controller.RoleMove(new MovementInput
			{
				dir = Vector2.zero,
				weight = 0f
			});
			centerBallMoving = false;
			lastFingerID = -1;
		}
	}

	public void SwitchControl(int value)
	{
		free_mode = value == 0;
		if (free_mode)
		{
			bg_recttransform.localPosition = new Vector2(260f, 140f) - screen_offset;
			return;
		}
		bg_recttransform.localPosition = new Vector2(260f, 140f) - screen_offset;
		img_ball.enabled = true;
		img_bg.enabled = true;
	}

	public void SwitchAxis(int value)
	{
		axis_mode = value == 0;
	}

	private static float SignedAngle(Vector2 a, Vector2 b)
	{
		return Mathf.DeltaAngle(Mathf.Atan2(a.y, a.x) * 57.29578f, Mathf.Atan2(b.y, b.x) * 57.29578f);
	}

	private static Vector2 ClampVec8Way(Vector2 v)
	{
		float num = SignedAngle(Vector2.right, v);
		int num2 = (int)((num + 202.5f) / 45f) % 8;
		return MoveTable[num2];
	}
}
