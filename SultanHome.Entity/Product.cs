using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Entity
{
    public class Product : BaseEntity
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal SalesPrice { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        [Browsable(false)]
        public Category? Category { get; set; }

        [NotMapped]
        [Browsable(false)]
        public string? Image { get; set; }

        [NotMapped]
        [Browsable(false)]
        public byte[]? ImageForWeb { get; set; }

        [NotMapped]
        public string? CategoryName { get; set; }

        public override string ToString()
        {
            return Name;
        }

    }
}
