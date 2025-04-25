using System.Collections.Generic;
namespace EM.DTO.Logi.Datasource
{
    public class LogiInventoryResponseDTO
    {
        public List<Content> Content { get; set; }
    }
    public class AssociatedItem
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string InventoryItemId { get; set; }
    }

    public class Content
    {
        public string InventoryItemId { get; set; }
        public string AccountId { get; set; }
        public string Type { get; set; }
        public List<AssociatedItem> AssociatedItems { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Favorite { get; set; }
        public string ModifiedDate { get; set; }
        public string CreatorName { get; set; }
        public string CreatorFullName { get; set; }
        public string CreatorId { get; set; }
        public bool DataCacheEnabled { get; set; }
        public bool StatisticsCacheEnabled { get; set; }
        public string SourceType { get; set; }
        public string ConnectionTypeId { get; set; }
        public string TypeName { get; set; }
    }
}