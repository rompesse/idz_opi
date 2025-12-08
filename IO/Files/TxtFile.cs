using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab3.IO.Save;
using lab3.IO.Load;

namespace lab3.IO.Files
{
    public class TxtFile : File
    {
        public override Saver Save()
        {
            return new TxtSaver();
        }
        public override Loader Load()
        {
            return new TxtLoader();
        }
    }
}