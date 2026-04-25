using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Com.LuisPedroFonseca.ProCamera2D
{
	[ExecuteInEditMode]
	public class ProCamera2DParallax : BasePC2D, IPostMover
	{
		public static string ExtensionName = "Parallax";

		public List<ProCamera2DParallaxLayer> ParallaxLayers = new List<ProCamera2DParallaxLayer>();

		public bool ParallaxHorizontal = true;

		public bool ParallaxVertical = true;

		public Vector3 RootPosition = Vector3.zero;

		private float _initialOrtographicSize;

		private float[] _initialSpeeds;

		private Coroutine _animateCoroutine;

		private int _pmOrder = 1000;

		public int PMOrder
		{
			get
			{
				return _pmOrder;
			}
			set
			{
				_pmOrder = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			if (ProCamera2D == null)
			{
				return;
			}
			if (Application.isPlaying)
			{
				ProCamera2DParallaxObject[] array = Object.FindObjectsOfType<ProCamera2DParallaxObject>();
				Dictionary<int, ProCamera2DParallaxLayer> dictionary = new Dictionary<int, ProCamera2DParallaxLayer>();
				for (int i = 0; i <= 31; i++)
				{
					foreach (ProCamera2DParallaxLayer parallaxLayer in ParallaxLayers)
					{
						if ((int)parallaxLayer.LayerMask == ((int)parallaxLayer.LayerMask | (1 << i)))
						{
							dictionary[i] = parallaxLayer;
						}
					}
				}
				for (int j = 0; j < array.Length; j++)
				{
					Vector3 arg = array[j].transform.position - RootPosition;
					float arg2 = Vector3H(arg) * dictionary[array[j].gameObject.layer].Speed;
					float arg3 = Vector3V(arg) * dictionary[array[j].gameObject.layer].Speed;
					array[j].transform.position = VectorHVD(arg2, arg3, Vector3D(arg)) + RootPosition;
				}
			}
			foreach (ProCamera2DParallaxLayer parallaxLayer2 in ParallaxLayers)
			{
				if (parallaxLayer2.ParallaxCamera != null)
				{
					parallaxLayer2.CameraTransform = parallaxLayer2.ParallaxCamera.transform;
				}
			}
			_initialSpeeds = new float[ParallaxLayers.Count];
			for (int k = 0; k < _initialSpeeds.Length; k++)
			{
				_initialSpeeds[k] = ParallaxLayers[k].Speed;
			}
			if (ProCamera2D.GameCamera != null)
			{
				_initialOrtographicSize = ProCamera2D.GameCamera.orthographicSize;
				if (!ProCamera2D.GameCamera.orthographic)
				{
					base.enabled = false;
				}
			}
			ProCamera2D.Instance.AddPostMover(this);
		}

		public void PostMove(float deltaTime)
		{
			if (base.enabled)
			{
				Move();
			}
		}

		private void Move()
		{
			Vector3 arg = base.transform.position - RootPosition;
			for (int i = 0; i < ParallaxLayers.Count; i++)
			{
				if (ParallaxLayers[i].CameraTransform != null)
				{
					float arg2 = ((!ParallaxHorizontal) ? Vector3H(arg) : (Vector3H(arg) * ParallaxLayers[i].Speed));
					float arg3 = ((!ParallaxVertical) ? Vector3V(arg) : (Vector3V(arg) * ParallaxLayers[i].Speed));
					ParallaxLayers[i].CameraTransform.position = RootPosition + VectorHVD(arg2, arg3, Vector3D(base.transform.position));
					ParallaxLayers[i].ParallaxCamera.orthographicSize = _initialOrtographicSize + (ProCamera2D.GameCamera.orthographicSize - _initialOrtographicSize) * ParallaxLayers[i].Speed;
				}
			}
		}

		public void ToggleParallax(bool value, float duration = 2f, EaseType easeType = EaseType.EaseInOut)
		{
			if (_initialSpeeds != null)
			{
				if (_animateCoroutine != null)
				{
					StopCoroutine(_animateCoroutine);
				}
				_animateCoroutine = StartCoroutine(Animate(value, duration, easeType));
			}
		}

		private IEnumerator Animate(bool value, float duration, EaseType easeType)
		{
			float[] currentSpeeds = new float[ParallaxLayers.Count];
			for (int i = 0; i < currentSpeeds.Length; i++)
			{
				currentSpeeds[i] = ParallaxLayers[i].Speed;
			}
			float t = 0f;
			while (t <= 1f)
			{
				t += ProCamera2D.DeltaTime / duration;
				for (int j = 0; j < ParallaxLayers.Count; j++)
				{
					if (value)
					{
						ParallaxLayers[j].Speed = Utils.EaseFromTo(currentSpeeds[j], _initialSpeeds[j], t, easeType);
					}
					else
					{
						ParallaxLayers[j].Speed = Utils.EaseFromTo(currentSpeeds[j], 1f, t, easeType);
					}
				}
				yield return ProCamera2D.GetYield();
			}
		}
	}
}
