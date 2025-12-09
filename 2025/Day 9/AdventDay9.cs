//Handles Part 1 correctly.
//Part 2 works for the sample but does not work for the full input.
//Too low answer: 1534701749
class RedTileArea : IComparable
{
    public int FirstRedTileIndex;
    public int SecondRedTileIndex;
    public long Area;

    public RedTileArea(int firstIndex, int secondIndex, long area)
    {
        FirstRedTileIndex = firstIndex;
        SecondRedTileIndex = secondIndex;
        Area = area;
    }

    public int CompareTo(object obj)
    {
        if (obj == null) return 1;
        RedTileArea otherArea = obj as RedTileArea;
        if (otherArea != null)
            return this.Area.CompareTo(otherArea.Area);
        else
            throw new ArgumentException("Object is not a RedTileArea");
    }
}

bool LinesIntersect(ref List<Tuple<long, long>> redTiles, Tuple<long, long> startPoint, Tuple<long, long> endPoint)
{
    for (int i = 0; i < redTiles.Count - 1; i++)
    {
        Tuple<long, long> greenStartPoint = redTiles[i];
        Tuple<long, long> greenEndPoint = redTiles[i + 1];
        long x1 = startPoint.Item1;
        long y1 = startPoint.Item2;
        long x2 = endPoint.Item1;
        long y2 = endPoint.Item2;
        long x3 = greenStartPoint.Item1;
        long y3 = greenStartPoint.Item2;
        long x4 = greenEndPoint.Item1;
        long y4 = greenEndPoint.Item2;
        //Check if the line segments (startPoint, endPoint) and (greenStartPoint, greenEndPoint) intersect.
        long determinant = ((x1 - x2) * (y3 - y4)) - ((y1 - y2) * (x3 - x4));
        if (determinant == 0)
        {
            continue;
        }
        //With the determinant non-zero, calculate the intersection point.
        double t = (((x1 - x3) * (y3 - y4)) - ((y1 - y3) * (x3 - x4))) / (double)determinant;
        double u = -(((x1 - x2) * (y1 - y3)) - ((y1 - y2) * (x1 - x3))) / (double)determinant;
        if ((0 <= t && t <= 1) && (0 <= u && u <= 1))
        {
            //The points are guaranteed to intersect.
            //But where? If they touch on a segment start/end point, that's not an intersection for our purposes.
            long intersectXA = (long)(x1 + t * (x2 - x1));
            long intersectYA = (long)(y1 + t * (y2 - y1));
            long intersectXB = (long)(x3 + u * (x4 - x3));
            long intersectYB = (long)(y3 + u * (y4 - y3));
            if ((intersectXA == x3 && intersectYA == y3) || (intersectXA == x4 && intersectYA == y4) &&
                (intersectXB == x1 && intersectYB == y1) || (intersectXB == x2 && intersectYB == y2))
            {
                //Lines only touch a single line endpoint; not an intersection.
            }
            else
            {
                return true;
            }
        }
        //The lines do not intersect; check the next line.
    }
    return false;
}

