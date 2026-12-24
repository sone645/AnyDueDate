using App.Domain.Core.Entities;
using App.Domain.Core.ObjValues;
using App.Domain.Retirement.Entities;
using App.Domain.Retirement.ObjValues;
using FluentAssertions;

namespace App.Tests.Unit;

public sealed class RetirementSubjectTests {
    [Fact]
    [Trait("Category", "Unit")]
    public void 完了にすると状況が未着手から完了に変わる() {
        var now = new DateTime(2026, 12, 1);
        var unit = new DueDateUnit();
        unit.Classify(RetirementSubCategory.Standard);
        var subject = new RetirementSubject(unit, now);

        subject.GetStatus(unit, now).Phase.Should().Be(SubjectPhase.NotStarted);
        subject.Complete();

        subject.GetStatus(unit, now).Phase.Should().Be(SubjectPhase.Completed);
    }
}
