using UnityEngine;

public struct MovementInput
{
	public Vector2 dir;

	public float weight;

	public int facing
	{
		get
		{
			return (dir.x > 0f) ? 1 : (-1);
		}
	}
}
