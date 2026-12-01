using Xunit;
using AdventOfCode2026.Days;

namespace AdventOfCode2026.Tests
{
    public class Day01Tests
    {
        private readonly Day01 _sut = new Day01();

        [Fact]
        public void SolvePt1_ReturnsExpectedResult_OnExampleInput()
        {
            string example = "57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76";

            string result = _sut.SolvePt1(example);

            Assert.Equal("186276", result);
        }
    }
}