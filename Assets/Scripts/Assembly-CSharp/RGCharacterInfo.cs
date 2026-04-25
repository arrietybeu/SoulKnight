using System;

[Serializable]
public class RGCharacterInfo
{
	public bool unlock;

	public int level;

	public RGCharacterInfo(bool value1, int value2)
	{
		unlock = value1;
		level = value2;
	}
}
