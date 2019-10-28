using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_BROKER_Configuration : EntityTypeConfiguration<EMS_BROKER>
    {
        public EMS_BROKER_Configuration()
        {
            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CORPORATEBROKERAGEID)
                .HasPrecision(38, 0);

            
                Property(e => e.CORPORATEORBRANCHFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CENTRALREGISTRATIONDEPOSITNBR)
                .IsUnicode(false);

            
                Property(e => e.MPIDNUMBER)
                .IsUnicode(false);

            
                Property(e => e.DTCNUMBER)
                .IsUnicode(false);

            
                Property(e => e.BRANCHNUMBER)
                .IsUnicode(false);

            
                Property(e => e.FIXPROTOCOL)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.FIXTRANSACTIONFEEPAIDEASI)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTEDTOSETTLEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PENDINGTOTRANSACTEDFMVFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PARTIALFILLSAUTOSPLITFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                HasMany(e => e.EMS_BROKER1)
                .WithOptional(e => e.EMS_BROKER2)
                .HasForeignKey(e => e.CORPORATEBROKERAGEID)
                .WillCascadeOnDelete();

            
                HasOptional(e => e.EMS_BROKER_SUPPORT)
                .WithRequired(e => e.EMS_BROKER)
                .WillCascadeOnDelete();

            
                HasMany(e => e.EMS_BROKER_ONLINE_TEXT)
                .WithOptional(e => e.EMS_BROKER)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_BROKER_VALIDATION_ERROR)
                .WithRequired(e => e.EMS_BROKER)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_FIX_BROKER_SESSION)
                .WithRequired(e => e.EMS_BROKER)
                .WillCascadeOnDelete(false);
        }
    }
}
