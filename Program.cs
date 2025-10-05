var r1 = new RomanNumber();
var r2 = new RomanNumber(96);
var r3 = new RomanNumber("-XIII");

Console.WriteLine("конструкторы");
Console.WriteLine($"new RomanNumber() = {r1}");
Console.WriteLine($"new RomanNumber(96) = {r2}");
Console.WriteLine($"new RomanNumber(\"-XIII\") = {r3}");

Console.WriteLine("\nполучение значения");
Console.WriteLine($"r2.Value = {r2.Value}");
Console.WriteLine($"r2.RomanValue = {r2.RomanValue}");

Console.WriteLine("\nарифметические операции");
Console.WriteLine($"{r2} + {r3} = {r2+r3}");
Console.WriteLine($"{r2} - {r3} = {r2-r3}");
Console.WriteLine($"{r2} * {r3} = {r2*r3}");
Console.WriteLine($"{r2} / {r3} = {r2/r3}");

Console.WriteLine("\nсравнения");
Console.WriteLine($"{r2} == {r3} : {r2==r3}");
Console.WriteLine($"{r2} != {r3} : {r2!=r3}");
Console.WriteLine($"{r2} > {r3} : {r2>r3}");
Console.WriteLine($"{r2} < {r3} : {r2<r3}");
Console.WriteLine($"{r2} >= {r3} : {r2>=r3}");
Console.WriteLine($"{r2} <= {r3} : {r2<=r3}");

Console.WriteLine($"\nr1.Equals(r2) = {r1.Equals(r2)}");
Console.WriteLine($"r1.Equals(0) = {r1.Equals(0)}");

Console.WriteLine($"\nr2.GetHashCode() = {r2.GetHashCode()}");
Console.WriteLine($"r2.ToString() = {r2.ToString()}");

Console.WriteLine($"\nRomanNumber.IntToRoman(6) = {RomanNumber.IntToRoman(6)}");
Console.WriteLine($"RomanNumber.RomanToInt(\"VI\") = {RomanNumber.RomanToInt("VI")}");