void SetRectangleCorners(RedTileArea currentArea, ref List<Tuple<long, long>> redTiles,
    ref Tuple<long, long> topLeft, ref Tuple<long, long> topRight, ref Tuple<long, long> bottomLeft, ref Tuple<long, long> bottomRight)
{
    if (redTiles[currentArea.FirstRedTileIndex].Item1 < redTiles[currentArea.SecondRedTileIndex].Item1)
    {
        //First tile is left
        if (redTiles[currentArea.FirstRedTileIndex].Item2 < redTiles[currentArea.SecondRedTileIndex].Item2)
        {
            //First tile is top-left
            topLeft = redTiles[currentArea.FirstRedTileIndex];
            bottomRight = redTiles[currentArea.SecondRedTileIndex];
            topRight = new Tuple<long, long>(bottomRight.Item1, topLeft.Item2);
            bottomLeft = new Tuple<long, long>(topLeft.Item1, bottomRight.Item2);
        }
        else
        {
            //First tile is bottom-left
            bottomLeft = redTiles[currentArea.FirstRedTileIndex];
            topRight = redTiles[currentArea.SecondRedTileIndex];
            topLeft = new Tuple<long, long>(bottomLeft.Item1, topRight.Item2);
            bottomRight = new Tuple<long, long>(topRight.Item1, bottomLeft.Item2);
        }
    }
    else
    {
        //Second tile is left
        if (redTiles[currentArea.SecondRedTileIndex].Item2 < redTiles[currentArea.FirstRedTileIndex].Item2)
        {
            //Second tile is top-left
            topLeft = redTiles[currentArea.SecondRedTileIndex];
            bottomRight = redTiles[currentArea.FirstRedTileIndex];
            topRight = new Tuple<long, long>(bottomRight.Item1, topLeft.Item2);
            bottomLeft = new Tuple<long, long>(topLeft.Item1, bottomRight.Item2);
        }
        else
        {
            //Second tile is bottom-left
            bottomLeft = redTiles[currentArea.SecondRedTileIndex];
            topRight = redTiles[currentArea.FirstRedTileIndex];
            topLeft = new Tuple<long, long>(bottomLeft.Item1, topRight.Item2);
            bottomRight = new Tuple<long, long>(topRight.Item1, bottomLeft.Item2);
        }
    }
}

void AdventDay9()
{
    //Input is a series of points, defining the location of red tiles on a floor grid.
    var rawFile = File.ReadAllLines(@"Input.txt");
    List<Tuple<long, long>> redTiles = new List<Tuple<long, long>>();
    foreach (var line in rawFile)
    {
        var split = line.Split(',');
        long x = long.Parse(split[0]);
        long y = long.Parse(split[1]);
        redTiles.Add(new Tuple<long, long>(x, y));
    }
    //Part 1: Calculate the area of the floor that would be spanned by two red tiles on opposite corners of a rectangle.
    //Can't be this easy, right?
    List<RedTileArea> areas = new List<RedTileArea>();
    for (int i = 0; i < redTiles.Count - 1; i++)
    {
        for (int j = i + 1; j < redTiles.Count; j++)
        {
            long length = Math.Abs(redTiles[i].Item1 - redTiles[j].Item1) + 1;
            long width = Math.Abs(redTiles[i].Item2 - redTiles[j].Item2) + 1;
            areas.Add(new RedTileArea(i, j, length * width));
        }
    }
    areas.Sort();
    //It's that easy.
    MessageBox.Show("Part 1: " + areas[areas.Count - 1].Area.ToString());
    //Part 2: Begin by throwing out everything I just did.
    int currentAreaIndex = areas.Count - 1;
    bool intersectionFound = false;
    do
    {
        intersectionFound = false;
        RedTileArea currentArea = areas[currentAreaIndex];
        Tuple<long, long> topLeft = null;
        Tuple<long, long> topRight = null;
        Tuple<long, long> bottomLeft = null;
        Tuple<long, long> bottomRight = null;
        //Figure out which tile is top-left/top-right and bottom-left/bottom-right.
        SetRectangleCorners(currentArea, ref redTiles, ref topLeft, ref topRight, ref bottomLeft, ref bottomRight);
        //Check for line intersections between the rectangle edges and the red tile lines.
        intersectionFound = LinesIntersect(ref redTiles, topLeft, topRight);
        if (intersectionFound)
        {
            currentAreaIndex--;
            continue;
        }
        intersectionFound = LinesIntersect(ref redTiles, topRight, bottomRight);
        if (intersectionFound)
        {
            currentAreaIndex--;
            continue;
        }
        intersectionFound = LinesIntersect(ref redTiles, bottomRight, bottomLeft);
        if (intersectionFound)
        {
            currentAreaIndex--;
            continue;
        }
        intersectionFound = LinesIntersect(ref redTiles, bottomLeft, topLeft);
        if (intersectionFound)
        {
            currentAreaIndex--;
            continue;
        }
    }
    while (intersectionFound);
    MessageBox.Show("Part 2: " + areas[currentAreaIndex].Area.ToString());
}