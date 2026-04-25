using System.Collections;
using System.IO;
using UnityEngine;

public class NativeShareSDK : MonoBehaviour
{
	private string pathName;

	private void Awake()
	{
		pathName = Application.persistentDataPath + "/Screenshot.png";
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public void ShareScreenshotWithTexture2D(Texture2D texture, string text = "")
	{
		if (File.Exists(pathName))
		{
			File.Delete(pathName);
		}
		byte[] bytes = texture.EncodeToPNG();
		File.WriteAllBytes(pathName, bytes);
		StartCoroutine("CaptureScreen");
	}

	private IEnumerator CaptureScreen()
	{
		float startTime = Time.time;
		while (!File.Exists(pathName))
		{
			if (Time.time - startTime > 5f)
			{
				yield break;
			}
			yield return null;
		}
		if (File.Exists(pathName))
		{
			Share(string.Empty, pathName, string.Empty, string.Empty);
		}
	}

	public void Share(string shareText, string imagePath, string url, string subject = "")
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.content.Intent");
		AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent");
		androidJavaObject.Call<AndroidJavaObject>("setAction", new object[1] { androidJavaClass.GetStatic<string>("ACTION_SEND") });
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.net.Uri");
		AndroidJavaObject androidJavaObject2 = androidJavaClass2.CallStatic<AndroidJavaObject>("parse", new object[1] { "file://" + imagePath });
		androidJavaObject.Call<AndroidJavaObject>("putExtra", new object[2]
		{
			androidJavaClass.GetStatic<string>("EXTRA_STREAM"),
			androidJavaObject2
		});
		androidJavaObject.Call<AndroidJavaObject>("setType", new object[1] { "image/png" });
		androidJavaObject.Call<AndroidJavaObject>("putExtra", new object[2]
		{
			androidJavaClass.GetStatic<string>("EXTRA_TEXT"),
			shareText
		});
		AndroidJavaClass androidJavaClass3 = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject androidJavaObject3 = androidJavaClass3.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaObject androidJavaObject4 = androidJavaClass.CallStatic<AndroidJavaObject>("createChooser", new object[2] { androidJavaObject, subject });
		androidJavaObject3.Call("startActivity", androidJavaObject4);
	}
}
