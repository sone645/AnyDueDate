using App.Domain.Core.ObjValues;
using FluentAssertions;

namespace App.Tests.Unit;

public sealed class SubjectStatusTests {
    [Theory]
    [InlineData(0, 3, SubjectPhase.NotStarted)]
    [InlineData(1, 3, SubjectPhase.InProgress)]
    [InlineData(3, 3, SubjectPhase.Completed)]
    [InlineData(0, 0, SubjectPhase.NotStarted)]
    [Trait("Category", "Unit")]
    public void 進捗から段階を判定する(int completed, int total, SubjectPhase expected) {
        SubjectStatus.FromProgress(completed, total, "状況").Phase.Should().Be(expected);
    }

    [Theory]
    [InlineData("", 0, 1)]
    [InlineData("状況", -1, 1)]
    [InlineData("状況", 0, -1)]
    [InlineData("状況", 2, 1)]
    [Trait("Category", "Unit")]
    public void 空の文言や不正な件数は受け付けない(string label, int completed, int total) {
        var act = () => SubjectStatus.FromProgress(completed, total, label);

        act.Should().Throw<ArgumentException>();
    }
}
