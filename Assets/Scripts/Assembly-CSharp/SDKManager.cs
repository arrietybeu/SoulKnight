using System;
using System.Collections.Generic;
using Together;
using UnityEngine;
using UnityEngine.Purchasing;

public class SDKManager : Singleton<SDKManager>, IStoreListener
{
	public class CoinEntry
	{
		public string display;

		public int coinCount;

		public string productIdent;

		public CoinEntry(string display, int coinCount, string productIdent)
		{
			this.display = display;
			this.coinCount = coinCount;
			this.productIdent = productIdent;
		}
	}

	private static IStoreController m_StoreController;

	private static IExtensionProvider m_StoreExtensionProvider;

	public static CoinEntry[] ProductCoinsAndroid = new CoinEntry[3]
	{
		new CoinEntry("5000", 5000, "com.chillyroom.dungeonshooter.purchase_gem_1"),
		new CoinEntry("12000", 12000, "com.chillyroom.dungeonshooter.purchase_gem_2"),
		new CoinEntry("25000", 25000, "com.chillyroom.dungeonshooter.purchase_gem_3")
	};

	public static CoinEntry[] ProductCoinsIOS = new CoinEntry[3]
	{
		new CoinEntry("5000", 5000, "com.chillyroom.dungeonshooter.purchase_gem_1"),
		new CoinEntry("12000", 12000, "com.chillyroom.dungeonshooter.purchase_gem_2"),
		new CoinEntry("25000", 25000, "com.chillyroom.dungeonshooter.purchase_gem_3")
	};

	public static CoinEntry[] ProductCoinTiers = null;

	public static Dictionary<string, string> ProductRole = new Dictionary<string, string>
	{
		{ "engineer", "com.chillyroom.dungeonshooter.engineer" },
		{ "vampire", "com.chillyroom.dungeonshooter.vampire" },
		{ "paladin", "com.chillyroom.dungeonshooter.paladin" }
	};

	private static string appId = "828V0279LzXV4T84476N";

	private static string videoAdId = "qzOBTnC3cG0wNDwZUGO";

	private static string interstitialAdId = "ysLmSEEvAVDxx5xhaze";

	private Action<bool> OnVideoComplete;

	private Action<bool> OnPurchaseCoinDone;

	private Action<bool> OnPurchaseRoleDone;

	public bool isRewardVideoReady
	{
		get
		{
			return TGSDK.CouldShowAd(videoAdId);
		}
	}

	public bool isInterstitialReady
	{
		get
		{
			return TGSDK.CouldShowAd(interstitialAdId);
		}
	}

	private void Start()
	{
		AdNetworkIronSourceInit();
		ProductCoinTiers = ProductCoinsAndroid;
		if (m_StoreController == null)
		{
			InitializePurchasing();
		}
	}

	private void AdNetworkIronSourceInit()
	{
		TGSDK.Initialize(appId);
		TGSDK.PreloadAd();
		TGSDK.PreloadAdSuccessCallback = delegate
		{
		};
		TGSDK.PreloadAdFailedCallback = delegate
		{
		};
		TGSDK.CPAdLoadedCallback = delegate
		{
		};
		TGSDK.VideoAdLoadedCallback = delegate
		{
		};
		TGSDK.AdShowSuccessCallback = delegate
		{
		};
		TGSDK.AdShowFailedCallback = delegate
		{
		};
		TGSDK.AdCompleteCallback = delegate
		{
		};
		TGSDK.AdCloseCallback = delegate
		{
		};
		TGSDK.AdClickCallback = delegate
		{
		};
		TGSDK.AdRewardSuccessCallback = delegate(string ret)
		{
			Debug.Log("reward success: " + ret);
			if (OnVideoComplete != null)
			{
				OnVideoComplete(true);
			}
		};
		TGSDK.AdRewardFailedCallback = delegate(string ret)
		{
			Debug.Log("reward failed: " + ret);
			if (OnVideoComplete != null)
			{
				OnVideoComplete(false);
			}
		};
	}

	public void SetVideoCompleteListener(Action<bool> v)
	{
		OnVideoComplete = v;
	}

