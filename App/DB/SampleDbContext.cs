using Microsoft.EntityFrameworkCore;
using App.Domain.Core.Entities;
using App.Domain.Core.ObjValues;
using App.Domain.Retirement.Entities;
using App.Domain.Retirement.ObjValues;
using App.Domain.Shared.Entities;

namespace App.DB {
    public class SampleDbContext : DbContext {
        public SampleDbContext(DbContextOptions options) : base(options) {
        }

        public DbSet<Member> Members { get; set; } = null!;
        public DbSet<DueDateUnit> DueDateUnits { get; set; } = null!;
        public DbSet<TargetUnit> TargetUnits { get; set; } = null!;
        public DbSet<Document> Documents { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            var dueDate = modelBuilder.Entity<DueDateUnit>();
            dueDate.HasOne(unit => unit.ReplacedBy)
                .WithOne()
                .HasForeignKey<DueDateUnit>(unit => unit.ReplacedById)
                .OnDelete(DeleteBehavior.ClientNoAction);

            dueDate.HasOne(unit => unit.TargetUnit)
                .WithMany()
                .OnDelete(DeleteBehavior.ClientNoAction);

            dueDate.Property(unit => unit.Category)
                .HasColumnName("CategoryCode")
                .HasConversion(category => category.Code, code => Category.FromCode(code));

            dueDate.Property(unit => unit.ReplacedById).IsConcurrencyToken();

            dueDate.HasOne(unit => unit.Origin)
                .WithMany()
                .HasForeignKey(unit => unit.OriginId)
                .OnDelete(DeleteBehavior.ClientNoAction);
            dueDate.HasIndex(unit => new { unit.OriginId, unit.ReplacedById, unit.DiscardedAt });

            ConfigureSubjects(modelBuilder);
            ConfigureRetirement(modelBuilder);
            ConfigureDocuments(modelBuilder);
        }

        private static void ConfigureRetirement(ModelBuilder modelBuilder) {
            var subject = modelBuilder.Entity<RetirementSubject>();
            subject.HasMany(s => s.Procedures)
                .WithOne()
                .HasForeignKey("RetirementSubjectId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            subject.HasOne(s => s.Specification)
                .WithOne()
                .HasForeignKey<Specification>(spec => spec.RetirementSubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            var procedure = modelBuilder.Entity<Procedure>();
            procedure.ToTable("Procedures");
            procedure.Property(p => p.ProcedureCode)
                .HasConversion(code => code.Code, code => ProcedureCode.FromCode(code));
            procedure.HasMany(p => p.Documents)
                .WithOne()
                .HasForeignKey("ProcedureId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            var specification = modelBuilder.Entity<Specification>();
            specification.ToTable("Specifications");
            specification.Property(spec => spec.RetirementSubjectId).ValueGeneratedNever();
            specification.HasOne<TargetUnit>()
                .WithMany()
                .HasForeignKey(spec => spec.TargetUnitId)
                .OnDelete(DeleteBehavior.ClientNoAction);
        }

        private static void ConfigureDocuments(ModelBuilder modelBuilder) {
            var document = modelBuilder.Entity<Document>();
            document.Property(d => d.DocumentCode).HasMaxLength(20);
            document.HasIndex(d => d.DocumentCode)
                .IsUnique()
                .HasFilter("[DiscardedAt] IS NULL");

            // 過去の版を参照し続けるため、書類は削除させない
            var procedureDocument = modelBuilder.Entity<ProcedureDocument>();
            procedureDocument.ToTable("ProcedureDocuments");
            procedureDocument.HasOne<Document>()
                .WithMany()
                .HasForeignKey(pd => pd.DocumentId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        /// <summary>
        /// Subject の派生クラス（カテゴリー別の応用データ）を検出し、TPC でマップする。
        /// 本体アセンブリと、派生コンテキスト（テスト用など）のアセンブリを対象にする。
        /// </summary>
        private void ConfigureSubjects(ModelBuilder modelBuilder) {
            var subjectTypes = new[] { typeof(SampleDbContext).Assembly, GetType().Assembly }
                .Distinct()
                .SelectMany(assembly => assembly.GetTypes())
                .Where(type => type.IsClass && !type.IsAbstract && typeof(Subject).IsAssignableFrom(type))
                .ToList();
            if (subjectTypes.Count == 0) {
                return;
            }

            modelBuilder.Entity<Subject>(subject => {
                subject.UseTpcMappingStrategy();
                subject.HasKey(a => a.OriginUnitId);
                subject.Property(a => a.OriginUnitId).ValueGeneratedNever();
                subject.HasOne(a => a.OriginUnit)
                    .WithOne()
                    .HasForeignKey<Subject>(a => a.OriginUnitId)
                    .OnDelete(DeleteBehavior.ClientNoAction);
            });

            foreach (var type in subjectTypes) {
                modelBuilder.Entity(type).ToTable(type.Name + "s");
            }
        }
    }
}
