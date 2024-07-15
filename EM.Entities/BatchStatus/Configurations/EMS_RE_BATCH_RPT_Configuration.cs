using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.BatchStatus.Configurations
{
    public class EMS_RE_BATCH_RPT_Configuration : EntityTypeConfiguration<EMS_RE_BATCH_RPT>
    {
        public EMS_RE_BATCH_RPT_Configuration()
        {
            ToTable("EMS_RE_BATCH_RPT")
                .HasKey(x => x.ID); 

            //Property Mappings
            Property(e => e.ID)                
                .IsRequired();

            Property(e => e.BATCHNO)
                .IsOptional();

            Property(x => x.PARTICIPANTID)
                .IsOptional();

            Property(x => x.PARTICIPANTNAME)
                .IsOptional();

            Property(x => x.GRANTNUMBER)
                .IsOptional();

            Property(x => x.GRANTTYPE)
                .IsOptional();

            Property(x => x.PLANNAME)
                .IsOptional();
            Property(x => x.REDATE)
                .IsOptional();
            Property(x => x.RULEID)
                .IsOptional();
            Property(x => x.RULELASTMODDATETIME)
                .IsOptional();
            Property(x => x.TAXATIONREDATE)
                .IsOptional();
            Property(x => x.TAXATIONRULEID)
                .IsOptional();
            Property(x => x.TAXATIONLASTMODDATETIME)
                .IsOptional();
            Property(x => x.GRANTDATE)
                .IsOptional();
            Property(x => x.GRANTHOLDING)
                 .IsOptional();
            Property(x => x.BIRTHDATE)
                 .IsOptional();
            Property(x => x.AGE)
                 .IsOptional();
            Property(x => x.HIREDATE)
                  .IsOptional();
            Property(x => x.EXPERIENCE)
                  .IsOptional();
            Property(x => x.PARTICIPANTREDATE)
                  .IsOptional();
            Property(x => x.PARTICIPANTTAXATIONREDATE)
                .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE1)
                .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE2)
               .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE3)
               .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE4)
                .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE5)
                .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE6)
                .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE7)
                .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE8)
                .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE9)
               .IsOptional();
            Property(x => x.PARTICIPANTATTRIBUTE10)
                .IsOptional();

            Property(x => x.MOREPARTICIPANTATTRIBUTES)
                .IsOptional();

            HasRequired(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .WithMany(u => u.EMS_RE_BATCH_RPT)
                .HasForeignKey(x => x.BATCHNO)
                .WillCascadeOnDelete(true);
        }
    }
}
