using FindMissingNumber;
using Microsoft.Extensions.DependencyInjection;

namespace MissingNumberApp.Tests
{
    public class MissingNumberFinderTests
    {
        private static ServiceProvider BuildProvider<TFinder>()
            where TFinder : class, IMissingNumberFinder
        {
            var services = new ServiceCollection()
                .AddSingleton<IMissingNumberFinder, TFinder>()
                .BuildServiceProvider();

            return services;
        }

        public static IEnumerable<object[]> testData() =>
            new List<object[]>
            {
            new object[] { new[] { 1, 2, 4 }, 3 },
            };

        [Theory]
        [MemberData(nameof(testData))]
        public void MissingNumberFinder_FindsMissing(int[] input, int expected)
        {
            using var provider = BuildProvider<MissingNumberFinder>();
            var finder = provider.GetRequiredService<IMissingNumberFinder>();

            var result = finder.Find(input);

            Assert.Equal(expected, result);
        }


    }

}