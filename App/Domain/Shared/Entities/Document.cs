using System.ComponentModel.DataAnnotations;

namespace App.Domain.Shared.Entities {
    /// <summary>
    /// 書類のマスタ。同じ <see cref="DocumentCode"/> で名称やファイル名が変わる場合は、新しい版（行）を追加する。
    /// 未破棄の版は <see cref="DocumentCode"/> ごとに1件だけ。
    /// </summary>
    public class Document {
        public int Id { get; set; }
        [Display(Name = "書類コード")]
        public string DocumentCode { get; set; } = null!;
        [Display(Name = "書類名称")]
        public string Name { get; set; } = string.Empty;
        [Display(Name = "書類ファイル名")]
        public string Filename { get; set; } = string.Empty;
        /// <summary>論理削除日時。null の版が現行版。</summary>
        [Display(Name = "破棄日")]
        public DateTime? DiscardedAt { get; set; }
    }

}
