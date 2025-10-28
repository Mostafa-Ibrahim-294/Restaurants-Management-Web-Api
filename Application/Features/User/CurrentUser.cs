using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.User
{
    public record CurrentUser(Guid Id, string Email, IEnumerable<string> Roles);
}
