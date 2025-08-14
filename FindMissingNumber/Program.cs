using FindMissingNumber;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddSingleton<IMissingNumberFinder, MissingNumberFinder>();

var provider = services.BuildServiceProvider();
var finder = provider.GetRequiredService<IMissingNumberFinder>();

Console.WriteLine("pls type ur number list 0..n with one missing(ie. 4 5 7 or [1,2,4]):");
var input = Console.ReadLine() ?? string.Empty;

int[] nums = input
    .Split(new[] { ' ', ',', '[', ']' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();

int missing = finder.Find(nums);
Console.WriteLine($"Missing number: {missing}");
