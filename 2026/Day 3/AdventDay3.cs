public int DetectSquaresByWalkingGrid(ref char[][] grid, int x, int y)
{
    int squaresDetected = 0;
    //Squares cannot be detected if the current spot is not #
    if (grid[x][y] == '#')
    {
        //From this starting point, there is potential for N squares of #, where N is the shortest distance in X or Y to an edge.
        //Step 1: check the closest edge. That dictates how far we'll need to check in total.
        int distToXEdge = grid.Length - x;
        int distToYEdge = grid[x].Length - y;
        //Step 2: run the length of that edge char by char.
        if (distToXEdge > distToYEdge)
        {
            for (int j = 1; j < distToYEdge; j++)
            {
                if (grid[x][y + j] == '#')
                {
                    //Step 3: when a # is found at x/y + i/j, immediately check for # at the other corners of the square.
                    if (grid[x + j][y] != '#')
                    {
                        continue;
                    }
                    if (grid[x + j][y + j] != '#')
                    {
                        continue;
                    }
                    squaresDetected++;
                }
            }
        }
        else
        {
            for (int i = 1; i < distToXEdge; i++)
            {
                if (grid[x + i][y] == '#')
                {
                    //Step 3: when a # is found at x/y + i/j, immediately check for # at the other corners of the square.
                    if (grid[x][y + i] != '#')
                    {
                        continue;
                    }
                    if (grid[x + i][y + i] != '#')
                    {
                        continue;
                    }
                    squaresDetected++;
                }
            }
        }
    }
    return squaresDetected;
}

class VectorBetweenPoints
{
    public int pointAIndex = 0, pointBIndex = 0;
    public double length = 0;
    double angle = 0;

    public VectorBetweenPoints(int indexA, int indexB, ref List<Point> treeList)
    {
        this.pointAIndex = indexA;
        this.pointBIndex = indexB;
        Point a = treeList[pointAIndex];
        Point b = treeList[pointBIndex];
        length = Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
        double xLen = (b.X - a.X);
        double yLen = (b.Y - a.Y);
        if (xLen == 0)
        {
            angle = 90;
        }
        else if (yLen == 0)
        {
            angle = 180;
        }
        else
        {
            angle = Math.Round((Math.Atan(yLen / xLen)) * (180.0 / Math.PI), 2);
        }
    }

    public bool VectorsFormCorner(VectorBetweenPoints other)
    {
        if (this.length != other.length)
        {
            return false;
        }
        if (Math.Abs(this.angle - other.angle) != 90)
        {
            return false;
        }
        return true;
    }

    public bool IsEqual(VectorBetweenPoints other)
    {
        return (this.pointAIndex == other.pointAIndex && this.pointBIndex == other.pointBIndex) ||
            (this.pointAIndex == other.pointBIndex && this.pointBIndex == other.pointAIndex);
    }
}

public int DetectSquaresViaVectorMath(ref List<Point> treeList, int x)
{
    int squaresDetected = 0;

    List<VectorBetweenPoints> pointsFromCurrentIndex = new List<VectorBetweenPoints>();
    for (int i = x + 1; i < treeList.Count; i++)
    {
        pointsFromCurrentIndex.Add(new VectorBetweenPoints(x, i, ref treeList));
    }
    for (int i = 0; i < pointsFromCurrentIndex.Count - 1; i++)
    {
        for (int j = i + 1; j < pointsFromCurrentIndex.Count; j++)
        {
            if (pointsFromCurrentIndex[i].VectorsFormCorner(pointsFromCurrentIndex[j]))
            {
                //There are now three points that form two lines with a 90 degree angle between - a, b1, and b2.
                //Need to do two things now:
                //(1) Find the vectors for b1 and check for a corner with the same length as a, b1 from a -> b1 -> c.
                //(2) If a point c is found, see if a -> b2 -> c also forms a corner.
                //(3) If b1's corner and b2's corner share a point c, we have a square.
                double lineLength = pointsFromCurrentIndex[i].length;
                List<VectorBetweenPoints> pointsFromB1 = new List<VectorBetweenPoints>();
                int pointBIndex = pointsFromCurrentIndex[i].pointBIndex;
                for (int u = pointBIndex + 1; u < treeList.Count; u++)
                {
                    pointsFromB1.Add(new VectorBetweenPoints(pointBIndex, u, ref treeList));
                }
                for (int r = 0; r < pointsFromB1.Count; r++)
                {
                    if (pointsFromCurrentIndex[i].IsEqual(pointsFromB1[r]))
                    {
                        continue;
                    }
                    if (pointsFromCurrentIndex[i].VectorsFormCorner(pointsFromB1[r]))
                    {
                        //We now have our point c: pointsFromB1[r].pointBIndex
                        VectorBetweenPoints potentialFourthSide = new VectorBetweenPoints(pointsFromCurrentIndex[j].pointBIndex, pointsFromB1[r].pointBIndex, ref treeList);
                        if (pointsFromCurrentIndex[j].VectorsFormCorner(potentialFourthSide))
                        {
                            squaresDetected++;
                        }
                    }
                }
            }
        }
    }

    return squaresDetected;
}

private void Advent2026_Day3()
{
    //Input contains a map of a forest, where # represents trees and . represents ground.
    //Mfw Advent of Code has us do grid walking 😲 (I'm not a bot, I intentionally put that emoji there for funsies)
    var rawFile = File.ReadAllLines(@"Input.txt");
    char[][] grid = new char[rawFile.Length][];
    for (int i = 0; i < rawFile.Length; i++)
    {
        grid[i] = rawFile[i].ToArray();
    }
    long alignedSquaresDetected = 0;
    long allSquaresDetected = 0;

    //Part 2 is going to be easier to work with if I work with confirmed tree points instead of grid walking.
    //Inefficient to redo the entire for loop to build the points, but who cares tbh imho
    List<Point> treeList = new List<Point>();
    for (int i = 0; i < grid.Length; i++)
    {
        for (int j = 0; j < grid[i].Length; j++)
        {
            if (grid[i][j] == '#')
            {
                treeList.Add(new Point(i, j));
            }
        }
    }
    //Only detecting from the top left going down guarantees not hittind duplicate squares
    for (int i = 0; i < grid.Length - 1; i++)
    {
        for (int j = 0; j < grid[i].Length - 1; j++)
        {
            //Part 1: Find the grid-aligned squares in the system.
            alignedSquaresDetected += DetectSquaresByWalkingGrid(ref grid, i, j);
        }
    }
    for (int i = 0; i < treeList.Count - 1; i++)
    {
        //Part 2: Find ALL squares, including ones rotated at an angle.
        allSquaresDetected += DetectSquaresViaVectorMath(ref treeList, i);
    }
    MessageBox.Show("Part 1: " + alignedSquaresDetected.ToString() + "\nPart 2: " + allSquaresDetected.ToString());
}