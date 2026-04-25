using System;
using System.Collections;
using UnityEngine;

namespace Com.LuisPedroFonseca.ProCamera2D
{
	public class ProCamera2DTriggerZoom : BaseTrigger
	{
		public static string TriggerName = "Zoom Trigger";

		public bool SetSizeAsMultiplier = true;

		public float TargetZoom = 1.5f;

		public float ZoomSmoothness = 1f;

		[Range(0f, 1f)]
		public float ExclusiveInfluencePercentage = 0.25f;

		public bool ResetSizeOnExit;

		public float ResetSizeSmoothness = 1f;

		private float _startCamSize;

		private float _initialCamSize;

		private float _targetCamSize;

		private float _targetCamSizeSmoothed;

		private float _previousCamSize;

		private float _zoomVelocity;

		private float _initialCamDepth;

		private void Start()
		{
			if (!(ProCamera2D == null))
			{
				_startCamSize = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
				_initialCamSize = _startCamSize;
				_targetCamSize = _startCamSize;
				_targetCamSizeSmoothed = _startCamSize;
				_initialCamDepth = ProCamera2D.CameraDepthPos;
			}
		}

		protected override void EnteredTrigger()
		{
			base.EnteredTrigger();
			ProCamera2D.CurrentZoomTriggerID = _instanceID;
			if (ResetSizeOnExit)
			{
				_initialCamSize = _startCamSize;
				_targetCamSize = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
				_targetCamSizeSmoothed = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
			}
			else
			{
				_initialCamSize = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
				_targetCamSize = _initialCamSize;
				_targetCamSizeSmoothed = _initialCamSize;
			}
			StartCoroutine(InsideTriggerRoutine());
		}

		protected override void ExitedTrigger()
		{
			base.ExitedTrigger();
			if (ResetSizeOnExit)
			{
				_targetCamSize = _startCamSize;
				StartCoroutine(OutsideTriggerRoutine());
			}
		}

		private IEnumerator InsideTriggerRoutine()
		{
			while (_insideTrigger && _instanceID == ProCamera2D.CurrentZoomTriggerID)
			{
				_exclusiveInfluencePercentage = ExclusiveInfluencePercentage;
				Vector2 targetPos = new Vector2(Vector3H((!UseTargetsMidPoint) ? TriggerTarget.position : ProCamera2D.TargetsMidPoint), Vector3V((!UseTargetsMidPoint) ? TriggerTarget.position : ProCamera2D.TargetsMidPoint));
				float distancePercentage = GetDistanceToCenterPercentage(targetPos);
				float finalTargetSize = (SetSizeAsMultiplier ? (_startCamSize / TargetZoom) : ((!ProCamera2D.GameCamera.orthographic) ? (Mathf.Abs(_initialCamDepth) * Mathf.Tan(TargetZoom * 0.5f * ((float)Math.PI / 180f))) : TargetZoom));
				float newTargetOrtographicSize = _initialCamSize * distancePercentage + finalTargetSize * (1f - distancePercentage);
				if ((finalTargetSize > ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f && newTargetOrtographicSize > _targetCamSize) || (finalTargetSize < ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f && newTargetOrtographicSize < _targetCamSize) || ResetSizeOnExit)
				{
					_targetCamSize = newTargetOrtographicSize;
				}
				_previousCamSize = ProCamera2D.ScreenSizeInWorldCoordinates.y;
				if (Mathf.Abs(ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f - _targetCamSize) > 0.0001f)
				{
					UpdateScreenSize((!ResetSizeOnExit) ? ZoomSmoothness : ResetSizeSmoothness);
				}
				yield return ProCamera2D.GetYield();
				if (_previousCamSize == ProCamera2D.ScreenSizeInWorldCoordinates.y)
				{
					_targetCamSize = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
					_targetCamSizeSmoothed = _targetCamSize;
					_zoomVelocity = 0f;
				}
			}
		}

		private IEnumerator OutsideTriggerRoutine()
		{
			while (!_insideTrigger && _instanceID == ProCamera2D.CurrentZoomTriggerID && Mathf.Abs(ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f - _targetCamSize) > 0.0001f)
			{
				UpdateScreenSize((!ResetSizeOnExit) ? ZoomSmoothness : ResetSizeSmoothness);
				yield return ProCamera2D.GetYield();
			}
			_zoomVelocity = 0f;
		}

		protected void UpdateScreenSize(float smoothness)
		{
			_targetCamSizeSmoothed = Mathf.SmoothDamp(_targetCamSizeSmoothed, _targetCamSize, ref _zoomVelocity, smoothness);
			ProCamera2D.UpdateScreenSize(_targetCamSizeSmoothed, 0f);
		}
	}
}
