using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Observers
{
    public class ChangesEventArgs
    {
        public string? Description { get; set; }
        public int? Count { get; set; }
    }
}
