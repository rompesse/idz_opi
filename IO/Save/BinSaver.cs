using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace lab3.IO.Save
{
    public class BinSaver : Saver
    {
        public override void Save(string content, string path)
        {
            var bytes = Encoding.UTF8.GetBytes(content);
            File.WriteAllBytes(path, bytes);
        }
    }
}
