using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Observers
{
    public interface IUpdate
    {
        void OnNotified(object? sender, ChangesEventArgs e);
    }
}
