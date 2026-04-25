using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Com.LuisPedroFonseca.ProCamera2D
{
	public class ProCamera2DShake : BasePC2D
	{
		public static string ExtensionName = "Shake";

		private static ProCamera2DShake _instance;

		public Action OnShakeCompleted;

		public Vector2 Strength = new Vector2(10f, 10f);

		[Range(0.02f, 3f)]
		public float Duration = 0.5f;

		[Range(1f, 100f)]
		public int Vibrato = 10;

		[Range(0f, 1f)]
		public float Randomness = 0.1f;

		[Range(0f, 0.5f)]
		public float Smoothness = 0.1f;

		[Range(0f, 360f)]
		public float InitialAngle;

		public bool UseRandomInitialAngle = true;

		public Vector3 Rotation;

		public bool IgnoreTimeScale;

		public List<ShakePreset> ShakePresets;

		private Transform _shakeParent;

		private List<Coroutine> _applyInfluencesCoroutines = new List<Coroutine>();

		private Coroutine _shakeCoroutine;

		private Vector3 _shakeVelocity;

		private List<Vector3> _shakePositions = new List<Vector3>();

		private Quaternion _rotationTarget;

		private Quaternion _originalRotation;

		private float _rotationTime;

		private float _rotationVelocity;

		private List<Vector3> _influences = new List<Vector3>();

		private Vector3 _influencesSum = Vector3.zero;

		public static ProCamera2DShake Instance
		{
			get
			{
				if (object.Equals(_instance, null))
				{
					_instance = UnityEngine.Object.FindObjectOfType(typeof(ProCamera2DShake)) as ProCamera2DShake;
					if (object.Equals(_instance, null))
					{
						throw new UnityException("ProCamera2D does not have a Shake extension.");
					}
				}
				return _instance;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_instance = this;
			if (ProCamera2D.transform.parent != null)
			{
				_shakeParent = new GameObject("ProCamera2DShakeContainer").transform;
				_shakeParent.parent = ProCamera2D.transform.parent;
				_shakeParent.localPosition = Vector3.zero;
				ProCamera2D.transform.parent = _shakeParent;
			}
			else
			{
				Transform transform = new GameObject("ProCamera2DShakeContainer").transform;
				ProCamera2D.transform.parent = transform;
				_shakeParent = transform;
			}
			_originalRotation = _transform.localRotation;
		}

		private void Update()
		{
			_influencesSum = Vector3.zero;
			if (_influences.Count > 0)
			{
				_influencesSum = Utils.GetVectorsSum(_influences);
				_influences.Clear();
				_shakeParent.localPosition = _influencesSum;
			}
		}

		public void Shake()
		{
			Shake(Duration, Strength, Vibrato, Randomness, (!UseRandomInitialAngle) ? InitialAngle : (-1f), Rotation, Smoothness, IgnoreTimeScale);
		}

		public void Shake(float duration, Vector2 strength, int vibrato = 10, float randomness = 0.1f, float initialAngle = -1f, Vector3 rotation = default(Vector3), float smoothness = 0.1f, bool ignoreTimeScale = false)		{
			if (!base.enabled)
			{
				return;
			}
			vibrato++;
			if (vibrato < 2)
			{
				vibrato = 2;
			}
			float[] array = new float[vibrato];
			float num = 0f;
			for (int i = 0; i < vibrato; i++)
			{
				float num2 = (float)(i + 1) / (float)vibrato;
				float num3 = duration * num2;
				num += num3;
				array[i] = num3;
			}
			float num4 = duration / num;
			for (int j = 0; j < vibrato; j++)
			{
				array[j] *= num4;
			}
			float num5 = strength.magnitude;
			float num6 = num5 / (float)vibrato;
			float num7 = ((initialAngle == -1f) ? UnityEngine.Random.Range(0f, 360f) : initialAngle);
			Vector2[] array2 = new Vector2[vibrato];
			array2[vibrato - 1] = Vector2.zero;
			Quaternion[] array3 = new Quaternion[vibrato];
			array3[vibrato - 1] = _originalRotation;
			Quaternion a = Quaternion.Euler(rotation);
			for (int k = 0; k < vibrato - 1; k++)
			{
				if (k > 0)
				{
					num7 = num7 - 180f + (float)UnityEngine.Random.Range(-90, 90) * randomness;
				}
				Quaternion quaternion = Quaternion.AngleAxis((float)UnityEngine.Random.Range(-90, 90) * randomness, Vector3.up);
				float f = num7 * ((float)Math.PI / 180f);
				Vector3 vector = new Vector3(num5 * Mathf.Cos(f), num5 * Mathf.Sin(f), 0f);
				Vector2 vector2 = quaternion * vector;
				vector2.x = Vector2.ClampMagnitude(vector2, strength.x).x;
				vector2.y = Vector2.ClampMagnitude(vector2, strength.y).y;
				array2[k] = vector2;
				num5 -= num6;
				strength = Vector2.ClampMagnitude(strength, num5);
				int num8 = ((k % 2 == 0) ? 1 : (-1));
				float t = (float)k / (float)(vibrato - 1);
				array3[k] = ((num8 != 1) ? (Quaternion.Inverse(Quaternion.Lerp(a, Quaternion.identity, t)) * _originalRotation) : (Quaternion.Lerp(a, Quaternion.identity, t) * _originalRotation));
			}
			_applyInfluencesCoroutines.Add(ApplyShakesTimed(array2, array3, array, smoothness, ignoreTimeScale));
		}

		public void ShakeUsingPreset(int presetIndex)
		{
			if (presetIndex <= ShakePresets.Count - 1)
			{
				Shake(ShakePresets[presetIndex].Duration, ShakePresets[presetIndex].Strength, ShakePresets[presetIndex].Vibrato, ShakePresets[presetIndex].Randomness, ShakePresets[presetIndex].InitialAngle, ShakePresets[presetIndex].Rotation, ShakePresets[presetIndex].Smoothness, ShakePresets[presetIndex].IgnoreTimeScale);
			}
			else
			{
				Debug.LogWarning("Could not find a shake preset with the index: " + presetIndex);
			}
		}

		public void ShakeUsingPreset(string presetName)
		{
			for (int i = 0; i < ShakePresets.Count; i++)
			{
				if (ShakePresets[i].Name == presetName)
				{
					Shake(ShakePresets[i].Duration, ShakePresets[i].Strength, ShakePresets[i].Vibrato, ShakePresets[i].Randomness, ShakePresets[i].InitialAngle, ShakePresets[i].Rotation, ShakePresets[i].Smoothness, ShakePresets[i].IgnoreTimeScale);
					return;
				}
			}
			Debug.LogWarning("Could not find a shake preset with the name: " + presetName);
		}

		public void StopShaking()
		{
			for (int i = 0; i < _applyInfluencesCoroutines.Count; i++)
			{
				StopCoroutine(_applyInfluencesCoroutines[i]);
			}
			_shakePositions.Clear();
			if (_shakeCoroutine != null)
			{
				StopCoroutine(_shakeCoroutine);
				_shakeCoroutine = null;
			}
		}

		public Coroutine ApplyShakesTimed(Vector2[] shakes, Vector3[] rotations, float[] durations, float smoothness = 0.1f, bool ignoreTimeScale = false)
		{
			if (!base.enabled)
			{
				return null;
			}
			Quaternion[] array = new Quaternion[rotations.Length];
			for (int i = 0; i < rotations.Length; i++)
			{
				array[i] = Quaternion.Euler(rotations[i]) * _originalRotation;
			}
			return ApplyShakesTimed(shakes, array, durations);
		}

		public void ApplyInfluenceIgnoringBoundaries(Vector2 influence)
		{
			if (!(Time.deltaTime < 0.0001f) && !float.IsNaN(influence.x) && !float.IsNaN(influence.y))
			{
				_influences.Add(VectorHV(influence.x, influence.y));
			}
		}

		private Coroutine ApplyShakesTimed(Vector2[] shakes, Quaternion[] rotations, float[] durations, float smoothness = 0.1f, bool ignoreTimeScale = false)
		{
			Coroutine result = StartCoroutine(ApplyShakesTimedRoutine(shakes, rotations, durations, ignoreTimeScale));
			if (_shakeCoroutine == null)
			{
				_shakeCoroutine = StartCoroutine(ShakeRoutine(smoothness, ignoreTimeScale));
			}
			return result;
		}

		private IEnumerator ShakeRoutine(float smoothness, bool ignoreTimeScale = false)
		{
			while (_shakePositions.Count > 0 || _shakeParent.localPosition != _influencesSum || _transform.localRotation != _originalRotation)
			{
				Vector3 newShakePosition = Utils.GetVectorsSum(_shakePositions) + _influencesSum;
				Vector3 newShakePositionSmoothed = _shakeParent.localPosition;
				if (ignoreTimeScale)
				{
					newShakePositionSmoothed = Vector3.SmoothDamp(_shakeParent.localPosition, newShakePosition, ref _shakeVelocity, smoothness, float.MaxValue, Time.unscaledDeltaTime);
				}
				else if (ProCamera2D.DeltaTime > 0f)
				{
					newShakePositionSmoothed = Vector3.SmoothDamp(_shakeParent.localPosition, newShakePosition, ref _shakeVelocity, smoothness);
				}
				_shakeParent.localPosition = newShakePositionSmoothed;
				_shakePositions.Clear();
				if (ignoreTimeScale)
				{
					_rotationTime = Mathf.SmoothDamp(_rotationTime, 1f, ref _rotationVelocity, smoothness, float.MaxValue, Time.unscaledDeltaTime);
				}
				else if (ProCamera2D.DeltaTime > 0f)
				{
					_rotationTime = Mathf.SmoothDamp(_rotationTime, 1f, ref _rotationVelocity, smoothness);
				}
				Quaternion rotationTargetSmoothed = Quaternion.Slerp(_transform.localRotation, _rotationTarget, _rotationTime);
				_transform.localRotation = rotationTargetSmoothed;
				_rotationTarget = _originalRotation;
				yield return ProCamera2D.GetYield();
			}
			_shakeCoroutine = null;
		}

		private IEnumerator ApplyShakesTimedRoutine(IList<Vector2> shakes, IList<Quaternion> rotations, float[] durations, bool ignoreTimeScale = false)
		{
			int count = -1;
			while (count < durations.Length - 1)
			{
				count++;
				yield return StartCoroutine(ApplyShakeTimedRoutine(duration: durations[count], shake: shakes[count], rotation: rotations[count], ignoreTimeScale: ignoreTimeScale));
			}
			if (OnShakeCompleted != null)
			{
				OnShakeCompleted();
			}
		}

		private IEnumerator ApplyShakeTimedRoutine(Vector2 shake, Quaternion rotation, float duration, bool ignoreTimeScale = false)
		{
			_rotationTime = 0f;
			_rotationVelocity = 0f;
			while (duration > 0f)
			{
				duration = ((!ignoreTimeScale) ? (duration - ProCamera2D.DeltaTime) : (duration - Time.unscaledDeltaTime));
				_shakePositions.Add(VectorHV(shake.x, shake.y));
				_rotationTarget = rotation;
				yield return ProCamera2D.GetYield();
			}
		}
	}
}
