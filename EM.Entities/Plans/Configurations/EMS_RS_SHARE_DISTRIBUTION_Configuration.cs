using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_RS_SHARE_DISTRIBUTION_Configuration : EntityTypeConfiguration<EMS_RS_SHARE_DISTRIBUTION>
    {
        private const string DEFAULT_TABLE_NAME = "EMS_RS_SHARE_DISTRIBUTION";
        private const string SHARE_DISTRIBUTION_ID = "SHAREDISTRIBUTIONID";
        private const string STOCK_OPTION_PLAN_ID = "STOCKOPTIONPLANID";
        private const string SHARE_DISTRIBUTION_TYPE_ID = "SHAREDISTRIBUTIONTYPEID";
        private const string RESTRICTED_STOCK_TYPE_CODE = "RESTRICTEDSTOCKTYPECODE";
        private const string TRANSACTION_TYPE_CODE = "TRANSACTIONTYPECODE";
        private const string LAST_MOD_DATE_TIME = "LASTMODDATETIME";
        private const string LAST_MOD_USER_ID = "LASTMODUSERID";

        public EMS_RS_SHARE_DISTRIBUTION_Configuration(string tableName = DEFAULT_TABLE_NAME)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.ShareDistributionId);

            //Property Mappings
            Property(e => e.ShareDistributionId)
               .HasColumnName(SHARE_DISTRIBUTION_ID)
               .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
               .IsRequired();

            Property(e => e.StockOptionPlanId)
                .HasColumnName(STOCK_OPTION_PLAN_ID)
                  .HasPrecision(38, 0)
                .IsRequired();

            Property(e => e.ShareDistributionTypeId)
              .HasColumnName(SHARE_DISTRIBUTION_TYPE_ID)
              .IsRequired();

            Property(v => v.RestrictedStockTypeCode)
                .HasColumnName(RESTRICTED_STOCK_TYPE_CODE)
                .HasMaxLength(5)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.TransactionTypeCode)
                .HasColumnName(TRANSACTION_TYPE_CODE)
                .HasMaxLength(50)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.LastModDateTime)
               .HasColumnName(LAST_MOD_DATE_TIME)
               .IsRequired();

            Property(v => v.LastModUserId)
                .HasColumnName(LAST_MOD_USER_ID)
                .HasPrecision(38, 0);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);

            HasRequired(e => e.BS__EMS_STOCK_OPTION_PLAN)
               .WithMany()
               .HasForeignKey(e => e.StockOptionPlanId)
               .WillCascadeOnDelete(true);

            //HasRequired(e => e.EMS_SHARE_DISTRIBUTION_TYPE)
            //   .WithMany()
            //   .HasForeignKey(e => e.ShareDistributionTypeId)
            //   .WillCascadeOnDelete(false);
        }
    }
}
