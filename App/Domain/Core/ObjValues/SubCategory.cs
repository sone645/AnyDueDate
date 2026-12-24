namespace App.Domain.Core.ObjValues {
    /// <summary>
    /// タスクのサブカテゴリーの基底型。定義は各ドメインの派生型の静的インスタンスのみで、
    /// DB には <see cref="Code"/> だけを保存する。番号はカテゴリーごとに採番し、0 は未指定を表す。
    /// </summary>
    public abstract record SubCategory {
        public Category Category { get; }
        public short Code { get; }
        public string Name { get; }
        public string? Description { get; }

        protected SubCategory(Category category, short code, string name, string? description = null) {
            ArgumentNullException.ThrowIfNull(category);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(code);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            Category = category;
            Code = code;
            Name = name;
            Description = description;
        }

        public sealed override string ToString() => Name;
    }
}
