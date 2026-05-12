using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Entity
{
    public class Customer : BaseEntity
    {
        public required string Name { get; set; }
        public required string SurName { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public required string Email { get; set; }

        [NotMapped]
        public string FullName => $"{Name} {SurName}";

        public override string ToString()
        {
            return FullName;
        }
    }
}
