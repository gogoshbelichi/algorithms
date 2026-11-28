IList<string> WordSubsets(string[] toCheckThis, string[] useThis)
{
    var result = new List<string>();
    Dictionary<char, int> comparative = BuildMaxCharMap(useThis);

    foreach (var str in toCheckThis)
    {
        Dictionary<char, int> toCompare = BuildCharMap(str);

        if (IsSubsetWithGreaterOrEqualValues(comparative, toCompare))
        {
            result.Add(str);
        }
    }

    return result;
}

Dictionary<char, int> BuildMaxCharMap(string[] useThis)
{
    var maxCharMap = new Dictionary<char, int>();

    foreach (var word in useThis)
    {
        var currentCharMap = BuildCharMap(word);
        foreach (var kvp in currentCharMap)
        {
            if (!maxCharMap.ContainsKey(kvp.Key))
            {
                maxCharMap[kvp.Key] = kvp.Value;
            }
            else
            {
                maxCharMap[kvp.Key] = Math.Max(maxCharMap[kvp.Key], kvp.Value);
            }
        }
    }

    return maxCharMap;
}

Dictionary<char, int> BuildCharMap(string str)
{
    var charMap = new Dictionary<char, int>();
    foreach (char c in str)
    {
        if (!charMap.ContainsKey(c))
        {
            charMap[c] = 1;
        }
        else
        {
            charMap[c]++;
        }
    }
    return charMap;
}

bool IsSubsetWithGreaterOrEqualValues(Dictionary<char, int> comparative, Dictionary<char, int> toCompare)
{
    foreach (var kvp in comparative)
    {
        if (!toCompare.TryGetValue(kvp.Key, out int value) || value < kvp.Value)
        {
            return false;
        }
    }
    return true;
}

// Тестовые данные
string[] toCheckThis = { "acaac", "cccbb", "aacbb", "caacc", "bcbbb" };
string[] useThis = { "c", "cc", "b" };

IList<string> result = WordSubsets(toCheckThis, useThis);

foreach (var str in result)
{
    Console.WriteLine(str);
}