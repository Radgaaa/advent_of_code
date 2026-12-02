using Xunit;
using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests
{
    public class Day02Tests
    {
        private readonly Day02 _sut = new Day02();

        [Theory]
        [InlineData("obbvb", "16")]
        [InlineData("roygbv", "11")]
        [InlineData("vbgyor", "30")]
        [InlineData("vvvvvv", "35")]
        public void SolvePt1_ReturnsExpectedResult_OnExampleInput(string program, string expected)
        {
            string result = _sut.SolvePt1(program);

            Assert.Equal(expected, result);
        }
    }
}