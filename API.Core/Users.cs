using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Core
{
    public record User(int Id, string Email, string Name);

    public record RegisterUserRequest(string Email, string Name);

    public record UserDto(int Id, string Email, string Name);
}
