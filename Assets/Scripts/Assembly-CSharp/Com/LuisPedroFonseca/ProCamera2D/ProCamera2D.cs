using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Com.LuisPedroFonseca.ProCamera2D
{
	[RequireComponent(typeof(Camera))]
	public class ProCamera2D : MonoBehaviour, ISerializationCallbackReceiver
	{
		public const string VERSION = "2.0.4";

		public List<CameraTarget> CameraTargets = new List<CameraTarget>();

		public bool CenterTargetOnStart;

		public MovementAxis Axis;

		public UpdateType UpdateType;

		public bool FollowHorizontal = true;

		public float HorizontalFollowSmoothness = 0.15f;

		public bool FollowVertical = true;

		public float VerticalFollowSmoothness = 0.15f;

		public Vector2 OverallOffset;

		public bool ZoomWithFOV;

		private static ProCamera2D _instance;

		private float _cameraTargetHorizontalPositionSmoothed;

		private float _cameraTargetVerticalPositionSmoothed;

		private Vector2 _screenSizeInWorldCoordinates;

		private Vector3 _previousTargetsMidPoint;

		private Vector3 _targetsMidPoint;

		private Vector3 _cameraTargetPosition;

		private float _cameraDepthPos;

		private float _deltaTime;

		private Vector3 _parentPosition;

		public Action<float> PreMoveUpdate;

		public Action<float> PostMoveUpdate;

		public Action OnReset;

		public Vector3? ExclusiveTargetPosition;

		public int CurrentZoomTriggerID;

		public bool IsCameraPositionLeftBounded;

		public bool IsCameraPositionRightBounded;

		public bool IsCameraPositionTopBounded;

		public bool IsCameraPositionBottomBounded;

		public Camera GameCamera;

		private Func<Vector3, float> Vector3H;

		private Func<Vector3, float> Vector3V;

		private Func<Vector3, float> Vector3D;

		private Func<float, float, Vector3> VectorHV;

		private Func<float, float, float, Vector3> VectorHVD;

		private Vector2 _startScreenSizeInWorldCoordinates;

		private Coroutine _updateScreenSizeCoroutine;

		private List<Vector3> _influences = new List<Vector3>();

		private Vector3 _influencesSum = Vector3.zero;

		private float _originalCameraDepthSign;

		private float _previousCameraTargetHorizontalPositionSmoothed;

		private float _previousCameraTargetVerticalPositionSmoothed;

		private WaitForFixedUpdate _waitForFixedUpdate = new WaitForFixedUpdate();

		private Transform _transform;

		private List<IPreMover> _preMovers = new List<IPreMover>();

		private List<IPositionDeltaChanger> _positionDeltaChangers = new List<IPositionDeltaChanger>();

		private List<IPositionOverrider> _positionOverriders = new List<IPositionOverrider>();

		private List<ISizeDeltaChanger> _sizeDeltaChangers = new List<ISizeDeltaChanger>();

		private List<ISizeOverrider> _sizeOverriders = new List<ISizeOverrider>();

		private List<IPostMover> _postMovers = new List<IPostMover>();

		public static ProCamera2D Instance
		{
			get
			{
				if (object.Equals(_instance, null))
				{
					_instance = UnityEngine.Object.FindObjectOfType(typeof(ProCamera2D)) as ProCamera2D;
					if (object.Equals(_instance, null))
					{
						throw new UnityException("ProCamera2D does not exist.");
					}
				}
				return _instance;
			}
		}

		public Rect Rect
		{
			get
			{
				return GameCamera.rect;
			}
			set
			{
				GameCamera.rect = value;
				ProCamera2DParallax componentInChildren = GetComponentInChildren<ProCamera2DParallax>();
				if (componentInChildren != null)
				{
					for (int i = 0; i < componentInChildren.ParallaxLayers.Count; i++)
					{
						componentInChildren.ParallaxLayers[i].ParallaxCamera.rect = value;
					}
				}
			}
		}

		public Vector2 CameraTargetPositionSmoothed
		{
			get
			{
				return new Vector2(_cameraTargetHorizontalPositionSmoothed, _cameraTargetVerticalPositionSmoothed);
			}
			set
			{
				_cameraTargetHorizontalPositionSmoothed = value.x;
				_cameraTargetVerticalPositionSmoothed = value.y;
			}
		}

		public Vector3 LocalPosition
		{
			get
			{
				return _transform.localPosition;
			}
			set
			{
				_transform.localPosition = value;
			}
		}

		public Vector2 ScreenSizeInWorldCoordinates
		{
			get
			{
				return _screenSizeInWorldCoordinates;
			}
		}

		public Vector3 PreviousTargetsMidPoint
		{
			get
			{
				return _previousTargetsMidPoint;
			}
		}

		public Vector3 TargetsMidPoint
		{
			get
			{
				return _targetsMidPoint;
			}
		}

		public Vector3 CameraTargetPosition
		{
			get
			{
				return _cameraTargetPosition;
			}
		}

		public float CameraDepthPos
		{
			get
			{
				return _cameraDepthPos;
			}
		}

		public float DeltaTime
		{
			get
			{
				return _deltaTime;
			}
		}

		public Vector3 ParentPosition
		{
			get
			{
				return _parentPosition;
			}
		}

		private void Awake()
		{
			_instance = this;
			_transform = base.transform;
			if (_transform.parent != null)
			{
				_parentPosition = _transform.parent.position;
			}
			if (GameCamera == null)
			{
				GameCamera = GetComponent<Camera>();
			}
			if (GameCamera == null)
			{
				Debug.LogError("Unity Camera not set and not found on the GameObject: " + base.gameObject.name);
			}
			ResetAxisFunctions();
			for (int i = 0; i < CameraTargets.Count; i++)
			{
				if (CameraTargets[i].TargetTransform == null)
				{
					CameraTargets.RemoveAt(i);
				}
			}
			_screenSizeInWorldCoordinates = (_startScreenSizeInWorldCoordinates = Utils.GetScreenSizeInWorldCoords(GameCamera, Mathf.Abs(Vector3D(_transform.localPosition))));
			_cameraDepthPos = Vector3D(_transform.localPosition);
			_originalCameraDepthSign = Mathf.Sign(_cameraDepthPos);
		}

		private void Start()
		{
			SortPreMovers();
			SortPositionDeltaChangers();
			SortPositionOverriders();
			SortSizeDeltaChangers();
			SortSizeOverriders();
			SortPostMovers();
			if (CenterTargetOnStart && CameraTargets.Count > 0)
			{
				Vector3 targetsWeightedMidPoint = GetTargetsWeightedMidPoint(CameraTargets);
				float x = ((!FollowHorizontal) ? Vector3H(_transform.localPosition) : Vector3H(targetsWeightedMidPoint));
				float y = ((!FollowVertical) ? Vector3V(_transform.localPosition) : Vector3V(targetsWeightedMidPoint));
				Vector2 cameraPos = new Vector2(x, y);
				cameraPos += new Vector2(OverallOffset.x - Vector3H(_parentPosition), OverallOffset.y - Vector3V(_parentPosition));
				MoveCameraInstantlyToPosition(cameraPos);
			}
			else
			{
				_cameraTargetPosition = _transform.position - _parentPosition;
				_cameraTargetHorizontalPositionSmoothed = Vector3H(_cameraTargetPosition);
				_previousCameraTargetHorizontalPositionSmoothed = _cameraTargetHorizontalPositionSmoothed;
				_cameraTargetVerticalPositionSmoothed = Vector3V(_cameraTargetPosition);
				_previousCameraTargetVerticalPositionSmoothed = _cameraTargetVerticalPositionSmoothed;
			}
		}

		private void LateUpdate()
		{
			if (UpdateType == UpdateType.LateUpdate)
			{
				Move(Time.deltaTime);
			}
		}

		private void FixedUpdate()
		{
			if (UpdateType == UpdateType.FixedUpdate)
			{
				Move(Time.fixedDeltaTime);
			}
		}

		private void OnApplicationQuit()
		{
			_instance = null;
		}

		public void ApplyInfluence(Vector2 influence)
		{
			if (!(Time.deltaTime < 0.0001f) && !float.IsNaN(influence.x) && !float.IsNaN(influence.y))
			{
				_influences.Add(VectorHV(influence.x, influence.y));
			}
		}

		public Coroutine ApplyInfluencesTimed(Vector2[] influences, float[] durations)
		{
			return StartCoroutine(ApplyInfluencesTimedRoutine(influences, durations));
		}

		public CameraTarget AddCameraTarget(Transform targetTransform, float targetInfluenceH = 1f, float targetInfluenceV = 1f, float duration = 0f, Vector2 targetOffset = default(Vector2))		{
			CameraTarget cameraTarget = new CameraTarget();
			cameraTarget.TargetTransform = targetTransform;
			cameraTarget.TargetInfluenceH = targetInfluenceH;
			cameraTarget.TargetInfluenceV = targetInfluenceV;
			cameraTarget.TargetOffset = targetOffset;
			CameraTarget cameraTarget2 = cameraTarget;
			CameraTargets.Add(cameraTarget2);
			if (duration > 0f)
			{
				cameraTarget2.TargetInfluence = 0f;
				StartCoroutine(AdjustTargetInfluenceRoutine(cameraTarget2, targetInfluenceH, targetInfluenceV, duration));
			}
			return cameraTarget2;
		}

		// public void AddCameraTargets(IList<Transform> targetsTransforms, [Optional][DefaultParameterValue(1f)] float targetsInfluenceH, [Optional][DefaultParameterValue(1f)] float targetsInfluenceV, [Optional][DefaultParameterValue(0f)] float duration, [Optional] Vector2 targetOffset)
		// {
		// 	for (int i = 0; i < targetsTransforms.Count; i++)
		// 	{
		// 		AddCameraTarget(targetsTransforms[i], targetsInfluenceH, targetsInfluenceV, duration, targetOffset);
		// 	}
		// }

		public CameraTarget GetCameraTarget(Transform targetTransform)
		{
			for (int i = 0; i < CameraTargets.Count; i++)
			{
				if (CameraTargets[i].TargetTransform.GetInstanceID() == targetTransform.GetInstanceID())
				{
					return CameraTargets[i];
				}
			}
			return null;
		}

		public void RemoveCameraTarget(Transform targetTransform, float duration = 0f)
		{
			for (int i = 0; i < CameraTargets.Count; i++)
			{
				if (CameraTargets[i].TargetTransform.GetInstanceID() == targetTransform.GetInstanceID())
				{
					if (duration > 0f)
					{
						StartCoroutine(AdjustTargetInfluenceRoutine(CameraTargets[i], 0f, 0f, duration, true));
					}
					else
					{
						CameraTargets.Remove(CameraTargets[i]);
					}
				}
			}
		}

		public void RemoveAllCameraTargets(float duration = 0f)
		{
			if (duration == 0f)
			{
				CameraTargets.Clear();
				return;
			}
			for (int i = 0; i < CameraTargets.Count; i++)
			{
				StartCoroutine(AdjustTargetInfluenceRoutine(CameraTargets[i], 0f, 0f, duration, true));
			}
		}

		public Coroutine AdjustCameraTargetInfluence(CameraTarget cameraTarget, float targetInfluenceH, float targetInfluenceV, float duration = 0f)
		{
			if (duration > 0f)
			{
				return StartCoroutine(AdjustTargetInfluenceRoutine(cameraTarget, targetInfluenceH, targetInfluenceV, duration));
			}
			cameraTarget.TargetInfluenceH = targetInfluenceH;
			cameraTarget.TargetInfluenceV = targetInfluenceH;
			return null;
		}

		public Coroutine AdjustCameraTargetInfluence(Transform cameraTargetTransf, float targetInfluenceH, float targetInfluenceV, float duration = 0f)
		{
			CameraTarget cameraTarget = GetCameraTarget(cameraTargetTransf);
			if (cameraTarget == null)
			{
				return null;
			}
			return AdjustCameraTargetInfluence(cameraTarget, targetInfluenceH, targetInfluenceV, duration);
		}

		public void MoveCameraInstantlyToPosition(Vector2 cameraPos)
		{
			_transform.localPosition = VectorHVD(cameraPos.x, cameraPos.y, Vector3D(_transform.localPosition));
			ResetMovement();
		}

		public void Reset(bool centerOnTargets = true)
		{
			if (centerOnTargets)
			{
				Vector3 targetsWeightedMidPoint = GetTargetsWeightedMidPoint(CameraTargets);
				Vector2 cameraPos = new Vector2(Vector3H(targetsWeightedMidPoint), Vector3V(targetsWeightedMidPoint));
				cameraPos += new Vector2(OverallOffset.x, OverallOffset.y);
				MoveCameraInstantlyToPosition(cameraPos);
			}
			else
			{
				ResetMovement();
			}
			ResetSize();
			if (OnReset != null)
			{
				OnReset();
			}
		}

		public void UpdateScreenSize(float newSize, float duration = 0f, EaseType easeType = EaseType.Linear)
		{
			if (base.enabled)
			{
				if (_updateScreenSizeCoroutine != null)
				{
					StopCoroutine(_updateScreenSizeCoroutine);
				}
				if (duration > 0f)
				{
					_updateScreenSizeCoroutine = StartCoroutine(UpdateScreenSizeRoutine(newSize, duration, easeType));
				}
				else
				{
					SetScreenSize(newSize);
				}
			}
		}

		public void Zoom(float zoomAmount, float duration = 0f, EaseType easeType = EaseType.Linear)
		{
			UpdateScreenSize(_screenSizeInWorldCoordinates.y * 0.5f + zoomAmount, duration, easeType);
		}

		public void Move(float deltaTime)
		{
			_deltaTime = deltaTime;
			if (!(_deltaTime < 0.0001f))
			{
				if (PreMoveUpdate != null)
				{
					PreMoveUpdate(_deltaTime);
				}
				for (int i = 0; i < _preMovers.Count; i++)
				{
					_preMovers[i].PreMove(deltaTime);
				}
				_previousTargetsMidPoint = _targetsMidPoint;
				_targetsMidPoint = GetTargetsWeightedMidPoint(CameraTargets);
				_cameraTargetPosition = _targetsMidPoint;
				_influencesSum = Utils.GetVectorsSum(_influences);
				_cameraTargetPosition += _influencesSum;
				_influences.Clear();
				float num = ((!FollowHorizontal) ? Vector3H(_transform.localPosition) : Vector3H(_cameraTargetPosition));
				float num2 = ((!FollowVertical) ? Vector3V(_transform.localPosition) : Vector3V(_cameraTargetPosition));
				_cameraTargetPosition = VectorHV(num - Vector3H(_parentPosition), num2 - Vector3V(_parentPosition));
				if (ExclusiveTargetPosition.HasValue)
				{
					_cameraTargetPosition = VectorHV(Vector3H(ExclusiveTargetPosition.Value) - Vector3H(_parentPosition), Vector3V(ExclusiveTargetPosition.Value) - Vector3V(_parentPosition));
					ExclusiveTargetPosition = null;
				}
				_cameraTargetPosition += VectorHV((!FollowHorizontal) ? 0f : OverallOffset.x, (!FollowVertical) ? 0f : OverallOffset.y);
				_cameraTargetHorizontalPositionSmoothed = Utils.SmoothApproach(_cameraTargetHorizontalPositionSmoothed, _previousCameraTargetHorizontalPositionSmoothed, Vector3H(_cameraTargetPosition), 1f / HorizontalFollowSmoothness, _deltaTime);
				_previousCameraTargetHorizontalPositionSmoothed = _cameraTargetHorizontalPositionSmoothed;
				_cameraTargetVerticalPositionSmoothed = Utils.SmoothApproach(_cameraTargetVerticalPositionSmoothed, _previousCameraTargetVerticalPositionSmoothed, Vector3V(_cameraTargetPosition), 1f / VerticalFollowSmoothness, _deltaTime);
				_previousCameraTargetVerticalPositionSmoothed = _cameraTargetVerticalPositionSmoothed;
				float arg = _cameraTargetHorizontalPositionSmoothed - Vector3H(_transform.localPosition);
				float arg2 = _cameraTargetVerticalPositionSmoothed - Vector3V(_transform.localPosition);
				Vector3 vector = VectorHV(arg, arg2);
				for (int j = 0; j < _positionDeltaChangers.Count; j++)
				{
					vector = _positionDeltaChangers[j].AdjustDelta(deltaTime, vector);
				}
				Vector3 vector2 = LocalPosition + vector;
				for (int k = 0; k < _positionOverriders.Count; k++)
				{
					vector2 = _positionOverriders[k].OverridePosition(deltaTime, vector2);
				}
				_transform.localPosition = vector2;
				float num3 = 0f;
				for (int l = 0; l < _sizeDeltaChangers.Count; l++)
				{
					num3 = _sizeDeltaChangers[l].AdjustSize(deltaTime, num3);
				}
				float num4 = _screenSizeInWorldCoordinates.y * 0.5f + num3;
				for (int m = 0; m < _sizeOverriders.Count; m++)
				{
					num4 = _sizeOverriders[m].OverrideSize(deltaTime, num4);
				}
				if (num4 != _screenSizeInWorldCoordinates.y * 0.5f)
				{
					SetScreenSize(num4);
				}
				for (int n = 0; n < _postMovers.Count; n++)
				{
					_postMovers[n].PostMove(deltaTime);
				}
				if (PostMoveUpdate != null)
				{
					PostMoveUpdate(_deltaTime);
				}
			}
		}

		public YieldInstruction GetYield()
		{
			UpdateType updateType = UpdateType;
			if (updateType == UpdateType.FixedUpdate)
			{
				return _waitForFixedUpdate;
			}
			return null;
		}

		private void ResetAxisFunctions()
		{
			switch (Axis)
			{
			case MovementAxis.XY:
				Vector3H = (Vector3 vector) => vector.x;
				Vector3V = (Vector3 vector) => vector.y;
				Vector3D = (Vector3 vector) => vector.z;
				VectorHV = (float h, float v) => new Vector3(h, v, 0f);
				VectorHVD = (float h, float v, float d) => new Vector3(h, v, d);
				break;
			case MovementAxis.XZ:
				Vector3H = (Vector3 vector) => vector.x;
				Vector3V = (Vector3 vector) => vector.z;
				Vector3D = (Vector3 vector) => vector.y;
				VectorHV = (float h, float v) => new Vector3(h, 0f, v);
				VectorHVD = (float h, float v, float d) => new Vector3(h, d, v);
				break;
			case MovementAxis.YZ:
				Vector3H = (Vector3 vector) => vector.z;
				Vector3V = (Vector3 vector) => vector.y;
				Vector3D = (Vector3 vector) => vector.x;
				VectorHV = (float h, float v) => new Vector3(0f, v, h);
				VectorHVD = (float h, float v, float d) => new Vector3(d, v, h);
				break;
			}
		}

		private Vector3 GetTargetsWeightedMidPoint(IList<CameraTarget> targets)
		{
			float num = 0f;
			float num2 = 0f;
			int count = targets.Count;
			if (count == 0)
			{
				return base.transform.localPosition;
			}
			float num3 = 0f;
			float num4 = 0f;
			int num5 = 0;
			int num6 = 0;
			for (int i = 0; i < count; i++)
			{
				if (targets[i] != null)
				{
					num += (Vector3H(targets[i].TargetPosition) + targets[i].TargetOffset.x) * targets[i].TargetInfluenceH;
					num2 += (Vector3V(targets[i].TargetPosition) + targets[i].TargetOffset.y) * targets[i].TargetInfluenceV;
					num3 += targets[i].TargetInfluenceH;
					num4 += targets[i].TargetInfluenceV;
					if (targets[i].TargetInfluenceH > 0f)
					{
						num5++;
					}
					if (targets[i].TargetInfluenceV > 0f)
					{
						num6++;
					}
				}
			}
			if (num3 < 1f && num5 == 1)
			{
				num3 += 1f - num3;
			}
			if (num4 < 1f && num6 == 1)
			{
				num4 += 1f - num4;
			}
			if (num3 > 0.0001f)
			{
				num /= num3;
			}
			if (num4 > 0.0001f)
			{
				num2 /= num4;
			}
			return VectorHV(num, num2);
		}

		private IEnumerator ApplyInfluencesTimedRoutine(IList<Vector2> influences, float[] durations)
		{
			int count = -1;
			while (count < durations.Length - 1)
			{
				count++;
				yield return StartCoroutine(ApplyInfluenceTimedRoutine(duration: durations[count], influence: influences[count]));
			}
		}

		private IEnumerator ApplyInfluenceTimedRoutine(Vector2 influence, float duration)
		{
			while (duration > 0f)
			{
				duration -= _deltaTime;
				ApplyInfluence(influence);
				yield return GetYield();
			}
		}

		private IEnumerator AdjustTargetInfluenceRoutine(CameraTarget cameraTarget, float influenceH, float influenceV, float duration, bool removeIfZeroInfluence = false)
		{
			float startInfluenceH = cameraTarget.TargetInfluenceH;
			float startInfluenceV = cameraTarget.TargetInfluenceV;
			float t = 0f;
			while (t <= 1f)
			{
				t += _deltaTime / duration;
				cameraTarget.TargetInfluenceH = Utils.EaseFromTo(startInfluenceH, influenceH, t, EaseType.Linear);
				cameraTarget.TargetInfluenceV = Utils.EaseFromTo(startInfluenceV, influenceV, t, EaseType.Linear);
				yield return GetYield();
			}
			if (removeIfZeroInfluence && cameraTarget.TargetInfluenceH <= 0f && cameraTarget.TargetInfluenceV <= 0f)
			{
				CameraTargets.Remove(cameraTarget);
			}
		}

		private IEnumerator UpdateScreenSizeRoutine(float finalSize, float duration, EaseType easeType)
		{
			float startSize = _screenSizeInWorldCoordinates.y * 0.5f;
			float newSize = startSize;
			float t = 0f;
			while (t <= 1f)
			{
				t += _deltaTime / duration;
				newSize = Utils.EaseFromTo(startSize, finalSize, t, easeType);
				SetScreenSize(newSize);
				yield return GetYield();
			}
			_updateScreenSizeCoroutine = null;
		}

		private void SetScreenSize(float newSize)
		{
			if (GameCamera.orthographic)
			{
				newSize = Mathf.Max(newSize, 0.1f);
				GameCamera.orthographicSize = newSize;
				_cameraDepthPos = Vector3D(_transform.localPosition);
			}
			else if (ZoomWithFOV)
			{
				float value = 2f * Mathf.Atan(newSize / Mathf.Abs(Vector3D(_transform.localPosition))) * 57.29578f;
				GameCamera.fieldOfView = Mathf.Clamp(value, 0.1f, 179.9f);
			}
			else
			{
				_cameraDepthPos = newSize / Mathf.Tan(GameCamera.fieldOfView * 0.5f * ((float)Math.PI / 180f)) * _originalCameraDepthSign;
				_transform.localPosition = VectorHVD(Vector3H(_transform.localPosition), Vector3V(_transform.localPosition), _cameraDepthPos);
			}
			_screenSizeInWorldCoordinates = new Vector2(newSize * 2f * GameCamera.aspect, newSize * 2f);
		}

		private void ResetMovement()
		{
			_cameraTargetPosition = _transform.localPosition;
			_cameraTargetHorizontalPositionSmoothed = Vector3H(_cameraTargetPosition);
			_cameraTargetVerticalPositionSmoothed = Vector3V(_cameraTargetPosition);
			_previousCameraTargetHorizontalPositionSmoothed = _cameraTargetHorizontalPositionSmoothed;
			_previousCameraTargetVerticalPositionSmoothed = _cameraTargetVerticalPositionSmoothed;
		}

		private void ResetSize()
		{
			SetScreenSize(_startScreenSizeInWorldCoordinates.y / 2f);
		}

		public void AddPreMover(IPreMover mover)
		{
			_preMovers.Add(mover);
		}

		public void RemovePreMover(IPreMover mover)
		{
			_preMovers.Remove(mover);
		}

		public void SortPreMovers()
		{
			_preMovers = _preMovers.OrderBy((IPreMover a) => a.PrMOrder).ToList();
		}

		public void AddPositionDeltaChanger(IPositionDeltaChanger changer)
		{
			_positionDeltaChangers.Add(changer);
		}

		public void RemovePositionDeltaChanger(IPositionDeltaChanger changer)
		{
			_positionDeltaChangers.Remove(changer);
		}

		public void SortPositionDeltaChangers()
		{
			_positionDeltaChangers = _positionDeltaChangers.OrderBy((IPositionDeltaChanger a) => a.PDCOrder).ToList();
		}

		public void AddPositionOverrider(IPositionOverrider overrider)
		{
			_positionOverriders.Add(overrider);
		}

		public void RemovePositionOverrider(IPositionOverrider overrider)
		{
			_positionOverriders.Remove(overrider);
		}

		public void SortPositionOverriders()
		{
			_positionOverriders = _positionOverriders.OrderBy((IPositionOverrider a) => a.POOrder).ToList();
		}

		public void AddSizeDeltaChanger(ISizeDeltaChanger changer)
		{
			_sizeDeltaChangers.Add(changer);
		}

		public void RemoveSizeDeltaChanger(ISizeDeltaChanger changer)
		{
			_sizeDeltaChangers.Remove(changer);
		}

		public void SortSizeDeltaChangers()
		{
			_sizeDeltaChangers = _sizeDeltaChangers.OrderBy((ISizeDeltaChanger a) => a.SDCOrder).ToList();
		}

		public void AddSizeOverrider(ISizeOverrider overrider)
		{
			_sizeOverriders.Add(overrider);
		}

		public void RemoveSizeOverrider(ISizeOverrider overrider)
		{
			_sizeOverriders.Remove(overrider);
		}

		public void SortSizeOverriders()
		{
			_sizeOverriders = _sizeOverriders.OrderBy((ISizeOverrider a) => a.SOOrder).ToList();
		}

		public void AddPostMover(IPostMover mover)
		{
			_postMovers.Add(mover);
		}

		public void RemovePostMover(IPostMover mover)
		{
			_postMovers.Remove(mover);
		}

		public void SortPostMovers()
		{
			_postMovers = _postMovers.OrderBy((IPostMover a) => a.PMOrder).ToList();
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			ResetAxisFunctions();
		}
	}
}
