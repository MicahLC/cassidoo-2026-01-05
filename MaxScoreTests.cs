using FluentAssertions;

namespace MaxScore
{
    [TestClass]
    public sealed class MaxScoreTests
    {
        [TestMethod]
        public void TestExamplesFromEmail()
        {
            MaxScore.MaxScoreWithOneReset([2, -1, 2, -5, 2, 2]).Should().Be(4);
            MaxScore.MaxScoreWithOneReset([4, -10, 3, 2, -1, 6]).Should().Be(10);
            MaxScore.MaxScoreWithOneReset([-50, -2, -3]).Should().Be(0);
        }

        [TestMethod]
        public void TestNoReset()
        {
            MaxScore.MaxScoreWithOneReset([1, 2, 3]).Should().Be(6);
        }

        [TestMethod]
        public void TestImmediateReset()
        {
            MaxScore.MaxScoreWithOneReset([-1, 2, 3]).Should().Be(5);
        }
    }
}
