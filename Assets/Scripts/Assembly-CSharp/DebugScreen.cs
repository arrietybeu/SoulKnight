using System;
using System.Reflection;
using UnityEngine;

[Obfuscation(Exclude = true)]
public class DebugScreen : MonoBehaviour
{
	private GUIStyle style = new GUIStyle();

	private long mFrameCount;

	private long mLastFrameTime;

	private static long mLastFps;

	private void Start()
	{
	}

	private void Update()
	{
		UpdateTick();
	}

	private void OnGUI()
	{
		DrawFps();
	}

	private void DrawFps()
	{
		if (mLastFps > 50)
		{
			style.normal.textColor = new Color(0f, 1f, 0f);
		}
		else if (mLastFps > 40)
		{
			style.normal.textColor = new Color(1f, 1f, 0f);
		}
		else
		{
			style.normal.textColor = new Color(1f, 0f, 0f);
		}
		style.fontSize = 36;
		GUI.Label(new Rect(50f, 32f, 64f, 24f), "fps: " + mLastFps, style);
	}

	private void UpdateTick()
	{
		mFrameCount++;
		long num = TickToMilliSec(DateTime.Now.Ticks);
		if (mLastFrameTime == 0L)
		{
			mLastFrameTime = TickToMilliSec(DateTime.Now.Ticks);
		}
		if (num - mLastFrameTime >= 1000)
		{
			long num2 = (long)((float)mFrameCount * 1f / ((float)(num - mLastFrameTime) / 1000f));
			mLastFps = num2;
			mFrameCount = 0L;
			mLastFrameTime = num;
		}
	}

	public static long TickToMilliSec(long tick)
	{
		return tick / 10000;
	}
}
