void AdventDay7()
{
    //Input is a field of beams and splitters, with starting point S, splitter ^, and blank spaces '.'.
    //Beams go down from S, split left and right at any ^ encountered, then continue down.
    var rawFile = File.ReadAllLines(@"Input.txt");
    //Part 1: Count how many splits occur.
    //A split is defined as a beam hitting a splitter successfully. Counting splitters alone is incorrect.
    //Easiest method: Take it line by line, keeping track of indices with an active beam. Hitting an active index will spawn a new beam left and right.
    List<int> activeBeams = new List<int>();
    bool firstLine = true;
    long splitCount = 0;
    //Part 2: Count the number of possible paths a beam could potentially reach the end. I had grossly overcomplicated this to start. It's not bad.
    long[] timesReachedTheEnd = new long[rawFile[0].Length];
    foreach (var line in rawFile)
    {
        //First line always starts with the S as the starting point of beam #1.
        if (firstLine)
        {
            activeBeams.Add(line.IndexOf('S'));
            timesReachedTheEnd[line.IndexOf('S')] = 1;
            firstLine = false;
            continue;
        }
        //Ignore line if ^ is not present.
        if (!line.Contains('^'))
        {
            continue;
        }
        for (int i = line.IndexOf('^'); i > -1; i = line.IndexOf('^', i + 1))
        {
            //Check if any active beam is at this index.
            if (activeBeams.Contains(i))
            {
                //Split occurs.
                splitCount++;
                //For part 1, add new beams left and right (if not already present), and remove the current beam.
                //For part 2, each split adds N new possible paths to the end, where N is the number of possible entries into this split that have currently occurred.
                timesReachedTheEnd[i - 1] += timesReachedTheEnd[i];
                if (!activeBeams.Contains(i - 1))
                {
                    activeBeams.Add(i - 1);
                }
                timesReachedTheEnd[i + 1] += timesReachedTheEnd[i];
                if (!activeBeams.Contains(i + 1))
                {
                    activeBeams.Add(i + 1);
                }
                //In part 1, remove the current beam upon successful split.
                activeBeams.Remove(i);
                //In part 2, when a split is reached, the paths to reach this position all cannot reach the end. Generally the same as part 1's case, but handled differently.
                timesReachedTheEnd[i] = 0;
            }
        }
    }
    //Sum up part 2's potential conclusions.
    long manyWorldsInterpretationConclusion = 0;
    foreach (long val in timesReachedTheEnd)
    {
        manyWorldsInterpretationConclusion += val;
    }
    MessageBox.Show("Part 1: " + splitCount.ToString() + ", Part 2: " + manyWorldsInterpretationConclusion.ToString());
}