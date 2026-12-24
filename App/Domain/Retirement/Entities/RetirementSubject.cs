using App.Domain.Core.Entities;
using App.Domain.Core.ObjValues;

namespace App.Domain.Retirement.Entities {
    /// <summary>退職手続きの応用データ。</summary>
    public sealed class RetirementSubject : Subject {
        public override Category Category => Category.Retirement;

        /// <summary>仮の項目。固有の項目と状況の判定ルールが決まったら見直す。</summary>
        public bool IsCompleted { get; private set; }

        /// <summary>EF Core 用</summary>
        private RetirementSubject() { }

        public RetirementSubject(DueDateUnit origin, DateTime now) : base(origin, now) { }

        public void Complete() => IsCompleted = true;

        protected override SubjectStatus EvaluateStatus(DueDateUnit current, DateTime now) =>
            SubjectStatus.FromProgress(IsCompleted ? 1 : 0, 1, IsCompleted ? "手続き完了" : "手続き未完了");

        public IList<Procedure> Procedures { get; private set; } = new List<Procedure>();

        /// <summary>対象者詳細情報。基本データの作成時には無くてもよい。</summary>
        public Specification? Specification { get; set; }
    }
}
