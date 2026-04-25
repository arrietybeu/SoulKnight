using UnityEngine;

public class EveryplayEarlyInitializer : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod]
	private static void InitializeEveryplayOnStartup()
	{
		if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
		{
			return;
		}
		EveryplaySettings everyplaySettings = (EveryplaySettings)Resources.Load("EveryplaySettings");
		if (everyplaySettings != null && everyplaySettings.earlyInitializerEnabled && everyplaySettings.IsEnabled && everyplaySettings.IsValid)
		{
			Everyplay.Initialize();
		}
	}
}
