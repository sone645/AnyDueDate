namespace App.Domain.Core.ObjValues {
    /// <summary>応用データのタスク状況。DB には保存せず、都度算出する。</summary>
    public sealed class SubjectStatus {
        public SubjectPhase Phase { get; }
        /// <summary>画面表示用の文言</summary>
        public string Label { get; }
        public int CompletedCount { get; }
        public int TotalCount { get; }
        /// <summary>進捗率（0～1）。全数が 0 の場合は 0。</summary>
        public double ProgressRate => TotalCount == 0 ? 0 : (double)CompletedCount / TotalCount;

        /// <summary>段階と件数の整合は、カテゴリーごとの判定に委ねるため検証しない。</summary>
        public SubjectStatus(SubjectPhase phase, string label, int completedCount, int totalCount) {
            if (!Enum.IsDefined(phase))
                throw new ArgumentOutOfRangeException(nameof(phase), phase, "未定義の段階です");
            ArgumentException.ThrowIfNullOrWhiteSpace(label);
            ArgumentOutOfRangeException.ThrowIfNegative(totalCount);
            ArgumentOutOfRangeException.ThrowIfNegative(completedCount);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(completedCount, totalCount);

            Phase = phase;
            Label = label;
            CompletedCount = completedCount;
            TotalCount = totalCount;
        }

        /// <summary>進捗から段階を判定する。完了 0 件は未着手、全件完了は完了、それ以外は進行中。</summary>
        public static SubjectStatus FromProgress(int completedCount, int totalCount, string label) {
            var phase = completedCount == 0 ? SubjectPhase.NotStarted
                : completedCount == totalCount ? SubjectPhase.Completed
                : SubjectPhase.InProgress;
            return new SubjectStatus(phase, label, completedCount, totalCount);
        }
    }
}
