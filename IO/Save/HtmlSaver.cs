using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace lab3.IO.Save
{
    public class HtmlSaver : Saver
    {
        public override void Save(string content, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"uk\">");
            sb.AppendLine("\t<head>");
            sb.AppendLine("\t\t<meta charset=\"UTF-8\">");
            sb.AppendLine("\t\t<title>HTML Document</title>");
            sb.AppendLine("\t</head>");
            sb.AppendLine("\t<body>");

            foreach (var p in content!.Split("\r\n"))
            {
                if (p.Length == 0) continue;
                sb.AppendLine("\t\t<p>");
                sb.AppendLine("\t\t\t" + p);
                sb.AppendLine("\t\t</p>");
            }

            sb.AppendLine("\t</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(path, sb.ToString());
        }
    }
}
