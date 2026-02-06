using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JerryCarRental.Api.Data.Dtos
{
    public record LoginDto(string Email, string Password);
    public record AuthResultDto(string Token, string Role, string Name);

}
