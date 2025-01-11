IList<string> WordSubsets(string[] toCheckThis, string[] useThis) {
    var result = new List<string>();
    Dictionary<char, int> comparative = CharMap(useThis);
    foreach (var str in toCheckThis)
    {
        Dictionary<char, int> toCompare = StrCharMap(str, comparative);
        
        if (IsSubsetWithGreaterOrEqualValues(comparative, toCompare)) result.Add(str);
        
        /*if (!toCompare.All(kvp => comparative.ContainsKey(kvp.Key) && comparative[kvp.Key] == kvp.Value))
        {
            result.Add(str);
        }*/
        
        /*foreach (var hash in comparative)
        {
            if (!toCompare.TryGetValue(hash.Key, out int value) || value != hash.Value)
            {
                continue;
            }
        }
        result.Add(str);*/
        
    }
    return result;
    //throw new NotImplementedException();
}

Dictionary<char, int> CharMap(string[] useThis)
{
    var charsMap = new Dictionary<char, int>();
    for (int i = 0; i < useThis.Length; i++)
    {
        foreach (char c in useThis[i])
        {
            if (!charsMap.ContainsKey(c))
            {
                charsMap.Add(c, 1);
            }
            else
            {
                charsMap[c]++;
            }
        }
    }
    return charsMap;
}

Dictionary<char, int> StrCharMap(string useThis, Dictionary<char, int> comparative)
{
    var charsMap = new Dictionary<char, int>();
    foreach (char c in useThis)
    {
        if (comparative.ContainsKey(c))
        {
            if (!charsMap.ContainsKey(c))
            {
                charsMap.Add(c, 1);
            }
            else
            {
                charsMap[c]++;
            }
        }
    }
    return charsMap;
}

bool IsSubsetWithGreaterOrEqualValues(Dictionary<char, int> standart, Dictionary<char, int> toCompare)
{
    foreach (var kvp in toCompare)
    {
        // Проверяем, есть ли ключ из dict2 в dict1 и его значение >= значения из dict2
        if (!standart.TryGetValue(kvp.Key, out int value) || value < kvp.Value)
        {
            return false;
        }
    }
    return true;
}

/*bool AreDictionariesEqual(Dictionary<char, int> a, Dictionary<char, int> b)
{
    foreach (var kvp in a)
    {
        if (!b.TryGetValue(kvp.Key, out int value) || kvp.Value != value)
        {
            return false;
        }
    }
    return true;
}*/

string[] toCheckThis = ["acaac", "cccbb", "aacbb", "caacc", "bcbbb"];
string[] useThis = ["c", "cc", "b"];
Dictionary<char, int> test = CharMap(useThis);
foreach (var hash in test)
{
    Console.WriteLine(hash);
}

IList<string> result = WordSubsets(toCheckThis, useThis);
foreach (var str in result)
{
    Console.WriteLine(str);
}

    // foreach (var toCheck in toCheckThis)
    // {
    //     var charsCount = 0;
    //     var usedChecks = 0;
    //     for (int i = 0; i < useThis.Length; i++)
    //     {
    //         foreach (char c in useThis[i])
    //         {
    //             charsCount++;
    //             if (toCheck.Contains(c))
    //             {
    //                 usedChecks++;
    //             }
    //         }
    //     }
    //     if (usedChecks == charsCount)
    //     {
    //         result.Add(toCheck);
    //     }
    // }
    // return result;