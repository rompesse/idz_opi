using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.IO;

namespace lab3.IO.Load
{
    internal class HtmlLoader : Loader
    {
        public override string Load(string path)
        {
            var regex = new Regex("<p>(.*?)</p>", RegexOptions.Singleline);
            var html = File.ReadAllText(path);
            var content = regex.Matches(html);
            var result = new StringBuilder();

            foreach (Match item in content)
            {
                result.AppendLine(item.Groups[1].Value.TrimStart().TrimEnd());
                result.AppendLine();
            }

            return result.ToString();
        }
    }
}
