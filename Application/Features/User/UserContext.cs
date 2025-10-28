using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Application.Features.User
{
    internal class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        public UserContext(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }
        public CurrentUser? GetCurrentUser()
        {
            var User = httpContextAccessor.HttpContext?.User;
            if (User == null || !User.Identity?.IsAuthenticated == true)
            {
                return null;
            }
            var id = User.FindFirst(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(c => c.Type == ClaimTypes.Email)?.Value;
            var roles = User.FindAll(c => c.Type == ClaimTypes.Role).Select(c => c.Value);
            return new CurrentUser(Guid.Parse(id!), email!, roles);
        }
    }
}
