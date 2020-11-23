using Microsoft.Owin.Security;
using Microsoft.Owin.Security.DataHandler.Serializer;
using NewRelic.Api.Agent;

namespace EM.Services.Helpers
{
    /// <summary>
    /// Used for serialization
    /// </summary>
    public static class TicketHelper
    {
        /// <summary>
        /// Turn an auth ticket into bytes
        /// </summary>
        /// <param name="ticket"></param>
        /// <returns></returns>
        [Transaction]
        public static byte[] SerializeTicket(AuthenticationTicket ticket)
        {
            var serializer = new TicketSerializer();
            var bytes = serializer.Serialize(ticket);
            return bytes;
        }

        /// <summary>
        /// Rehydrate an auth ticket from bytes
        /// </summary>
        /// <param name="serializedTicket"></param>
        /// <returns></returns>
        [Transaction]
        public static AuthenticationTicket DeserializeTicket(byte[] serializedTicket)
        {
            var serializer = new TicketSerializer();
            var ticket = serializer.Deserialize(serializedTicket);
            return ticket;
        }
    }
}