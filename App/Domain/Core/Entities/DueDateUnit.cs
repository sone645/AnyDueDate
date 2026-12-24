using System.ComponentModel.DataAnnotations;
using App.Domain.Core.ObjValues;

namespace App.Domain.Core.Entities {
    public class DueDateUnit {
        [Key]
        public int Id { get; set; }
        [Display(Name = "期限日")]
        public DateTime DueDate { get; set; }
        [Display(Name = "対象者")]
        public TargetUnit TargetUnit { get; set; } = null!;
        /// <summary>DB には CategoryCode 列に番号だけを保存する。</summary>
        [Display(Name = "カテゴリー")]
        public Category Category { get; private set; } = Category.Unspecified;
        /// <summary>カテゴリー内の番号。0 は未指定。名称は各ドメインの派生型から引く。</summary>
        [Display(Name = "サブカテゴリー番号")]
        public short SubCategoryCode { get; private set; }
        [Display(Name = "期限変更")]
        public int? ReplacedById { get; set; }
        public DueDateUnit? ReplacedBy { get; set; }
        /// <summary>原初 DueDateUnit の Id。null の場合は自身が原初。</summary>
        [Display(Name = "原初期限")]
        public int? OriginId { get; set; }
        public DueDateUnit? Origin { get; set; }
        /// <summary>論理削除日時。破棄時は原初と全ての変更版に同じ値を設定する。</summary>
        [Display(Name = "破棄日")]
        public DateTime? DiscardedAt { get; set; }
        [Display(Name = "設置日")]
        public DateTime CreatedAt { get; set; }

        /// <summary>カテゴリーを設定する。サブカテゴリーは未指定になる。</summary>
        public void Classify(Category category) {
            ArgumentNullException.ThrowIfNull(category);
            Category = category;
            SubCategoryCode = 0;
        }

        /// <summary>サブカテゴリーと、それが属するカテゴリーを設定する。</summary>
        public void Classify(SubCategory subCategory) {
            ArgumentNullException.ThrowIfNull(subCategory);
            Category = subCategory.Category;
            SubCategoryCode = subCategory.Code;
        }

        /// <summary>
        /// 期限日だけを変更した新しい版を作り、自身から ReplacedBy でリンクする。
        /// 応用データは原初に紐づいたまま共有されるため複製しない。
        /// </summary>
        public DueDateUnit Replace(DateTime newDueDate, DateTime now) {
            if (ReplacedById is not null || ReplacedBy is not null)
                throw new InvalidOperationException("最新版以外の期限は変更できません");
            if (DiscardedAt is not null)
                throw new InvalidOperationException("破棄済みの期限は変更できません");

            var next = new DueDateUnit {
                DueDate = newDueDate,
                TargetUnit = TargetUnit,
                Category = Category,
                SubCategoryCode = SubCategoryCode,
                OriginId = OriginId ?? Id,
                CreatedAt = now
            };
            ReplacedBy = next;
            return next;
        }
    }
}
