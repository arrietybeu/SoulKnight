using System;
using UnityEngine;

namespace Together
{
	public class TGSDK
	{
		private static AndroidJavaClass jc;

		public static Action<string> SDKInitFinishedCallback;

		public static Action<string> PlatformRegisterSuccessCallback;

		public static Action<string> PlatformRegisterFailedCallback;

		public static Action<string> PlatformLoginSuccessCallback;

		public static Action<string> PlatformLoginFailedCallback;

		public static Action<string> PartnerRegisterSuccessCallback;

		public static Action<string> PartnerRegisterFailedCallback;

		public static Action<string> PartnerLoginSuccessCallback;

		public static Action<string> PartnerLoginFailedCallback;

		public static Action<string> PartnerBindSuccessCallback;

		public static Action<string> PartnerBindFailedCallback;

		public static Action<string> PreloadAdSuccessCallback;

		public static Action<string> PreloadAdFailedCallback;

		public static Action<string> CPAdLoadedCallback;

		public static Action<string> VideoAdLoadedCallback;

		public static Action<string> AdShowSuccessCallback;

		public static Action<string> AdShowFailedCallback;

		public static Action<string> AdCompleteCallback;

		public static Action<string> AdCloseCallback;

		public static Action<string> AdClickCallback;

		public static Action<string> AdRewardSuccessCallback;

		public static Action<string> AdRewardFailedCallback;

		private static bool init;

		private static void _TGSDK_setDebugModel(bool debug)
		{
			jc = new AndroidJavaClass("com.soulgame.sgsdk.tgsdklib.unity.TGSDKUnityMethods");
			jc.CallStatic("setDebugModel", debug);
		}

		private static void _TGSDK_enableTestServer()
		{
			jc = new AndroidJavaClass("com.soulgame.sgsdk.tgsdklib.unity.TGSDKUnityMethods");
			jc.CallStatic("enableTestServer");
		}

		private static void _TGSDK_setSDKConfig(string key, string val)
		{
			jc = new AndroidJavaClass("com.soulgame.sgsdk.tgsdklib.unity.TGSDKUnityMethods");
			jc.CallStatic("setSDKConfig", key, val);
		}

		private static string _TGSDK_getSDKConfig(string key)
		{
			jc = new AndroidJavaClass("com.soulgame.sgsdk.tgsdklib.unity.TGSDKUnityMethods");
			return jc.CallStatic<string>("getSDKConfig", new object[1] { key });
		}

		private static void _TGSDK_initializeWithChannel(string appid, string channelid)
		{
			jc = new AndroidJavaClass("com.soulgame.sgsdk.tgsdklib.unity.TGSDKUnityMethods");
			jc.CallStatic("initialize", appid, channelid);
		}

		private static void _TGSDK_initialize(string appid)
		{
			jc = new AndroidJavaClass("com.soulgame.sgsdk.tgsdklib.unity.TGSDKUnityMethods");
			jc.CallStatic("initialize", appid);
		}

		private static void _TGSDK_initializeWithInfoPList()
		{
			jc = new AndroidJavaClass("com.soulgame.sgsdk.tgsdklib.unity.TGSDKUnityMethods");
			jc.CallStatic("initialize");
		}

		private static void _TGSDK_userPlatformRegister(string userName, string userPassword)
		{
			jc.CallStatic("userPlatformRegister", userName, userPassword);
		}

		private static void _TGSDK_userPlatformLogin(string userName, string userPassword)
		{
			jc.CallStatic("userPlatformLogin", userName, userPassword);
		}

		private static void _TGSDK_userPartnerRegister(string puid, string partner)
		{
			jc.CallStatic("userPartnerRegister", puid, partner);
		}

		private static void _TGSDK_userPartnerLogin(string puid, string partner)
		{
			jc.CallStatic("userPlatformLogin", puid, partner);
		}

		private static void _TGSDK_userPartnerBind(string puid, string partner)
		{
			jc.CallStatic("userPartnerBind", puid, partner);
		}

		private static void _TGSDK_preloadAd()
		{
			jc.CallStatic("preloadAd");
		}

		private static int _TGSDK_isWIFI()
		{
			return jc.CallStatic<int>("isWIFI", new object[0]);
		}

		private static void _TGSDK_preloadAdOnlyWIFI()
		{
			jc.CallStatic("preloadAdOnlyWIFI");
		}

		private static void _TGSDK_showAd(string scene)
		{
			jc.CallStatic("showAd", scene);
		}

