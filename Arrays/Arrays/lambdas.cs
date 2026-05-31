int[] numbers = { 12, 3, 24, 5, 16 };

27

var squares = numbers.Select(x => x * x);
Console.WriteLine(string.Join(", ", squares));

Action<string> greet = name =>
{
    string greeting = $"Hello it is me: {name}";
    Console.WriteLine(greeting);
};
greet("Isa");

Action line = () => Console.WriteLine();
line();

Func<int, int, bool> testForEquality = (x, y) =>x ==y;
bool result = testForEquality(5, 5);
Console.WriteLine(result);