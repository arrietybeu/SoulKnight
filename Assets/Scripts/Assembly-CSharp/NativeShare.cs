using UnityEngine;

public static class NativeShare
{
	private static NativeShareSDK shareSDK;

	public static void Init()
	{
		GameObject gameObject = new GameObject("Native Share Object", typeof(NativeShareSDK));
		shareSDK = gameObject.GetComponent<NativeShareSDK>();
	}

	public static void ShareTexture(Texture2D texture)
	{
		shareSDK.ShareScreenshotWithTexture2D(texture, string.Empty);
	}
}
