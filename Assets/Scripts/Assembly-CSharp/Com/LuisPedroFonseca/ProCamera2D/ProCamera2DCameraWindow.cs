using UnityEngine;

namespace Com.LuisPedroFonseca.ProCamera2D
{
	public class ProCamera2DCameraWindow : BasePC2D, IPositionDeltaChanger
	{
		public static string ExtensionName = "Camera Window";

		public Rect CameraWindowRect = new Rect(0f, 0f, 0.3f, 0.3f);

		private Rect _cameraWindowRectInWorldCoords;

		private int _pdcOrder;

		public int PDCOrder
		{
			get
			{
				return _pdcOrder;
			}
			set
			{
				_pdcOrder = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			ProCamera2D.AddPositionDeltaChanger(this);
		}

		public Vector3 AdjustDelta(float deltaTime, Vector3 originalDelta)
		{
			if (!base.enabled)
			{
				return originalDelta;
			}
			_cameraWindowRectInWorldCoords = GetRectAroundTransf(CameraWindowRect, ProCamera2D.ScreenSizeInWorldCoordinates, _transform);
			float arg = 0f;
			if (ProCamera2D.CameraTargetPositionSmoothed.x >= _cameraWindowRectInWorldCoords.x + _cameraWindowRectInWorldCoords.width)
			{
				arg = ProCamera2D.CameraTargetPositionSmoothed.x - (Vector3H(_transform.localPosition) + _cameraWindowRectInWorldCoords.width / 2f + CameraWindowRect.x);
			}
			else if (ProCamera2D.CameraTargetPositionSmoothed.x <= _cameraWindowRectInWorldCoords.x)
			{
				arg = ProCamera2D.CameraTargetPositionSmoothed.x - (Vector3H(_transform.localPosition) - _cameraWindowRectInWorldCoords.width / 2f + CameraWindowRect.x);
			}
			float arg2 = 0f;
			if (ProCamera2D.CameraTargetPositionSmoothed.y >= _cameraWindowRectInWorldCoords.y + _cameraWindowRectInWorldCoords.height)
			{
				arg2 = ProCamera2D.CameraTargetPositionSmoothed.y - (Vector3V(_transform.localPosition) + _cameraWindowRectInWorldCoords.height / 2f + CameraWindowRect.y);
			}
			else if (ProCamera2D.CameraTargetPositionSmoothed.y <= _cameraWindowRectInWorldCoords.y)
			{
				arg2 = ProCamera2D.CameraTargetPositionSmoothed.y - (Vector3V(_transform.localPosition) - _cameraWindowRectInWorldCoords.height / 2f + CameraWindowRect.y);
			}
			return VectorHV(arg, arg2);
		}

		private Rect GetRectAroundTransf(Rect rectNormalized, Vector2 rectSize, Transform transf)
		{
			Vector2 vector = new Vector2(rectNormalized.width * rectSize.x, rectNormalized.height * rectSize.y);
			float x = Vector3H(transf.localPosition) - vector.x / 2f + rectNormalized.x;
			float y = Vector3V(transf.localPosition) - vector.y / 2f + rectNormalized.y;
			return new Rect(x, y, vector.x, vector.y);
		}
	}
}
