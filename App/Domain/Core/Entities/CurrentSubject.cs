using App.Domain.Core.ObjValues;

namespace App.Domain.Core.Entities {
    /// <summary>応用データと、その最新（未変更・未破棄）の期限・対象者の組。</summary>
    public sealed class CurrentSubject<TSubject> where TSubject : Subject {
        public required TSubject Subject { get; init; }
        public required DueDateUnit Current { get; init; }
        public required TargetUnit Target { get; init; }

        /// <summary>タスク状況を返す。DB クエリには変換できないため、取得後に呼び出すこと。</summary>
        public SubjectStatus GetStatus(DateTime now) => Subject.GetStatus(Current, now);
    }
}
