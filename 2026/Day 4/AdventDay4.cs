public void EstablishColorMap(ref Dictionary<char, byte> colorMap)
{
    //Each color is assigned a bit for bitmasking columns of characters later.
    //? gets a fully on byte so it matches with everything.
    colorMap.Add('r', 0b000001);
    colorMap.Add('o', 0b000010);
    colorMap.Add('y', 0b000100);
    colorMap.Add('g', 0b001000);
    colorMap.Add('b', 0b010000);
    colorMap.Add('v', 0b100000);
    colorMap.Add('?', 0b111111);
}

public int GetBarcodeLoopLength(string barcode, ref Dictionary<char, byte> colorMap)
{
    int substringLength = 0;
    while (substringLength < barcode.Length)
    {
        substringLength++;
        List<string> splitBarcodes = new List<string>();
        for (int i = 0; i < barcode.Length; i += substringLength)
        {
            int length = Math.Min(substringLength, barcode.Length - i);
            splitBarcodes.Add(barcode.Substring(i, length));
        }
        int firstStringCount = splitBarcodes[0].Length;
        int lastStringCount = splitBarcodes[splitBarcodes.Count - 1].Length;
        if (lastStringCount != firstStringCount)
        {
            int fillerNeeded = firstStringCount - lastStringCount;
            for (int i = 0; i < fillerNeeded; i++)
            {
                splitBarcodes[splitBarcodes.Count - 1] += "?";
            }
        }
        List<byte[]> splitArrays = new List<byte[]>();
        foreach (string str in splitBarcodes)
        {
            char[] chars = str.ToArray();
            byte[] bytes = new byte[chars.Length];
            for (int i = 0; i < chars.Length; i++)
            {
                bytes[i] = colorMap[chars[i]];
            }
            splitArrays.Add(bytes);
        }
        //Run the comparison
        byte sum = 0b111111;
        for (int i = 0; i < splitArrays[0].Length; i++)
        {
            foreach (byte[] bytes in splitArrays)
            {
                sum &= bytes[i];
            }
            if (sum == 0)
            {
                break;
            }
            else
            {
                //reset for the next character check
                sum = 0b111111;
            }
        }
        if (sum != 0)
            break;
    }
    return substringLength;
}

private void Advent2026_Day4()
{
    //Input contains a list of damaged barcodes. Barcodes are an ordered list containing any number of six colors - r, o, y, g, b, v
    //Some characters are damaged and cannot be read - these are represented by '?'.
    //The goal for some reason is to find the shortest loops in each barcode such that you can provide the printer with a set of instructions - 
    //one character per instruction - that can be looped to recreate the sequence (with the length cut off for future repeats).
    //Example - the code "rgbrgbrgbr" can be reproduced with three instructions - "rgb" - looped until the final "gb" are cut off. The answer for this barcode is 3.
    //? is a wildcard and can be replaced with any character that will help make the shortest loop.
    var rawFile = File.ReadAllLines(@"Input.txt");
    List<string> barcodes = new List<string>();
    //Part 1: Each line of the file is its own distinct barcode.
    foreach(var line in rawFile)
    {
        barcodes.Add(line);
    }
    long runningCountPart1 = 0;
    Dictionary<char, byte> colorMap = new Dictionary<char, byte>();
    EstablishColorMap(ref colorMap);
    foreach (string barcode in barcodes)
    {
        runningCountPart1 += GetBarcodeLoopLength(barcode, ref colorMap);
    }
    //Part 2: My bad, it's actually one REALLY long barcode.
    string bigAssBarcode = "";
    foreach (var barcode in barcodes)
    {
        bigAssBarcode += barcode;
    }
    long runningCountPart2 = GetBarcodeLoopLength(bigAssBarcode, ref colorMap);
    MessageBox.Show("Part 1: " + runningCountPart1.ToString() + "\nPart 2: " + runningCountPart2.ToString());
}