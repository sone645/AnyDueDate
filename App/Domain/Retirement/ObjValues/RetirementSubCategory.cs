using App.Domain.Core.ObjValues;

namespace App.Domain.Retirement.ObjValues {
    /// <summary>退職手続きカテゴリーのサブカテゴリー。</summary>
    public sealed record RetirementSubCategory : SubCategory {
        public static readonly RetirementSubCategory Standard = new(1, "標準手続き");

        public static IReadOnlyList<RetirementSubCategory> All { get; } = [Standard];

        private RetirementSubCategory(short code, string name, string? description = null)
            : base(Category.Retirement, code, name, description) {
        }

        /// <returns>番号 0（未指定）の場合は null</returns>
        public static RetirementSubCategory? FromCode(short code) =>
            code == 0
                ? null
                : All.SingleOrDefault(subCategory => subCategory.Code == code)
                    ?? throw new ArgumentOutOfRangeException(nameof(code), code, "未定義のサブカテゴリーです");
    }
}
