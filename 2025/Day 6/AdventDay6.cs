void AdventDay6()
{
    var rawFile = File.ReadAllLines(@"Input.txt");
    //Input is absolute nonsense, what the hell, cephalopods?
    //Problem isn't hard, it's just 99% focused on string parsing.
    //Part 1:
    //It's math problems arranged in columns. Operands vertically with the operators in the final row.
    //Perform all operations column by column based on that data.
    List<List<string>> homework = new List<List<string>>();
    //Gonna do something a little silly to parse it a little more cleanly.
    string[] operators = rawFile[rawFile.Length - 1].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
    int numProblems = operators.Length;
    for (int i = 0; i < rawFile.Length - 1; i++)
    {
        string[] nums = rawFile[i].Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
        List<string> numList = new List<string>();
        foreach (string s in nums)
        {
            numList.Add(s);
        }
        homework.Add(numList);
    }
    //Now the reason I did that is that I'm not assuming that each row has the same number of values.
    //i.e. one column may be missing an entry.
    //But now that we're through that parsing, easy next step:
    //Iterate column by column, performing the operations as we go.
    long totalProblemSum = 0;
    for (int col = 0; col < numProblems; col++)
    {
        //There are up to 4 operands per problem.
        //Set the default based on whether we're doing addition or multiplication.
        int defaultVal = operators[col] == "+" ? 0 : 1;
        long operand1 = defaultVal, operand2 = defaultVal, operand3 = defaultVal, operand4 = defaultVal;
        for (int row = 0; row < homework.Count; row++)
        {
            if (col < homework[row].Count)
            {
                switch (row)
                {
                    case 0:
                    {
                        operand1 = long.Parse(homework[row][col]);
                        break;
                    }
                    case 1:
                    {
                        operand2 = long.Parse(homework[row][col]);
                        break;
                    }
                    case 2:
                    {
                        operand3 = long.Parse(homework[row][col]);
                        break;
                    }
                    case 3:
                    {
                        operand4 = long.Parse(homework[row][col]);
                        break;
                    }
                }
            }
        }
        switch (operators[col])
        {
            case "+":
            {
                totalProblemSum += (operand1 + operand2 + operand3 + operand4);
                break;
            }
            case "*":
            {
                totalProblemSum += (operand1 * operand2 * operand3 * operand4);
                break;
            }
        }
    }
    MessageBox.Show("Part 1: " + totalProblemSum.ToString());
    //Part 2:
    //Giving cephalopods intelligence was a god damn mistake.
    //Math problems are read in right to left, with operands arranged vertically top to bottom. Operands are in blocks.
    //i.e. the following problem:
    /// 64
    /// 23
    /// 314
    /// +
    //is operated as 4 + 431 + 623 = 1058.
    //So chuck out basically all of the previous parsing except for the operators.
    //New plan: Each string is guaranteed to be the same character length. Let's iterate backwards, piece by piece.
    long cephalopodSum = 0;
    for (int i = rawFile[0].Length - 1, col = operators.Length - 1; i >= 0; col--)
    {
        //Once again grab the default operator and initialize as needed. This is more important now since we actually may not use all four now.
        int defaultVal = operators[col] == "+" ? 0 : 1;
        long operand1 = defaultVal, operand2 = defaultVal, operand3 = defaultVal, operand4 = defaultVal;
        //Iterate char by char, right to left, building a value from top to bottom based on non-space characters.
        //We are done building operands when all four slots for operands are spaces.
        bool building = true;
        int operandNum = 0;
        while (building)
        {
            string runningOperand = "";
            for (int row = 0; row < rawFile.Length - 1; row++)
            {
                if (rawFile[row][i] != ' ')
                {
                    runningOperand += rawFile[row][i];
                }
            }
            if (runningOperand == "")
            {
                building = false;
            }
            else
            {
                switch (operandNum)
                {

                    case 0:
                    {
                        operand1 = long.Parse(runningOperand);
                        break;
                    }
                    case 1:
                    {
                        operand2 = long.Parse(runningOperand);
                        break;
                    }
                    case 2:
                    {
                        operand3 = long.Parse(runningOperand);
                        break;
                    }
                    case 3:
                    {
                        operand4 = long.Parse(runningOperand);
                        break;
                    }
                }
            }
            i--;
            operandNum++;
            if (i < 0)
            {
                break;
            }
        }
        switch (operators[col])
        {
            case "+":
            {
                cephalopodSum += (operand1 + operand2 + operand3 + operand4);
                break;
            }
            case "*":
            {
                cephalopodSum += (operand1 * operand2 * operand3 * operand4);
                break;
            }
        }
    }
    MessageBox.Show("Part 2: " + cephalopodSum.ToString());
}