using Microsoft.AspNetCore.Authentication;

namespace AngularDotnetCore.Entities
{
    public class UserDetails
    {
        public int Id { get; set; }
        public required string UserName { get; set; }
    }
}