	public void ShowRewardVideo()
	{
		TGSDK.ShowAd(videoAdId);
	}

	public void ShowInterstitial()
	{
		TGSDK.ShowAd(interstitialAdId);
	}

	public void LoadInterstitial()
	{
	}

	public void InitializePurchasing()
	{
		if (IsStoreInitialized())
		{
			return;
		}
		ConfigurationBuilder configurationBuilder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
		for (int i = 0; i < ProductCoinTiers.Length; i++)
		{
			configurationBuilder.AddProduct(ProductCoinTiers[i].productIdent, ProductType.Consumable);
		}
		foreach (KeyValuePair<string, string> item in ProductRole)
		{
			configurationBuilder.AddProduct(item.Value, ProductType.Consumable);
		}
		UnityPurchasing.Initialize(this, configurationBuilder);
	}

	private bool IsStoreInitialized()
	{
		return m_StoreController != null && m_StoreExtensionProvider != null;
	}

	public void BuyCoin(int index, Action<bool> OnPurchaseDone)
	{
		OnPurchaseCoinDone = OnPurchaseDone;
		BuyProductID(ProductCoinTiers[index].productIdent);
	}

	public void BuyRole(string resId, Action<bool> OnPurchaseDone)
	{
		OnPurchaseRoleDone = OnPurchaseDone;
		BuyProductID(ProductRole[resId]);
	}

	private void BuyProductID(string productId)
	{
		if (!IsStoreInitialized())
		{
			Debug.Log("BuyProductID FAIL. Not initialized.");
			return;
		}
		Product product = m_StoreController.products.WithID(productId);
		if (product != null && product.availableToPurchase)
		{
			Debug.LogFormat("Purchasing product asychronously: '{0}'", product.definition.id);
			m_StoreController.InitiatePurchase(product);
		}
		else
		{
			Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
		}
	}

	public void RestorePurchases()
	{
		if (!IsStoreInitialized())
		{
			Debug.Log("RestorePurchases FAIL. Not initialized.");
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer)
		{
			Debug.Log("RestorePurchases started ...");
			IAppleExtensions extension = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
			extension.RestoreTransactions(delegate(bool result)
			{
				Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
			});
		}
		else
		{
			Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
		}
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		Debug.Log("OnInitialized: PASS");
		m_StoreController = controller;
		m_StoreExtensionProvider = extensions;
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
	}

	public void OnInitializeFailed(InitializationFailureReason error, string message)
	{
		Debug.Log("OnInitializeFailed InitializationFailureReason:" + error + " message:" + message);
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
	{
		CoinEntry[] productCoinTiers = ProductCoinTiers;
		foreach (CoinEntry coinEntry in productCoinTiers)
		{
			if (string.Equals(args.purchasedProduct.definition.id, coinEntry.productIdent, StringComparison.Ordinal))
			{
				Debug.LogFormat("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id);
				if (OnPurchaseCoinDone != null)
				{
					OnPurchaseCoinDone(true);
				}
				break;
			}
		}
		foreach (KeyValuePair<string, string> item in ProductRole)
		{
			if (string.Equals(args.purchasedProduct.definition.id, item.Value, StringComparison.Ordinal))
			{
				Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
				Debug.Log("Award player: " + item.Key);
				if (OnPurchaseRoleDone != null)
				{
					OnPurchaseRoleDone(true);
				}
				break;
			}
		}
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		CoinEntry[] productCoinTiers = ProductCoinTiers;
		foreach (CoinEntry coinEntry in productCoinTiers)
		{
			if (string.Equals(product.definition.id, coinEntry.productIdent, StringComparison.Ordinal))
			{
				if (OnPurchaseCoinDone != null)
				{
					OnPurchaseCoinDone(false);
				}
				break;
			}
		}
		foreach (KeyValuePair<string, string> item in ProductRole)
		{
			if (string.Equals(product.definition.id, item.Value, StringComparison.Ordinal))
			{
				if (OnPurchaseRoleDone != null)
				{
					OnPurchaseRoleDone(false);
				}
				break;
			}
		}
		Debug.LogFormat("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason);
	}
}
