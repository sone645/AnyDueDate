using System.ComponentModel.DataAnnotations;

namespace App.Domain.Shared.Entities {
    /// <summary>
    /// タスクで扱う書類と、その進捗の基底。各カテゴリーは派生型を自身の集約に置く。
    /// 過去の版を参照し続けるため、書類は版の <see cref="DocumentId"/> で参照する。
    /// </summary>
    public abstract class TrackedDocument {
        public int Id { get; set; }
        [Display(Name = "書類Id")]
        public int DocumentId { get; set; }
        /// <summary>TODO: 状況の表現（§3）に合わせて enum などにする。値は未決定。</summary>
        [Display(Name = "ステータス")]
        public string Status { get; set; } = string.Empty;
    }
}
