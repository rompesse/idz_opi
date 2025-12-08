using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.IO.Load
{
    public class TxtLoader : Loader
    {
        public override string Load(string path)
        {
            return File.ReadAllText(path);
        }
    }
}
