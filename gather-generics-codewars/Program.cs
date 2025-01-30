var list = GatherGenerics();
foreach (var g in list)
{
    Console.WriteLine(g);
}

List<BaseValue> GatherGenerics()
{
    var parsers = new List<IParser<BaseValue>>();
    parsers.Add(new ParserTypeA());
    parsers.Add(new ParserTypeB());
    var values = ParserClient.ParseString("Parse me!", parsers);
    return values;
}

interface IParser<out T>
{
    T Parse(string value);
}

class BaseValue {}

class ValueTypeA : BaseValue {}

class ValueTypeB : BaseValue {}

class ParserTypeA : IParser<ValueTypeA>
{
    public ValueTypeA Parse(string value)
        => new ValueTypeA();
}

class ParserTypeB : IParser<ValueTypeB>
{
    public ValueTypeB Parse(string value)
        => new ValueTypeB();
}

class ParserClient
{
    public static List<BaseValue> ParseString(string str, List<IParser<BaseValue>> parsers)
    {
        // produce a list of values, one for each parser
        return parsers.Select(parser => parser.Parse(str)).ToList();
    }
}