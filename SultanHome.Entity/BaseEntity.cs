using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SultanHome.Entity
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        [Browsable(false)]
        public bool IsActive { get; set; } = true;
    }
}
