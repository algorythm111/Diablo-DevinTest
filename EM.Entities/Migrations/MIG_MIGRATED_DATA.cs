using EM.BusinessLogic.Migrations;
using EM.Entities.Documents;

namespace EM.Entities.Migrations
{
    public class MIG_MIGRATED_DATA
    {

        public decimal MIGMIGRATEDDATAID { get; set; }
        public decimal MIGMIGRATIONSCHEDULEID { get; set; }
        public MigratedDataType MIGMIGRATEDDATATYPE { get; set; }
        public decimal? DOCMGMT_DOCUMENTPACKAGEID { get; set; }
        public decimal? DOCMGMT_DOC_DOCUMENTPACKAGEID{ get; set; }
        public decimal? DOCMGMT_DOC_DOCID { get; set; }
        public decimal? DOCMGMT_DOCUMENTENVELOPEID { get; set; }

        public MIG_MIGRATION_SCHEDULE MIG_MIGRATION_SCHEDULE { get; set; }
        public DOCUMENT_PACKAGE DOCMGMT_DOCUMENT_PACKAGE { get; set; }
        public DOCUMENT_PACKAGE_DOCUMENT DOCMGMT_DOC_DOC { get; set; }
        public DOCUMENT_ENVELOPE DOCMGMT_DOCUMENT_ENVELOPE { get; set; }
    }
}
