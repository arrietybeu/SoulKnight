using System;
using System.Collections.Generic;

public class RGMaze
{
	public int[,] maze_map;

	private List<RGPoint> CloseList;

	private List<RGPoint> OpenList;

	private int times;

	public RGMaze(int[,] maze)
	{
		maze_map = maze;
		OpenList = new List<RGPoint>();
		CloseList = new List<RGPoint>();
		times = 0;
	}

	public RGPoint FindPath(RGPoint start, RGPoint end)
	{
		OpenList.Add(start);
		if (start.X == end.X && start.Y == end.Y)
		{
			return start;
		}
		while (OpenList.Count != 0)
		{
			RGPoint rGPoint = FindMinFPoint();
			OpenList.RemoveAt(0);
			CloseList.Add(rGPoint);
			List<RGPoint> list = SurrroundPoints(rGPoint);
			foreach (RGPoint item in list)
			{
				bool flag = false;
				foreach (RGPoint open in OpenList)
				{
					if (open.X == item.X && open.Y == item.Y)
					{
						flag = true;
					}
				}
				if (flag)
				{
					FoundPoint(rGPoint, item);
				}
				else
				{
					NotFoundPoint(rGPoint, end, item);
				}
			}
			times++;
			if (times > 50)
			{
				return rGPoint;
			}
			foreach (RGPoint open2 in OpenList)
			{
				if (open2.X == end.X && open2.Y == end.Y)
				{
					return open2;
				}
			}
		}
		return null;
	}

	private void FoundPoint(RGPoint tempStart, RGPoint point)
	{
		int num = CalcG(point);
		if (num < point.G)
		{
			point.ParentPoint = tempStart;
			point.G = num;
			point.CalcF();
		}
	}

	private void NotFoundPoint(RGPoint tempStart, RGPoint end, RGPoint point)
	{
		point.ParentPoint = tempStart;
		point.G = CalcG(point);
		point.H = CalcH(end, point);
		point.CalcF();
		OpenList.Add(point);
	}

	private int CalcG(RGPoint point)
	{
		int num = 1;
		int num2 = ((point.ParentPoint != null) ? point.ParentPoint.G : 0);
		return num + num2;
	}

	private int CalcH(RGPoint end, RGPoint point)
	{
		return Math.Abs(point.X - end.X) + Math.Abs(point.Y - end.Y);
	}

	private RGPoint FindMinFPoint()
	{
		RGPoint result = OpenList[0];
		int f = OpenList[0].F;
		for (int i = 1; i < OpenList.Count; i++)
		{
			RGPoint rGPoint = OpenList[i];
			if (rGPoint.F < f)
			{
				result = rGPoint;
				f = rGPoint.F;
			}
		}
		return result;
	}

	private List<RGPoint> SurrroundPoints(RGPoint point)
	{
		List<RGPoint> list = new List<RGPoint>();
		if (maze_map[point.X + 1, point.Y] == 0)
		{
			list.Add(new RGPoint(point.X + 1, point.Y));
		}
		if (maze_map[point.X - 1, point.Y] == 0)
		{
			list.Add(new RGPoint(point.X - 1, point.Y));
		}
		if (maze_map[point.X, point.Y + 1] == 0)
		{
			list.Add(new RGPoint(point.X, point.Y + 1));
		}
		if (maze_map[point.X, point.Y - 1] == 0)
		{
			list.Add(new RGPoint(point.X, point.Y - 1));
		}
		return list;
	}
}
