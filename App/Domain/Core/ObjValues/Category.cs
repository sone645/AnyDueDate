namespace App.Domain.Core.ObjValues {
    /// <summary>
    /// タスクのカテゴリー。定義はコード上の静的インスタンスのみで、DB には <see cref="Code"/> だけを保存する。
    /// </summary>
    public sealed record Category {
        /// <summary>カテゴリー別処理のテンプレート（基底）用。具体的な業務カテゴリーではない。</summary>
        public static readonly Category Unspecified = new(0, "未指定", "カテゴリー別処理のテンプレート用");
        public static readonly Category Retirement = new(1, "退職手続き");

        public static IReadOnlyList<Category> All { get; } = [Unspecified, Retirement];

        public short Code { get; }
        public string Name { get; }
        public string? Description { get; }

        private Category(short code, string name, string? description = null) {
            Code = code;
            Name = name;
            Description = description;
        }

        public static Category FromCode(short code) =>
            All.SingleOrDefault(category => category.Code == code)
            ?? throw new ArgumentOutOfRangeException(nameof(code), code, "未定義のカテゴリーです");

        public override string ToString() => Name;
    }
}
