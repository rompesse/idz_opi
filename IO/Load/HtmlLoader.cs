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
            var regex = new Regex("<p>(\\s|.){1,}</p>");
            var html = File.ReadAllText(path);
            var content = regex.Matches(html)[0].Value;
            var separators = new string[] { "<p>", "</p>" };
            var result = new StringBuilder();

            foreach (var item in content.Split(separators, 
                StringSplitOptions.RemoveEmptyEntries))
            {
                result.Append(item);
            }

            return result.ToString();
        }
    }
}
