using System.Reflection;
using System.Runtime.InteropServices;

var version = Assembly.GetExecutingAssembly()
    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
    ?.InformationalVersion ?? "unknown";

Console.WriteLine($"DiceRoller {version}");
Console.WriteLine(RuntimeInformation.OSDescription);
Console.WriteLine(RuntimeInformation.ProcessArchitecture);

if (args.Contains("--version"))
{
    return;
}

Console.WriteLine("Press ENTER to roll the dice.");
Console.ReadLine();

int a = Random.Shared.Next(1, 7);
int b = Random.Shared.Next(1, 7);
Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine("Press ENTER to exit.");
Console.ReadLine();
