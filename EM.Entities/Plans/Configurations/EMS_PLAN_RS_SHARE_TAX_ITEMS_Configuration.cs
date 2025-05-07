

using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PLAN_RS_SHARE_TAX_ITEMS_Configuration :  EntityTypeConfiguration<EMS_PLAN_RS_SHARE_TAX_ITEMS>
    {
        private const string DEFAULT_TABLE_NAME = "EMS_PLAN_RS_SHARE_TAX_ITEMS";
        private const string PLAN_RS_SHARE_TAX_ITEM_ID = "PLANRSSHARETAXITEMID";
        private const string STOCK_OPTION_PLAN_ID = "STOCKOPTIONPLANID";
        private const string RESTRICTED_STOCK_TYPE_CODE = "RESTRICTEDSTOCKTYPECODE";
        private const string TRANSACTION_TYPE_CODE = "TRANSACTIONTYPECODE";
        private const string TAX_ITEM_ID = "TAXITEMID";
        private const string LAST_MOD_DATE_TIME = "LASTMODDATETIME";
        private const string LAST_MOD_USER_ID = "LASTMODUSERID";

        public EMS_PLAN_RS_SHARE_TAX_ITEMS_Configuration(string tableName = DEFAULT_TABLE_NAME)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.PlanRsShareTaxItemId);

            //Property Mappings
            Property(e => e.PlanRsShareTaxItemId)
               .HasColumnName(PLAN_RS_SHARE_TAX_ITEM_ID)
               .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
               .IsRequired();

            Property(e => e.StockOptionPlanId)
                .HasColumnName(STOCK_OPTION_PLAN_ID)
                .HasPrecision(38, 0)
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

            Property(e => e.TaxItemId)
             .HasColumnName(TAX_ITEM_ID)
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

            HasRequired(e => e.EMS_TAX_ITEMS)
               .WithMany()
               .HasForeignKey(e => e.TaxItemId)
               .WillCascadeOnDelete(true);
        }
    }
}
