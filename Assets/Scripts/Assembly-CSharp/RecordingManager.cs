using UnityEngine;

public class RecordingManager : Singleton<RecordingManager>
{
	public enum Status
	{
		NotReady = 0,
		Ready = 1,
		Recording = 2,
		Paused = 3
	}

	public Status status;

	private void Start()
	{
		Debug.Log("recording manager started");
		if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
		{
			return;
		}
		Everyplay.ReadyForRecording += OnReadyForRecording;
		Everyplay.SetDisableSingleCoreDevices(true);
	}

	private void OnReadyForRecording(bool enabled)
	{
		if (enabled)
		{
			if (Everyplay.IsRecordingSupported())
			{
				Debug.Log("Android recording enabled");
				status = Status.Ready;
			}
		}
		else
		{
			Debug.Log("recording ready triggered but enabled is false");
			status = Status.NotReady;
		}
	}

	public void StartRecording()
	{
		Everyplay.StartRecording();
		status = Status.Recording;
	}

	public static void ShowRecordingIOS()
	{
	}

	public void StopRecording()
	{
		Everyplay.StopRecording();
		Everyplay.SetMetadata("score", 0);
		Everyplay.ShowSharingModal();
		status = Status.Ready;
	}

	public void Pause()
	{
		if (Everyplay.IsRecording())
		{
			Everyplay.PauseRecording();
			status = Status.Paused;
		}
	}

	public void Resume()
	{
		if (Everyplay.IsPaused())
		{
			Everyplay.ResumeRecording();
			status = Status.Recording;
		}
	}

	public bool IsRecing()
	{
		return Everyplay.IsRecording();
	}
}
