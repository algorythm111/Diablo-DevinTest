namespace EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides
{
    /// <summary>
    /// This class represent all data-points for updating service-period override.
    /// </summary>
    public class ServicePeriodUpdateDTO : ServicePeriodDTO
    {
        public long? OverrideId { get; set; }
    }
}
