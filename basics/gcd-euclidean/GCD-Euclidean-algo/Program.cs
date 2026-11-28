int GCD(int a, int b)
{
    while (b != 0)
    {
        int remainder = a % b;
        a = b;
        b = remainder;
    }
    return a;
}

Console.WriteLine(GCD(60, 24) + " is GCD for 60 and 24.");
Console.WriteLine(GCD(62, 4) + " is GCD for 62 and 4.");
Console.WriteLine(GCD(4851, 3003) + " is GCD for 4851 and 3003.");