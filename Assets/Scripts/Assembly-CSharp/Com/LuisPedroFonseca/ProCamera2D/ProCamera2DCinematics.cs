using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Com.LuisPedroFonseca.ProCamera2D
{
	public class ProCamera2DCinematics : BasePC2D, IPositionOverrider, ISizeOverrider
	{
		public static string ExtensionName = "Cinematics";

		public Action CinematicStarted;

		public Action<int> CinematicReachedTarget;

		public Action CinematicEnded;

		private bool _isPlaying;

		public List<CinematicTarget> CinematicTargets = new List<CinematicTarget>();

		public float EndDuration = 1f;

		public EaseType EndEaseType = EaseType.EaseOut;

		public bool UseNumericBoundaries;

		public bool UseLetterbox = true;

		[Range(0f, 0.5f)]
		public float LetterboxAmount = 0.1f;

		public float LetterboxAnimDuration = 1f;

		public Color LetterboxColor = Color.black;

		private float _initialCameraSize;

		private ProCamera2DNumericBoundaries _numericBoundaries;

		private ProCamera2DLetterbox _letterbox;

		private Coroutine _startCinematicRoutine;

		private Coroutine _goToCinematicRoutine;

		private Coroutine _endCinematicRoutine;

		private bool _skipTarget;

		private Vector3 _newPos;

		private Vector3 _originalPos;

		private float _newSize;

		private bool _paused;

		private int _poOrder;

		private int _soOrder = 3000;

		public bool IsPlaying
		{
			get
			{
				return _isPlaying;
			}
		}

		public int POOrder
		{
			get
			{
				return _poOrder;
			}
			set
			{
				_poOrder = value;
			}
		}

		public int SOOrder
		{
			get
			{
				return _soOrder;
			}
			set
			{
				_soOrder = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			if (UseLetterbox)
			{
				SetupLetterbox();
			}
			_initialCameraSize = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
			ProCamera2D.AddPositionOverrider(this);
			ProCamera2D.AddSizeOverrider(this);
		}

		public Vector3 OverridePosition(float deltaTime, Vector3 originalPosition)
		{
			if (!base.enabled)
			{
				return originalPosition;
			}
			_originalPos = originalPosition;
			if (_isPlaying)
			{
				return _newPos;
			}
			return originalPosition;
		}

		public float OverrideSize(float deltaTime, float originalSize)
		{
			if (!base.enabled)
			{
				return originalSize;
			}
			if (_isPlaying)
			{
				return _newSize;
			}
			return originalSize;
		}

		public void Play()
		{
			if (_isPlaying)
			{
				return;
			}
			_paused = false;
			if (CinematicTargets.Count == 0)
			{
				Debug.LogWarning("No cinematic targets added to the list");
				return;
			}
			if (UseNumericBoundaries && _numericBoundaries == null)
			{
				_numericBoundaries = ProCamera2D.GetComponentInChildren<ProCamera2DNumericBoundaries>();
			}
			if (_numericBoundaries == null)
			{
				UseNumericBoundaries = false;
			}
			_isPlaying = true;
			if (_endCinematicRoutine != null)
			{
				StopCoroutine(_endCinematicRoutine);
				_endCinematicRoutine = null;
			}
			if (_startCinematicRoutine == null)
			{
				_startCinematicRoutine = StartCoroutine(StartCinematicRoutine());
			}
		}

		public void Stop()
		{
			if (_isPlaying)
			{
				if (_startCinematicRoutine != null)
				{
					StopCoroutine(_startCinematicRoutine);
					_startCinematicRoutine = null;
				}
				if (_goToCinematicRoutine != null)
				{
					StopCoroutine(_goToCinematicRoutine);
					_goToCinematicRoutine = null;
				}
				if (_endCinematicRoutine == null)
				{
					_endCinematicRoutine = StartCoroutine(EndCinematicRoutine());
				}
			}
		}

		public void Toggle()
		{
			if (_isPlaying)
			{
				Stop();
			}
			else
			{
				Play();
			}
		}

		public void GoToNextTarget()
		{
			_skipTarget = true;
		}

		public void Pause()
		{
			_paused = true;
		}

		public void Unpause()
		{
			_paused = false;
		}

		public void AddCinematicTarget(Transform targetTransform, float easeInDuration = 1f, float holdDuration = 1f, float zoom = 1f, EaseType easeType = EaseType.EaseOut, string sendMessageName = "", string sendMessageParam = "", int index = -1)
		{
			CinematicTarget cinematicTarget = new CinematicTarget();
			cinematicTarget.TargetTransform = targetTransform;
			cinematicTarget.EaseInDuration = easeInDuration;
			cinematicTarget.HoldDuration = holdDuration;
			cinematicTarget.Zoom = zoom;
			cinematicTarget.EaseType = easeType;
			cinematicTarget.SendMessageName = sendMessageName;
			cinematicTarget.SendMessageParam = sendMessageParam;
			CinematicTarget item = cinematicTarget;
			if (index == -1 || index > CinematicTargets.Count)
			{
				CinematicTargets.Add(item);
			}
			else
			{
				CinematicTargets.Insert(index, item);
			}
		}

		public void RemoveCinematicTarget(Transform targetTransform)
		{
			for (int i = 0; i < CinematicTargets.Count; i++)
			{
				if (CinematicTargets[i].TargetTransform.GetInstanceID() == targetTransform.GetInstanceID())
				{
					CinematicTargets.Remove(CinematicTargets[i]);
				}
			}
		}

		private IEnumerator StartCinematicRoutine()
		{
			if (CinematicStarted != null)
			{
				CinematicStarted();
			}
			_newPos = ProCamera2D.LocalPosition;
			_newSize = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
			if (UseLetterbox)
			{
				if (_letterbox == null)
				{
					SetupLetterbox();
				}
				_letterbox.Color = LetterboxColor;
				_letterbox.TweenTo(LetterboxAmount, LetterboxAnimDuration);
			}
			int count = -1;
			while (count < CinematicTargets.Count - 1)
			{
				count++;
				_skipTarget = false;
				_goToCinematicRoutine = StartCoroutine(GoToCinematicTargetRoutine(CinematicTargets[count], count));
				yield return _goToCinematicRoutine;
			}
			Stop();
		}

		private IEnumerator GoToCinematicTargetRoutine(CinematicTarget cinematicTarget, int targetIndex)
		{
			if (cinematicTarget.TargetTransform == null)
			{
				yield break;
			}
			float initialPosH = Vector3H(ProCamera2D.LocalPosition);
			float initialPosV = Vector3V(ProCamera2D.LocalPosition);
			float currentCameraSize = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
			float t = 0f;
			while (t <= 1f)
			{
				if (!_paused)
				{
					t += ProCamera2D.DeltaTime / cinematicTarget.EaseInDuration;
					float newPosH = Utils.EaseFromTo(initialPosH, Vector3H(cinematicTarget.TargetTransform.position) - Vector3H(ProCamera2D.ParentPosition), t, cinematicTarget.EaseType);
					float newPosV = Utils.EaseFromTo(initialPosV, Vector3V(cinematicTarget.TargetTransform.position) - Vector3V(ProCamera2D.ParentPosition), t, cinematicTarget.EaseType);
					if (UseNumericBoundaries)
					{
						LimitToNumericBoundaries(ref newPosH, ref newPosV);
					}
					_newPos = VectorHVD(newPosH, newPosV, Vector3D(ProCamera2D.LocalPosition));
					_newSize = Utils.EaseFromTo(currentCameraSize, _initialCameraSize / cinematicTarget.Zoom, t, cinematicTarget.EaseType);
					if (_skipTarget)
					{
						yield break;
					}
				}
				yield return ProCamera2D.GetYield();
			}
			if (CinematicReachedTarget != null)
			{
				CinematicReachedTarget(targetIndex);
			}
			if (!string.IsNullOrEmpty(cinematicTarget.SendMessageName))
			{
				cinematicTarget.TargetTransform.SendMessage(cinematicTarget.SendMessageName, cinematicTarget.SendMessageParam, SendMessageOptions.DontRequireReceiver);
			}
			t = 0f;
			while (cinematicTarget.HoldDuration < 0f || t <= cinematicTarget.HoldDuration)
			{
				if (!_paused)
				{
					t += ProCamera2D.DeltaTime;
					float newPosH2 = Vector3H(cinematicTarget.TargetTransform.position) - Vector3H(ProCamera2D.ParentPosition);
					float newPosV2 = Vector3V(cinematicTarget.TargetTransform.position) - Vector3V(ProCamera2D.ParentPosition);
					if (UseNumericBoundaries)
					{
						LimitToNumericBoundaries(ref newPosH2, ref newPosV2);
					}
					_newPos = VectorHVD(newPosH2, newPosV2, Vector3D(ProCamera2D.LocalPosition));
					if (_skipTarget)
					{
						break;
					}
				}
				yield return ProCamera2D.GetYield();
			}
		}

		private IEnumerator EndCinematicRoutine()
		{
			if (_letterbox != null && LetterboxAmount > 0f)
			{
				_letterbox.TweenTo(0f, LetterboxAnimDuration);
			}
			float initialPosH = Vector3H(_newPos);
			float initialPosV = Vector3V(_newPos);
			float currentCameraSize = ProCamera2D.ScreenSizeInWorldCoordinates.y * 0.5f;
			float t = 0f;
			while (t <= 1f)
			{
				if (!_paused)
				{
					t += ProCamera2D.DeltaTime / EndDuration;
					float newPosH = Utils.EaseFromTo(initialPosH, Vector3H(_originalPos), t, EndEaseType);
					float newPosV = Utils.EaseFromTo(initialPosV, Vector3V(_originalPos), t, EndEaseType);
					if (UseNumericBoundaries)
					{
						LimitToNumericBoundaries(ref newPosH, ref newPosV);
					}
					_newPos = VectorHVD(newPosH, newPosV, Vector3D(ProCamera2D.LocalPosition));
					_newSize = Utils.EaseFromTo(currentCameraSize, _initialCameraSize, t, EndEaseType);
				}
				yield return ProCamera2D.GetYield();
			}
			if (CinematicEnded != null)
			{
				CinematicEnded();
			}
			_isPlaying = false;
		}

		private void SetupLetterbox()
		{
			ProCamera2DLetterbox componentInChildren = ProCamera2D.gameObject.GetComponentInChildren<ProCamera2DLetterbox>();
			if (componentInChildren == null)
			{
				Camera[] componentsInChildren = ProCamera2D.gameObject.GetComponentsInChildren<Camera>();
				componentsInChildren = componentsInChildren.OrderByDescending((Camera c) => c.depth).ToArray();
				componentsInChildren[0].gameObject.AddComponent<ProCamera2DLetterbox>();
			}
			_letterbox = componentInChildren;
		}

		private void LimitToNumericBoundaries(ref float horizontalPos, ref float verticalPos)
		{
			if (_numericBoundaries.UseLeftBoundary && horizontalPos - ProCamera2D.ScreenSizeInWorldCoordinates.x / 2f < _numericBoundaries.LeftBoundary)
			{
				horizontalPos = _numericBoundaries.LeftBoundary + ProCamera2D.ScreenSizeInWorldCoordinates.x / 2f;
			}
			else if (_numericBoundaries.UseRightBoundary && horizontalPos + ProCamera2D.ScreenSizeInWorldCoordinates.x / 2f > _numericBoundaries.RightBoundary)
			{
				horizontalPos = _numericBoundaries.RightBoundary - ProCamera2D.ScreenSizeInWorldCoordinates.x / 2f;
			}
			if (_numericBoundaries.UseBottomBoundary && verticalPos - ProCamera2D.ScreenSizeInWorldCoordinates.y / 2f < _numericBoundaries.BottomBoundary)
			{
				verticalPos = _numericBoundaries.BottomBoundary + ProCamera2D.ScreenSizeInWorldCoordinates.y / 2f;
			}
			else if (_numericBoundaries.UseTopBoundary && verticalPos + ProCamera2D.ScreenSizeInWorldCoordinates.y / 2f > _numericBoundaries.TopBoundary)
			{
				verticalPos = _numericBoundaries.TopBoundary - ProCamera2D.ScreenSizeInWorldCoordinates.y / 2f;
			}
		}
	}
}
