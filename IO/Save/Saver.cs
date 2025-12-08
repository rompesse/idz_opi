using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.IO.Save
{
    public abstract class Saver
    {
        public abstract void Save(string content, string path);
    }
}
