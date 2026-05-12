using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Entity.Dto
{
    public class UserRegisterResponseDto
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
