using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace lab3.IO.Save
{
    public class TxtSaver : Saver
    {
        public override void Save(string content, string path)
        {
            File.WriteAllText(path, content);
        }
    }
}
