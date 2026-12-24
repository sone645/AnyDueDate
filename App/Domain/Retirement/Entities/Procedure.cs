using System.ComponentModel.DataAnnotations;
using App.Domain.Retirement.ObjValues;

namespace App.Domain.Retirement.Entities {
    /// <summary>退職手続きを構成する個々の手続き。<see cref="RetirementSubject"/> の集約に属する。</summary>
    public sealed class Procedure {
        public int Id { get; private set; }
        /// <summary>DB には ProcedureCode 列に番号だけを保存する。</summary>
        [Display(Name = "手続き")]
        public ProcedureCode ProcedureCode { get; private set; } = null!;
        [Display(Name = "書類一覧")]
        public IList<ProcedureDocument> Documents { get; private set; } = new List<ProcedureDocument>();

        /// <summary>EF Core 用</summary>
        private Procedure() { }

        public Procedure(ProcedureCode procedureCode) {
            ArgumentNullException.ThrowIfNull(procedureCode);
            ProcedureCode = procedureCode;
        }
    }
}
