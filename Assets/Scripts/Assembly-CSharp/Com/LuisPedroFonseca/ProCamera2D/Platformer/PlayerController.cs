using UnityEngine;

namespace Com.LuisPedroFonseca.ProCamera2D.Platformer
{
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(SphereCollider))]
	public class PlayerController : MonoBehaviour
	{
		public float PlayerSpeed = 5.5f;

		public MovementAxis Axis;

		private Vector3 _targetVelocity = Vector3.zero;

		private void FixedUpdate()
		{
			switch (Axis)
			{
			case MovementAxis.XY:
				_targetVelocity = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0f);
				break;
			case MovementAxis.XZ:
				_targetVelocity = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
				break;
			case MovementAxis.YZ:
				_targetVelocity = new Vector3(0f, Input.GetAxis("Vertical"), Input.GetAxis("Horizontal"));
				break;
			}
			_targetVelocity *= PlayerSpeed;
			GetComponent<Rigidbody>().AddForce(_targetVelocity, ForceMode.Force);
		}
	}
}
