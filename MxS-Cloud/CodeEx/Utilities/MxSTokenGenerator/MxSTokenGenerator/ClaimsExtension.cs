using System.Security.Claims;

namespace MxSTokenGenerator
{
    public static class ClaimsExtension
    {
        public static MxSUser GetUser(this IEnumerable<Claim> claims)
        {
            return new MxSUser(claims.Select(c => new KeyValuePair<string, string>(c.Type, c.Value)));
            //MxSUser user = new MxSUser()
            //{
            //    FirstName = "Yugandhar",
            //    LastName = "Reddy",
            //    Email = "Yugandhar.Reddy@halliburton.com"
            //};
            //return user;
        }
    }
}
