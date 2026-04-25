using System;
using System.Collections.Generic;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class GoogleGameCenter : Singleton<GoogleGameCenter>
{
	private bool mAuthenticating;

	private Dictionary<string, bool> mUnlockedAchievements = new Dictionary<string, bool>();

	private Dictionary<string, int> mPendingIncrements = new Dictionary<string, int>();

	private int mHighestPostedScore;

	private bool mSaving;

	private Texture2D mScreenImage;

	public static Dictionary<string, string> Achivements = new Dictionary<string, string>
	{
		{ "achievement_lv1", "CgkIkLDp6O4CEAIQBQ" },
		{ "achievement_lv2", "CgkIkLDp6O4CEAIQBA" },
		{ "achievement_lv3", "CgkIkLDp6O4CEAIQAw" },
		{ "achievement_weapon", "CgkIkLDp6O4CEAIQAg" },
		{ "achievement_character", "CgkIkLDp6O4CEAIQAQ" }
	};

	public bool decliedToSignIn { get; protected set; }

	public bool Authenticating
	{
		get
		{
			return mAuthenticating;
		}
	}

	public bool Authenticated
	{
		get
		{
			return Social.Active.localUser.authenticated;
		}
	}

	public void UnlockAchievement(string achId)
	{
		if (Authenticated && !mUnlockedAchievements.ContainsKey(achId))
		{
			Social.ReportProgress(achId, 100.0, delegate
			{
			});
			mUnlockedAchievements[achId] = true;
		}
	}

	public void IncrementAchievement(string achId, int steps)
	{
		if (mPendingIncrements.ContainsKey(achId))
		{
			steps += mPendingIncrements[achId];
		}
		mPendingIncrements[achId] = steps;
	}

	public void FlushAchievements()
	{
		if (!Authenticated)
		{
			return;
		}
		foreach (string key in mPendingIncrements.Keys)
		{
			PlayGamesPlatform playGamesPlatform = (PlayGamesPlatform)Social.Active;
			playGamesPlatform.IncrementAchievement(key, mPendingIncrements[key], delegate
			{
			});
		}
		mPendingIncrements.Clear();
	}

	public void Authenticate(Action<bool> onDone = null)
	{
		if (Authenticated || mAuthenticating)
		{
			Debug.LogWarning("Ignoring repeated call to Authenticate().");
			return;
		}
		PlayGamesPlatform.DebugLogEnabled = true;
		PlayGamesClientConfiguration configuration = new PlayGamesClientConfiguration.Builder().Build();
		PlayGamesPlatform.InitializeInstance(configuration);
		PlayGamesPlatform.Activate();
		((PlayGamesPlatform)Social.Active).SetDefaultLeaderboardForUI("www");
		mAuthenticating = true;
		Social.localUser.Authenticate(delegate(bool success)
		{
			mAuthenticating = false;
			if (success)
			{
				Debug.Log("Login successful!");
			}
			else
			{
				Debug.LogWarning("Failed to sign in with Google Play Games.");
			}
			if (onDone != null)
			{
				onDone(success);
			}
		});
	}

	public void SignOut()
	{
		((PlayGamesPlatform)Social.Active).SignOut();
	}

	private void _ShowLeaderboardUI()
	{
		string[] UserIds;
		PlayGamesPlatform.Instance.LoadScores("www", delegate(IScore[] data)
		{
			int num = 0;
			foreach (IScore score in data)
			{
				num++;
			}
			UserIds = new string[num];
			num = 0;
			foreach (IScore score2 in data)
			{
				UserIds[num] = score2.userID;
				num++;
			}
			PlayGamesPlatform.Instance.LoadUsers(UserIds, delegate
			{
			});
		});
		Social.ShowLeaderboardUI();
	}

	public void ShowLeaderboardUI()
	{
		if (Authenticated)
		{
			ShowLeaderboardUI();
			return;
		}
		Authenticate(delegate(bool success)
		{
			if (success)
			{
				ShowLeaderboardUI();
			}
		});
	}

	public void ShowAchievementsUI()
	{
		if (Authenticated)
		{
			Social.ShowAchievementsUI();
			return;
		}
		Authenticate(delegate(bool success)
		{
			if (success)
			{
				Social.ShowAchievementsUI();
			}
		});
	}

	public void PostToLeaderboard(int postScore)
	{
		if (Authenticated && postScore > mHighestPostedScore)
		{
			Social.ReportScore(postScore, "www", delegate
			{
			});
			mHighestPostedScore = postScore;
			return;
		}
		Debug.LogWarning("Not reporting score, auth = " + Authenticated + " " + postScore + " <= " + mHighestPostedScore);
	}
}
