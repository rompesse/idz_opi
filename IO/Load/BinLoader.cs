using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace lab3.IO.Load
{
    public class BinLoader : Loader
    {
        public override string Load(string path)
        {
            return Encoding.UTF8.GetString(File.ReadAllBytes(path));
        }
    }
}
