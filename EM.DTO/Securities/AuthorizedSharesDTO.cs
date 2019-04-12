using System;

namespace EM.DTO.Securities
{
    public class AuthorizedSharesDTO
    {
        public int SecurityId { get; set; }
        public DateTime AuthorizationDate { get; set; }
        public decimal Shares { get; set; }
        public string Comment { get; set; }
    }
}
