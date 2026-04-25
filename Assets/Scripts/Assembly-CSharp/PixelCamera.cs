using Ive;
using UnityEngine;

[ExecuteInEditMode]
public class PixelCamera : IveBehaviour
{
	public RenderTexture InputTexture;

	private void OnRenderImage(RenderTexture src, RenderTexture dst)
	{
		Graphics.Blit(InputTexture, dst);
	}
}
