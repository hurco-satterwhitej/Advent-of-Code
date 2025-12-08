//Making this an IComparable class makes list sorting easier.
//Why am I sorting a list? Brute force, baby!
class JunctionConnection : IComparable
{
    public int PointAIndex;
    public int PointBIndex;
    double Distance;
    public JunctionConnection(int pointAIndex, int pointBIndex, double distance)
    {
        PointAIndex = pointAIndex;
        PointBIndex = pointBIndex;
        Distance = distance;
    }

    public int CompareTo(object obj)
    {
        if (obj == null)
        {
            return 1;
        }

        JunctionConnection other = obj as JunctionConnection;
        return Distance.CompareTo(other.Distance);
    }
}

double GetDistanceBetweenPoints(Vector3D pointA, Vector3D pointB)
{
    //Euclidean distance formula.
    return Math.Sqrt(Math.Pow(pointB.X - pointA.X, 2) + Math.Pow(pointB.Y - pointA.Y, 2) + Math.Pow(pointB.Z - pointA.Z, 2));
}

bool PointsAreNewConnection(ref List<List<int>> circuits, JunctionConnection connection)
{
    List<int> circuitA = null;
    List<int> circuitB = null;
    foreach (var circuit in circuits)
    {
        if (circuit.Contains(connection.PointAIndex) && circuit.Contains(connection.PointBIndex))
        {
            return false;
        }
        else if (circuit.Contains(connection.PointAIndex))
        {
            circuitA = circuit;
        }
        else if (circuit.Contains(connection.PointBIndex))
        {
            circuitB = circuit;
        }
    }
    circuits.Remove(circuitA);
    circuits.Remove(circuitB);
    foreach (int index in circuitB)
    {
        circuitA.Add(index);
    }
    circuits.Add(circuitA);
    return true;
}

void AdventDay8()
{
    //Input is a series of points in 3 space.
    var rawFile = File.ReadAllLines(@"Input.txt");
    List<Vector3D> points = new List<Vector3D>();
    foreach (var line in rawFile)
    {
        var splitLine = line.Split(',');
        points.Add(new Vector3D(double.Parse(splitLine[0]), double.Parse(splitLine[1]), double.Parse(splitLine[2])));
    }
    //This little maneuver's going to cost us 51 years
    //Just calculate all 499,500 point distances, then sort all connections by that point.
    List<JunctionConnection> connections = new List<JunctionConnection>();
    for (int i = 0; i < points.Count - 1; i++)
    {
        for (int j = i + 1; j < points.Count; j++)
        {
            double dist = GetDistanceBetweenPoints(points[i], points[j]);
            connections.Add(new JunctionConnection(i, j, dist));
        }
    }
    connections.Sort();
    List<JunctionConnection> shortestConnections = new List<JunctionConnection>();
    //I thought I was being smart, putting this into a variable to make it easier to swap between sample/real. But it wasn't too useful in that way.
    int expectedEnd = 1000;
    List<List<int>> circuits = new List<List<int>>();
    for (int i = 0; i < points.Count; i++)
    {
        circuits.Add(new List<int> { i });
    }
    //Part 1: Find the circuits created by the 1000 shortest connections. Then, take the 3 largest circuits, and multiply together the counts of how many junctions are in each.
    //How is this useful for the elves? It doesn't really tell them anything about how much wire they need. Just how many boxes would be connected if they had enough wire.
    //I got tripped up on this for longer than I care to admit.
    for (int i = 0; i < expectedEnd; i++)
    {
        //The list of shortest connections needs to account for the fact that connections are ignored if they connect two points that are already in a circuit.
        if (PointsAreNewConnection(ref circuits, connections[i]))
        {
            shortestConnections.Add(connections[i]);
        }
        if (expectedEnd > connections.Count)
        {
            break;
        }
    }
    long nonsensicalJunctionBoxTotal = 1;
    circuits.Sort((a, b) => b.Count.CompareTo(a.Count));
    for (int i = 0; i < 3; i++)
    {
        nonsensicalJunctionBoxTotal *= circuits[i].Count;
    }
    MessageBox.Show("Part 1: " + nonsensicalJunctionBoxTotal.ToString());
    //Part 2: Continue adding connections until we arrive at one single circuit. The solution is the X coordinates of the final two junction boxes multiplied together.
    //Again, I struggle to see the value added for the elves by doing this. But it's way simpler than part 1.
    JunctionConnection lastConnection = null;
    do
    {
        int i = expectedEnd;
        if (PointsAreNewConnection(ref circuits, connections[i]))
        {
            if (circuits.Count == 1)
            {
                lastConnection = connections[i];
                break;
            }
        }
        expectedEnd++;
    }
    while (circuits.Count > 1);
    MessageBox.Show("Part 2: " + (points[lastConnection.PointAIndex].X * points[lastConnection.PointBIndex].X).ToString());
}