using EM.Entities.Connectors;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.CustomImports
{
    [Table("EMS_CIMP_FILE_TYPE")]
    public class EMS_CIMP_FILE_TYPE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CIMPFILETYPEID { get; set; }

        [Required, MaxLength(100)]
        public string CODE { get; set; }

        [Required, MaxLength(100)]
        public string DISPLAYNAME { get; set; }

        [Required]
        public decimal CONNECTORFILEDATATYPEID { get; set; }

        [Required, MaxLength(1)]
        public string LAYOUTTYPE { get; set; }

        [Required]
        public decimal CONNECTORFILEID { get; set; }

        public decimal? CATEGORYID { get; set; }

        public virtual EMS_CONNECTOR_FILE_DATATYPE EMS_CONNECTOR_FILE_DATATYPE { get; set; }

        public virtual EMS_CONNECTOR_FILE EMS_CONNECTOR_FILE { get; set; }

        public virtual EMS_CIMP_FILE_TYPE_CATEGORY EMS_CIMP_FILE_TYPE_CATEGORY { get; set; }
    }
}
