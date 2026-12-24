using App.Domain.Core.Entities;
using App.Domain.Core.ObjValues;
using App.Domain.Retirement.ObjValues;
using App.Extensions;
using App.TestSupport;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace App.Tests.Integration;

/// <summary>テスト専用の応用データ。テンプレート用カテゴリー（未指定）を使う。</summary>
public sealed class TestCategorySubject : Subject {
    public override Category Category => Category.Unspecified;
    public string Note { get; set; } = null!;

    private TestCategorySubject() { }
    public TestCategorySubject(DueDateUnit origin, DateTime now, string note) : base(origin, now) => Note = note;

    protected override SubjectStatus EvaluateStatus(DueDateUnit current, DateTime now) =>
        SubjectStatus.FromProgress(string.IsNullOrEmpty(Note) ? 0 : 1, 1, Note ?? "未入力");
}

public sealed class SubjectTests {
    private static readonly DateTime Now = new(2026, 11, 23);

    private static DueDateUnit NewOrigin(Category? category = null) {
        var origin = new DueDateUnit {
            DueDate = new DateTime(2026, 12, 31),
            TargetUnit = new TargetUnit { pandaid = "P000000001", TargetName = "対象者" },
            CreatedAt = Now
        };
        origin.Classify(category ?? Category.Unspecified);
        return origin;
    }

    private static async Task<int> SeedAsync(SqliteTestDatabase database) {
        await using var context = database.CreateContext();
        var origin = NewOrigin();
        context.Add(new TestCategorySubject(origin, Now, "拡張"));
        await context.SaveChangesAsync();
        return origin.Id;
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void カテゴリー番号が一致しない場合は登録できない() {
        var act = () => new TestCategorySubject(NewOrigin(Category.Retirement), Now, "x");

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task 期限変更後も応用データは原初に紐づいたまま最新版と組で取得できる() {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var originId = await SeedAsync(database);

        await using (var context = database.CreateContext()) {
            var origin = await context.DueDateUnits.Include(u => u.TargetUnit).SingleAsync(u => u.Id == originId);
            var second = origin.Replace(new DateTime(2027, 1, 31), Now);
            await context.SaveChangesAsync();
            second.Replace(new DateTime(2027, 2, 28), Now);
            await context.SaveChangesAsync();
        }

        await using var readContext = database.CreateContext();
        var current = await readContext.QueryCurrent<TestCategorySubject>().SingleAsync();

        current.Subject.OriginUnitId.Should().Be(originId);
        current.Subject.Note.Should().Be("拡張");
        current.Current.DueDate.Should().Be(new DateTime(2027, 2, 28));
        current.Current.OriginId.Should().Be(originId);
        current.Target.pandaid.Should().Be("P000000001");
        current.GetStatus(Now).Phase.Should().Be(SubjectPhase.Completed);
        (await readContext.Set<TestCategorySubject>().CountAsync()).Should().Be(1);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void 変更済み_破棄済み_別系列の期限では状況を取得できない() {
        var origin = NewOrigin();
        var subject = new TestCategorySubject(origin, Now, "x");
        var discarded = NewOrigin();
        var discardedSubject = new TestCategorySubject(discarded, Now, "x");
        discarded.DiscardedAt = Now;

        var other = () => subject.GetStatus(NewOrigin(), Now);
        var removed = () => discardedSubject.GetStatus(discarded, Now);
        subject.GetStatus(origin, Now).Phase.Should().Be(SubjectPhase.Completed);
        origin.Replace(new DateTime(2027, 1, 31), Now);
        var replaced = () => subject.GetStatus(origin, Now);

        other.Should().Throw<InvalidOperationException>();
        removed.Should().Throw<InvalidOperationException>();
        replaced.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task 系列を破棄すると原初と全変更版が論理削除され最新版として取得されない() {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var originId = await SeedAsync(database);
        int latestId;
        await using (var context = database.CreateContext()) {
            var origin = await context.DueDateUnits.Include(u => u.TargetUnit).SingleAsync(u => u.Id == originId);
            var latest = origin.Replace(new DateTime(2027, 1, 31), Now);
            await context.SaveChangesAsync();
            latestId = latest.Id;
        }

        await using var discardContext = database.CreateContext();
        var updated = await discardContext.DiscardSeriesAsync(latestId, Now);

        updated.Should().Be(2);
        (await discardContext.DueDateUnits.CountAsync(u => u.DiscardedAt == Now)).Should().Be(2);
        (await discardContext.QueryCurrent<TestCategorySubject>().AnyAsync()).Should().BeFalse();
        (await discardContext.Set<TestCategorySubject>().CountAsync()).Should().Be(1, "応用データ自体は履歴として残る");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task カテゴリーは番号で保存され静的インスタンスとして復元される() {
        await using var database = await SqliteTestDatabase.CreateAsync();
        int id;
        await using (var context = database.CreateContext()) {
            var unit = NewOrigin();
            unit.Classify(RetirementSubCategory.Standard);
            context.Add(unit);
            await context.SaveChangesAsync();
            id = unit.Id;
        }

        await using var readContext = database.CreateContext();
        var stored = await readContext.Database
            .SqlQuery<short>($"SELECT CategoryCode AS Value FROM DueDateUnits WHERE Id = {id}")
            .SingleAsync();
        var loaded = await readContext.DueDateUnits.SingleAsync(u => u.Id == id);

        stored.Should().Be(Category.Retirement.Code);
        loaded.Category.Should().BeSameAs(Category.Retirement);
        RetirementSubCategory.FromCode(loaded.SubCategoryCode).Should().BeSameAs(RetirementSubCategory.Standard);
        (await readContext.DueDateUnits.CountAsync(u => u.Category == Category.Retirement)).Should().Be(1);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void 変更済みの版は再変更できない() {
        var origin = NewOrigin();
        origin.Replace(new DateTime(2027, 1, 31), Now);

        var act = () => origin.Replace(new DateTime(2027, 2, 28), Now);

        act.Should().Throw<InvalidOperationException>();
    }
}
