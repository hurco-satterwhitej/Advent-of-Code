private void Advent2026_Day1()
{
    //Excited to program something acoustic for the first time in months. Let's get after it.
    //---
    //Input contains a list of IDs.
    var rawFile = File.ReadAllLines(@"Input.txt");
    //Take those IDs and put them in a dict such that I can actually count the most common IDs.
    SortedDictionary<long, long> idList = new SortedDictionary<long, long>();
    foreach (var inputLine in rawFile)
    {
        long id = 0;
        long.TryParse(inputLine, out id);
        if (!idList.ContainsKey(id))
        {
            idList.Add(id, 1);
        }
        else
        {
            idList[id]++;
        }
    }
    //Part 1: Find the three most common IDs, then multiply the IDs together.
    long mostCommon1 = 0, mostCommon2 = 0, mostCommon3 = 0, endResultP1 = 0;
    long largestVal1 = 0, largestVal2 = 0, largestVal3 = 0;
    foreach (long key in idList.Keys)
    {
        long workingKey = key;
        long workingVal = idList[workingKey];
        if (workingVal > largestVal1)
        {
            long temp = largestVal1;
            largestVal1 = workingVal;
            workingVal = temp;
            temp = mostCommon1;
            mostCommon1 = workingKey;
            workingKey = temp;
        }
        if (workingVal > largestVal2)
        {
            long temp = largestVal2;
            largestVal2 = workingVal;
            workingVal = temp;
            temp = mostCommon2;
            mostCommon2 = workingKey;
            workingKey = temp;
        }
        if (workingVal > largestVal3)
        {
            largestVal3 = workingVal;
            mostCommon3 = workingKey;
        }
    }
    endResultP1 = mostCommon1 * mostCommon2 * mostCommon3;
    MessageBox.Show("Most common: " + mostCommon1.ToString() + ", " + mostCommon2.ToString() + ", " + mostCommon3.ToString() + "\nResult: " + endResultP1.ToString());
    //Part 2: Find the three *least* common IDs, then multiply the IDs together.
    long leastCommon1 = 0, leastCommon2 = 0, leastCommon3 = 0, endResultP2 = 0;
    long smallestVal1 = 9999, smallestVal2 = 9999, smallestVal3 = 9999;
    foreach (long key in idList.Keys)
    {
        long workingKey = key;
        long workingVal = idList[workingKey];
        if (workingVal < smallestVal1)
        {
            long temp = smallestVal1;
            smallestVal1 = workingVal;
            workingVal = temp;
            temp = leastCommon1;
            leastCommon1 = workingKey;
            workingKey = temp;
        }
        if (workingVal < smallestVal2)
        {
            long temp = smallestVal2;
            smallestVal2 = workingVal;
            workingVal = temp;
            temp = leastCommon2;
            leastCommon2 = workingKey;
            workingKey = temp;
        }
        if (workingVal < smallestVal3)
        {
            smallestVal3 = workingVal;
            leastCommon3 = workingKey;
        }
    }
    endResultP2 = leastCommon1 * leastCommon2 * leastCommon3;
    MessageBox.Show("Least common: " + leastCommon1.ToString() + ", " + leastCommon2.ToString() + ", " + leastCommon3.ToString() + "\nResult: " + endResultP2.ToString());
}