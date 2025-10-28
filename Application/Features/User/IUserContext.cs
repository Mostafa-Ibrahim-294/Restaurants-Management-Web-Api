using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Application.Features.User
{
    public interface IUserContext
    {
        CurrentUser? GetCurrentUser();
    }
}
