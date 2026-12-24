using App.Domain.Core.Entities;
using App.Domain.Core.ObjValues;
using App.Domain.Retirement.ObjValues;
using FluentAssertions;

namespace App.Tests.Unit;

public sealed class SubCategoryTests {
    [Fact]
    [Trait("Category", "Unit")]
    public void 分類はカテゴリーとサブカテゴリー番号を同時に設定し期限変更後も引き継ぐ() {
        var unit = new DueDateUnit();

        unit.Classify(RetirementSubCategory.Standard);
        var next = unit.Replace(new DateTime(2027, 1, 31), new DateTime(2026, 12, 1));

        next.Category.Should().Be(Category.Retirement);
        next.SubCategoryCode.Should().Be(RetirementSubCategory.Standard.Code);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void カテゴリーだけを設定するとサブカテゴリーは未指定になる() {
        var unit = new DueDateUnit();
        unit.Classify(RetirementSubCategory.Standard);

        unit.Classify(Category.Unspecified);

        unit.Category.Should().Be(Category.Unspecified);
        unit.SubCategoryCode.Should().Be(0);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void 番号0は未指定で未定義の番号は例外になる() {
        RetirementSubCategory.FromCode(0).Should().BeNull();
        var act = () => RetirementSubCategory.FromCode(2);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
