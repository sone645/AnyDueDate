using App.Domain.Core.Entities;
using App.Domain.Retirement.Entities;
using App.Domain.Retirement.ObjValues;
using App.Domain.Shared.Entities;
using App.TestSupport;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace App.Tests.Integration;

public sealed class RetirementSubjectPersistenceTests {
    private static readonly DateTime Now = new(2026, 12, 24);

    [Fact]
    [Trait("Category", "Integration")]
    public async Task 手続き_書類_対象者詳細を保存して復元できる() {
        await using var database = await SqliteTestDatabase.CreateAsync();
        int originId;
        await using (var context = database.CreateContext()) {
            var document = new Document { DocumentCode = "D001", Name = "退職届" };
            var origin = new DueDateUnit {
                DueDate = new DateTime(2027, 1, 31),
                TargetUnit = new TargetUnit { pandaid = "P000000001" },
                CreatedAt = Now
            };
            origin.Classify(RetirementSubCategory.Standard);
            context.AddRange(document, origin);
            await context.SaveChangesAsync();

            var subject = new RetirementSubject(origin, Now) {
                Specification = new Specification { TargetUnitId = origin.TargetUnit.Id }
            };
            var procedure = new Procedure(ProcedureCode.HealthInsurance);
            procedure.Documents.Add(new ProcedureDocument { DocumentId = document.Id });
            subject.Procedures.Add(procedure);
            context.Add(subject);
            await context.SaveChangesAsync();
            originId = origin.Id;
        }

        await using var readContext = database.CreateContext();
        var loaded = await readContext.Set<RetirementSubject>()
            .Include(s => s.Procedures).ThenInclude(p => p.Documents)
            .Include(s => s.Specification)
            .SingleAsync(s => s.OriginUnitId == originId);

        loaded.Procedures.Single().ProcedureCode.Should().BeSameAs(ProcedureCode.HealthInsurance);
        loaded.Procedures.Single().Documents.Should().ContainSingle();
        loaded.Specification!.RetirementSubjectId.Should().Be(originId);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task 同じ書類コードの未破棄の版は1件だけ() {
        await using var database = await SqliteTestDatabase.CreateAsync();
        await using var context = database.CreateContext();
        context.AddRange(
            new Document { DocumentCode = "D001", Name = "旧版", DiscardedAt = Now },
            new Document { DocumentCode = "D001", Name = "新版" });
        await context.SaveChangesAsync();

        context.Add(new Document { DocumentCode = "D001", Name = "重複" });
        var act = () => context.SaveChangesAsync();

        await act.Should().ThrowAsync<DbUpdateException>();
    }
}
