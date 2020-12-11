using System;
using System.Security.Claims;
using System.Threading.Tasks;
using EM.Identity.Claims;
using Microsoft.AspNet.Identity;
using NewRelic.Api.Agent;

namespace EM.Identity
{
    public class EMUser : IUser
    {
        public string Id { get; private set; }
        public string UserName { get; set; }
        public string SecurityStamp { get; set; }
        public string EmailAddress { get; set; }

        public EMUser()
        {
            // this is being used to support ASP.Identity, but has no actual use. Oracle controls anything that this would be used for.
            SecurityStamp = new Guid().ToString();
        }

        [Transaction]
        public void SetId(string userID)
        {
            Id = userID;
        }

        [Transaction]
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<EMUser> manager, string authenticationType)
        {
            var userIdentity = await manager.CreateIdentityAsync(this, authenticationType);

            userIdentity.Enrich();

            return userIdentity;
        }
    }
}