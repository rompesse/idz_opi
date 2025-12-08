using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lab3
{
    public partial class TextStats : Window
    {
        private FileInfo? _fileInfo;
        private string _data;
        public TextStats(FileInfo? fileInfo, string text)
        {
            InitializeComponent();

            _fileInfo = fileInfo;
            _data = text;
            ShowTextStats();
        }

        void ShowTextStats()
        {
            var charCount = Counter(".", _data);

            if (_fileInfo != null)
                sizeLabel.Content = _fileInfo.Length / 1024;
            else
                sizeLabel.Content = "N/A";

            charCountLabel.Content = charCount;
            paragraphCountLabel.Content = Counter(@"(\r?\n){2,}", _data) + 1;
            numberCountLabel.Content = Counter("[0-9]", _data);
            symbolCountLabel.Content = Counter(@"[^a-zA-Zа-яА-ЯєЄіІїЇ0-9.\-?!,;:«»()<>\r\n\s]", _data);
            punctuationCountLabel.Content = Counter(@"[.\-?!,;:«»()<>]", _data);

            emptyLineCountLabel.Content = Counter("^\\s*$", _data);
            pageCountLabel.Content = (charCount / 1800) + 1;
            vowelCountLabel.Content = Counter("[aoeiuAOEIUаеєиіїоуюяАЕЄИІЇОУЮЯ]", _data);
            consonantCountLabel.Content =
                Counter("[bcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZбвгґджзйклмнпрстфхцчшщБВГҐДЖЗЙКЛМНПРСТФХЦЧШЩ]",
                _data);
            cyrillicCountLabel.Content = Counter("[а-яА-ЯєЄіІїЇ]", _data);
            latinCountLabel.Content = Counter("[a-zA-Z]", _data);
        }

        int Counter(string regularExpression, string text)
        {
            var regex = new Regex(regularExpression, RegexOptions.Multiline);
            return regex.Matches(text).Count;
        }
    }
}
