using System.ComponentModel.DataAnnotations;

namespace App.Domain.Retirement.Entities {
    /// <summary>
    /// 対象者詳細情報。<see cref="RetirementSubject"/> と主キーを共有する（1:0..1）。
    /// </summary>
    public class Specification {
        /// <summary><see cref="RetirementSubject"/> の主キー（原初 DueDateUnit の Id）</summary>
        [Key]
        public int RetirementSubjectId { get; set; }
        /// <summary>他カテゴリーから参考データとして引けるよう、対象者の Id だけを持つ。</summary>
        [Display(Name = "対象者")]
        public int TargetUnitId { get; set; }
    }
}
