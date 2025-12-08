using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab3.IO.Save;
using lab3.IO.Load;

namespace lab3.IO.Files
{
    public class HtmlFile : File
    {
        public override Saver Save()
        {
            return new HtmlSaver();
        }
        public override Loader Load()
        {
            return new HtmlLoader();
        }
    }
}
