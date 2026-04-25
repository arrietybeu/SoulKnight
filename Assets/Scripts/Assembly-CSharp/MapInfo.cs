public class MapInfo
{
	public float map_time;

	public int[,] map;

	public int width;

	public int height;

	public MapInfo(float the_map_time, int[,] the_map, int w, int h)
	{
		map_time = the_map_time;
		map = the_map;
		width = w;
		height = h;
	}
}
