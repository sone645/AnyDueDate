namespace App.Domain.Retirement.ObjValues {
    /// <summary>
    /// 退職手続きを構成する手続きの種類。定義はコード上の静的インスタンスのみで、DB には <see cref="Code"/> だけを保存する。
    /// おそらく表示する順番に影響するので、この並びでいいか【要確認】
    /// </summary>
    public sealed record ProcedureCode {
        public static readonly ProcedureCode InternalProcedure = new(1, "社内手続き");
        public static readonly ProcedureCode DCPlan = new(2, "DC（確定拠出年金）");
        public static readonly ProcedureCode EmploymentInsurance = new(3, "雇用保険");
        public static readonly ProcedureCode HealthInsurance = new(4, "健康保険");
        public static readonly ProcedureCode Salary = new(5, "給与");

        public static IReadOnlyList<ProcedureCode> All { get; } = [InternalProcedure, DCPlan, EmploymentInsurance, HealthInsurance, Salary];

        public short Code { get; }
        public string Name { get; }

        private ProcedureCode(short code, string name) {
            Code = code;
            Name = name;
        }

        public static ProcedureCode FromCode(short code) =>
            All.SingleOrDefault(procedure => procedure.Code == code)
            ?? throw new ArgumentOutOfRangeException(nameof(code), code, "未定義の手続きです");

        public override string ToString() => Name;
    }
}
