using Ive;
using UnityEngine;

[ExecuteInEditMode]
public class CameraRenderImage : IveBehaviour
{
	public static CameraRenderImage Ins;

	public float lowPixelRatio = 0.5f;

	private RenderTexture lowPixelRenderTexture;

	private bool _lowPixelMode;

	[SerializeField]
	private GameObject lowPixelModeCamera;

	public bool LowPixelMode
	{
		get
		{
			return _lowPixelMode;
		}
		set
		{
			if (value != _lowPixelMode)
			{
				_lowPixelMode = value;
				SetLowPixelMode(_lowPixelMode);
			}
		}
	}

	private void Awake()
	{
		Ins = this;
	}

	private void OnDestroy()
	{
		Ins = null;
	}

	private void Start()
	{
		_lowPixelMode = true;
		base.mCamera.depthTextureMode = DepthTextureMode.DepthNormals;
		lowPixelRenderTexture = new RenderTexture((int)((float)Screen.width * lowPixelRatio), (int)((float)Screen.height * lowPixelRatio), 24);
		lowPixelRenderTexture.filterMode = FilterMode.Point;
		lowPixelModeCamera.GetComponent<PixelCamera>().InputTexture = lowPixelRenderTexture;
		SetLowPixelMode(_lowPixelMode);
	}

	private void SetLowPixelMode(bool value)
	{
		if (value)
		{
			base.mCamera.targetTexture = lowPixelRenderTexture;
			lowPixelModeCamera.SetActive(true);
		}
		else
		{
			base.mCamera.targetTexture = null;
			lowPixelModeCamera.SetActive(false);
		}
	}
}
