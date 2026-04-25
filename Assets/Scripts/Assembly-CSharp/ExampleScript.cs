using Together;
using UnityEngine;
using UnityEngine.UI;

public class ExampleScript : MonoBehaviour
{
	public InputField username;

	public Text logField;

	private void Awake()
	{
		TGSDK.SDKInitFinishedCallback = delegate(string msg)
		{
			Log("TGSDK finished : " + msg);
		};
		TGSDK.Initialize("F621ZmgT2K81b864U7M7");
	}

	public void Log(string message)
	{
		Debug.Log(message);
		if (logField != null)
		{
			if (logField.text.Length > 100)
			{
				logField.text = message;
			}
			else
			{
				logField.text = logField.text + "\n" + message;
			}
		}
	}

	public void PreloadAd()
	{
		TGSDK.PreloadAdSuccessCallback = delegate(string msg)
		{
			username.text = msg;
			Log("PreloadAdSuccessCallback : " + msg);
		};
		TGSDK.PreloadAdFailedCallback = delegate(string msg)
		{
			Log("PreloadAdFailedCallback : " + msg);
		};
		TGSDK.CPAdLoadedCallback = delegate(string msg)
		{
			Log("CPAdLoadedCallback : " + msg);
		};
		TGSDK.VideoAdLoadedCallback = delegate(string msg)
		{
			Log("VideoAdLoadedCallback : " + msg);
		};
		TGSDK.AdShowSuccessCallback = delegate(string msg)
		{
			Log("AdShowSuccessCallback : " + msg);
		};
		TGSDK.AdShowFailedCallback = delegate(string msg)
		{
			Log("AdShowFailedCallback : " + msg);
		};
		TGSDK.AdCompleteCallback = delegate(string msg)
		{
			Log("AdCompleteCallback : " + msg);
		};
		TGSDK.AdCloseCallback = delegate(string msg)
		{
			Log("AdCloseCallback : " + msg);
		};
		TGSDK.AdClickCallback = delegate(string msg)
		{
			Log("AdClickCallback : " + msg);
		};
		TGSDK.AdRewardSuccessCallback = delegate(string msg)
		{
			Log("AdRewardSuccessCallback : " + msg);
		};
		TGSDK.AdRewardFailedCallback = delegate(string msg)
		{
			Log("AdRewardFailedCallback : " + msg);
		};
		TGSDK.PreloadAd();
	}

	public void ShowAd()
	{
		string text = username.text;
		if (TGSDK.CouldShowAd(text))
		{
			string cPImagePath = TGSDK.GetCPImagePath(text);
			if (cPImagePath != null)
			{
				Log("cpImagePath : " + cPImagePath);
				TGSDK.ShowCPView(text);
				TGSDK.ReportCPClose(text);
			}
			TGSDK.ShowAd(text);
		}
		else
		{
			Log("Scene " + text + " could not to show");
		}
	}
}
