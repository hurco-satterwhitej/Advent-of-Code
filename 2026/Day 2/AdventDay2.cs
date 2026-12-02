class ColorRobot
{
    public char currentColor;

    public string tileLoop;

    public ColorRobot(char startingColor, string tileLoop)
    {
        this.currentColor = startingColor;
        this.tileLoop = tileLoop;
    }

    private int GetDistanceFromCurrentToTile(char tile)
    {
        string[] loopParts = tileLoop.Split(currentColor);
        string pathFromCurrent = loopParts[1] + loopParts[0] + currentColor;
        return pathFromCurrent.IndexOf(tile) + 1;
    }

    public long RunProgram(string program)
    {
        long distanceTraveled = 0;
        char[] programSteps = program.ToArray();
        //The concept: create the loop from the current point by splitting the tileLoop on that color, then adding the resulting strings.
        foreach(char step in programSteps)
        {
            int currentStep = GetDistanceFromCurrentToTile(step);
            distanceTraveled += currentStep;
            currentColor = step;
        }
        return distanceTraveled;
    }

    public long RunProgramForLongestDistance(string program)
    {
        int numRs = program.Count(f => f == 'r');
        int numOs = program.Count(f => f == 'o');
        int numYs = program.Count(f => f == 'y');
        int numGs = program.Count(f => f == 'g');
        int numBs = program.Count(f => f == 'b');
        int numVs = program.Count(f => f == 'v');
        //A wise man once said: if it's stupid but it works, it's not stupid.
        //The wise man is incorrect. It IS still stupid. But haha funny if statements go brrrrr
        //In fairness: it's inherent that the longest sorted path is r->v->b->g->y->o for all instances of those chars.
        //Add some edge case coverage to move the current tile when a given tile doesn't exist and we're golden.
        long distanceTraveled = 0;
        if (numRs >= 1)
        {
            distanceTraveled += numRs * 6;
            currentColor = 'r';
        }
        if (numVs >= 1)
        {
            int firstStep = GetDistanceFromCurrentToTile('v');
            distanceTraveled += firstStep + ((numVs - 1) * 6);
            currentColor = 'v';
        }
        if (numBs >= 1)
        {
            int firstStep = GetDistanceFromCurrentToTile('b');
            distanceTraveled += firstStep + ((numBs - 1) * 6);
            currentColor = 'b';
        }
        if (numGs >= 1)
        {
            int firstStep = GetDistanceFromCurrentToTile('g');
            distanceTraveled += firstStep + ((numGs - 1) * 6);
            currentColor = 'g';
        }
        if (numYs >= 1)
        {
            int firstStep = GetDistanceFromCurrentToTile('y');
            distanceTraveled += firstStep + ((numYs - 1) * 6);
            currentColor = 'y';
        }
        if (numOs >= 1)
        {
            int firstStep = GetDistanceFromCurrentToTile('o');
            distanceTraveled += firstStep + ((numOs - 1) * 6);
            currentColor = 'o';
        }
        return distanceTraveled;
    }
}

private void Advent2026_Day2()
{
    //Input contains a single line program for a robot.
    //The program works as follows: the robot is on a track of colored tiles that alternate r, o, y, g, b, and v, repeating.
    //The program indicates char by char from the starting position the next tile the robot should travel to.
    var rawFile = File.ReadAllLines(@"Input.txt");
    string robotProgram = rawFile[0];
    ColorRobot robot = new ColorRobot('r', "roygbv");
    //Part 1: run the program as it comes in.
    long distanceTraveledPart1 = robot.RunProgram(robotProgram);
    //Part 2: sort the program such that the longest distance is achieved.
    //... this is just all r's followed by all v's followed by all b's, etc. right?
    robot.currentColor = 'r';
    long distanceTraveledPart2 = robot.RunProgramForLongestDistance(robotProgram);
    MessageBox.Show("Distance traveled P1: " + distanceTraveledPart1.ToString() + "\nDistance traveled P1: " + distanceTraveledPart2.ToString());
}