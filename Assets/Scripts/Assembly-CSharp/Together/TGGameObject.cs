using UnityEngine;

namespace Together
{
	public class TGGameObject : MonoBehaviour
	{
		private static TGGameObject instance;

		public static TGGameObject Instance()
		{
			if (instance == null)
			{
				GameObject gameObject = new GameObject("TGSDK");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				Object.DontDestroyOnLoad(gameObject);
				instance = gameObject.AddComponent<TGGameObject>();
			}
			return instance;
		}

		private void initSDK(string msg)
		{
			if (TGSDK.SDKInitFinishedCallback != null)
			{
				TGSDK.SDKInitFinishedCallback(msg);
			}
		}

		private void userPlatformRegisterSuccess(string msg)
		{
			if (TGSDK.PlatformRegisterSuccessCallback != null)
			{
				TGSDK.PlatformRegisterSuccessCallback(msg);
			}
		}

		private void userPlatformRegisterFailed(string msg)
		{
			if (TGSDK.PlatformRegisterFailedCallback != null)
			{
				TGSDK.PlatformRegisterFailedCallback(msg);
			}
		}

		private void userPlatformLoginSuccess(string msg)
		{
			if (TGSDK.PlatformLoginSuccessCallback != null)
			{
				TGSDK.PlatformLoginSuccessCallback(msg);
			}
		}

		private void userPlatformLoginFailed(string msg)
		{
			if (TGSDK.PlatformLoginFailedCallback != null)
			{
				TGSDK.PlatformLoginFailedCallback(msg);
			}
		}

		private void userPartnerRegisterSuccess(string msg)
		{
			if (TGSDK.PartnerRegisterSuccessCallback != null)
			{
				TGSDK.PartnerRegisterSuccessCallback(msg);
			}
		}

		private void userPartnerRegisterFailed(string msg)
		{
			if (TGSDK.PartnerRegisterFailedCallback != null)
			{
				TGSDK.PartnerRegisterFailedCallback(msg);
			}
		}

		private void userPartnerLoginSuccess(string msg)
		{
			if (TGSDK.PartnerLoginSuccessCallback != null)
			{
				TGSDK.PartnerLoginSuccessCallback(msg);
			}
		}

		private void userPartnerLoginFailed(string msg)
		{
			if (TGSDK.PartnerLoginFailedCallback != null)
			{
				TGSDK.PartnerLoginFailedCallback(msg);
			}
		}

		private void userPartnerBindSuccess(string msg)
		{
			if (TGSDK.PartnerBindSuccessCallback != null)
			{
				TGSDK.PartnerBindSuccessCallback(msg);
			}
		}

		private void userPartnerBindFailed(string msg)
		{
			if (TGSDK.PartnerBindFailedCallback != null)
			{
				TGSDK.PartnerBindFailedCallback(msg);
			}
		}

		private void onPreloadSuccess(string msg)
		{
			if (TGSDK.PreloadAdSuccessCallback != null)
			{
				TGSDK.PreloadAdSuccessCallback(msg);
			}
		}

		private void onPreloadFailed(string msg)
		{
			if (TGSDK.PreloadAdFailedCallback != null)
			{
				TGSDK.PreloadAdFailedCallback(msg);
			}
		}

		private void onCPADLoaded(string msg)
		{
			if (TGSDK.CPAdLoadedCallback != null)
			{
				TGSDK.CPAdLoadedCallback(msg);
			}
		}

		private void onVideoADLoaded(string msg)
		{
			if (TGSDK.VideoAdLoadedCallback != null)
			{
				TGSDK.VideoAdLoadedCallback(msg);
			}
		}

		private void onADShowSuccess(string msg)
		{
			if (TGSDK.AdShowSuccessCallback != null)
			{
				TGSDK.AdShowSuccessCallback(msg);
			}
		}

		private void onADShowFailed(string msg)
		{
			if (TGSDK.AdShowFailedCallback != null)
			{
				TGSDK.AdShowFailedCallback(msg);
			}
		}

		private void onADComplete(string msg)
		{
			if (TGSDK.AdCompleteCallback != null)
			{
				TGSDK.AdCompleteCallback(msg);
			}
		}

		private void onADClose(string msg)
		{
			if (TGSDK.AdCloseCallback != null)
			{
				TGSDK.AdCloseCallback(msg);
			}
		}

		private void onADClick(string msg)
		{
			if (TGSDK.AdClickCallback != null)
			{
				TGSDK.AdClickCallback(msg);
			}
		}

		private void onADRewardSuccess(string msg)
		{
			if (TGSDK.AdRewardSuccessCallback != null)
			{
				TGSDK.AdRewardSuccessCallback(msg);
			}
		}

		private void onADRewardFailed(string msg)
		{
			if (TGSDK.AdRewardFailedCallback != null)
			{
				TGSDK.AdRewardFailedCallback(msg);
			}
		}
	}
}
