using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using App.Domain.Core.ObjValues;

namespace App.Domain.Core.Entities {
    /// <summary>
    /// 応用データ（カテゴリー別機能用の拡張データ）の基底。
    /// ※ "Subject" はカテゴリー別機能で扱う「応用データ」を指す。
    /// 原初の <see cref="DueDateUnit"/> と主キーを共有し（1:0..1）、期限変更後の版とも共有される。
    /// 派生クラスはカテゴリーごとに独立したテーブル（TPC）にマップされる。
    /// </summary>
    public abstract class Subject {
        /// <summary>原初 DueDateUnit の Id（期限変更後も不変）</summary>
        [Key]
        public int OriginUnitId { get; private set; }
        public DueDateUnit OriginUnit { get; private set; } = null!;

        /// <summary>この応用データ型が対応するカテゴリー（型ごとに固定・DB非マップ）</summary>
        [NotMapped]
        public abstract Category Category { get; }

        [Display(Name = "登録日")]
        public DateTime CreatedAt { get; private set; }

        /// <summary>EF Core 用</summary>
        protected Subject() { }

        protected Subject(DueDateUnit origin, DateTime now) {
            ArgumentNullException.ThrowIfNull(origin);
            if (origin.OriginId is not null || origin.ReplacedById is not null)
                throw new InvalidOperationException("応用データは原初の DueDateUnit にのみ登録できます");
            if (origin.DiscardedAt is not null)
                throw new InvalidOperationException("破棄済みの DueDateUnit には応用データを登録できません");
            if (origin.Category != Category)
                throw new InvalidOperationException(
                    $"{GetType().Name} はカテゴリー「{Category}」用です（指定: {origin.Category}）");

            OriginUnit = origin;   // OriginUnitId は保存時にナビゲーションから設定される
            CreatedAt = now;
        }

        /// <summary>最新の期限版をもとにタスク状況を返す。</summary>
        public SubjectStatus GetStatus(DueDateUnit current, DateTime now) {
            ArgumentNullException.ThrowIfNull(current);
            if (current.ReplacedById is not null || current.ReplacedBy is not null)
                throw new InvalidOperationException("最新版の期限を指定してください");
            if (current.DiscardedAt is not null)
                throw new InvalidOperationException("破棄済みの期限の状況は取得できません");
            if (!BelongsToThis(current))
                throw new InvalidOperationException("この応用データに属さない期限です");

            return EvaluateStatus(current, now);
        }

        /// <summary>カテゴリー固有の状況判定。前提条件は <see cref="GetStatus"/> で検証済み。</summary>
        protected abstract SubjectStatus EvaluateStatus(DueDateUnit current, DateTime now);

        // 未保存の間は Id が 0 で区別できないため、参照の一致でのみ判定する
        private bool BelongsToThis(DueDateUnit current) =>
            ReferenceEquals(current, OriginUnit)
            || (OriginUnitId != 0 && (current.OriginId ?? current.Id) == OriginUnitId);
    }
}
