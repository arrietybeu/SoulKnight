public class RGPoint
{
	public RGPoint ParentPoint { get; set; }

	public int F { get; set; }

	public int G { get; set; }

	public int H { get; set; }

	public int X { get; set; }

	public int Y { get; set; }

	public RGPoint(int x, int y)
	{
		X = x;
		Y = y;
	}

	public void CalcF()
	{
		F = G + H;
	}
}