		private static void _TGSDK_reportAdRejected(string scene)
		{
			jc.CallStatic("reportAdRejected", scene);
		}

		private static void _TGSDK_showAdScene(string scene)
		{
			jc.CallStatic("showAdScene", scene);
		}

		private static bool _TGSDK_couldShowAd(string scene)
		{
			return jc.CallStatic<bool>("couldShowAd", new object[1] { scene });
		}

		private static void _TGSDK_sendCounter(string name, string jsondata)
		{
			jc.CallStatic("sendCounter", name, jsondata);
		}

		private static string _TGSDK_getCPImagePath(string scene)
		{
			return jc.CallStatic<string>("getCPImagePath", new object[1] { scene });
		}

		private static void _TGSDK_showCPView(string scene)
		{
			jc.CallStatic("showCPView", scene);
		}

		private static void _TGSDK_reportCPClick(string scene)
		{
			jc.CallStatic("reportCPClick", scene);
		}

		private static void _TGSDK_reportCPClose(string scene)
		{
			jc.CallStatic("reportCPClose", scene);
		}

		private static void _TGSDK_paymentCounter(string productId, string method, string transId, string currency, float price, int quantity, float amount, int goodsAmount)
		{
			jc.CallStatic("paymentCounter", productId, method, transId, currency, price, quantity, amount, goodsAmount);
		}

		public static void SetDebugModel(bool debug)
		{
			try
			{
				_TGSDK_setDebugModel(debug);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void EnableTestServer()
		{
			try
			{
				_TGSDK_enableTestServer();
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void SetSDKConfig(string key, string val)
		{
			try
			{
				_TGSDK_setSDKConfig(key, val);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static string GetSDKConfig(string key)
		{
			try
			{
				return _TGSDK_getSDKConfig(key);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
				return string.Empty;
			}
		}

		public static void Initialize(string appid)
		{
			if (init)
			{
				return;
			}
			TGGameObject.Instance();
			init = true;
			try
			{
				_TGSDK_initialize(appid);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void Initialize(string appid, string channelid)
		{
			if (init)
			{
				return;
			}
			TGGameObject.Instance();
			init = true;
			try
			{
				_TGSDK_initializeWithChannel(appid, channelid);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void Initialize()
		{
			if (init)
			{
				return;
			}
			TGGameObject.Instance();
			init = true;
			try
			{
				_TGSDK_initializeWithInfoPList();
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void PlatformRegister(string userName, string userPassword)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_userPlatformRegister(userName, userPassword);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void PlatformLogin(string userName, string userPassword)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_userPlatformLogin(userName, userPassword);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		[Obsolete("use PartnerBind")]
		public static void PartnerRegister(string puid, string partner)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_userPartnerRegister(puid, partner);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		[Obsolete("use PartnerBind")]
		public static void PartnerLogin(string puid, string partner)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_userPartnerLogin(puid, partner);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void PartnerBind(string puid, string partner)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_userPartnerBind(puid, partner);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void PreloadAd()
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_preloadAd();
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static int IsWIFI()
		{
			if (!init)
			{
				return -1;
			}
			try
			{
				return _TGSDK_isWIFI();
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
				return 2;
			}
		}

		public static void PreloadAdOnlyWIFI()
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_preloadAdOnlyWIFI();
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void ShowAd(string scene)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_showAd(scene);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static bool CouldShowAd(string scene)
		{
			if (!init)
			{
				return false;
			}
			try
			{
				return _TGSDK_couldShowAd(scene);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
			return false;
		}

		public static void ReportAdRejected(string scene)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_reportAdRejected(scene);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void ShowAdScene(string scene)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_showAdScene(scene);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void SendCounter(string name, string jsondata)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_sendCounter(name, jsondata);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static string GetCPImagePath(string scene)
		{
			if (!init)
			{
				return string.Empty;
			}
			try
			{
				return _TGSDK_getCPImagePath(scene);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
			return string.Empty;
		}

		public static void ShowCPView(string scene)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_showCPView(scene);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void ReportCPClick(string scene)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_reportCPClick(scene);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void ReportCPClose(string scene)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_reportCPClose(scene);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		public static void PaymentCounter(string productId, string method, string transId, string currency, float price, int quantity, float amount, int goodsAmount)
		{
			if (!init)
			{
				return;
			}
			try
			{
				_TGSDK_paymentCounter(productId, method, transId, currency, price, quantity, amount, goodsAmount);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}
	}
}
