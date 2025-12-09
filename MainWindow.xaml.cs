using lab3.IO.Files;
using lab3.IO.Load;
using lab3.IO.Save;
using lab3.Observers;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace lab3
{
    public partial class MainWindow : Window, IUpdate
    {
        private static readonly HttpClient _client = new HttpClient();
        private SourceChange _srcChanges = new SourceChange();
        private string _content = string.Empty;
        private string _path;
        public MainWindow()
        {
            InitializeComponent();
            _path = string.Empty;
            _srcChanges.Attach(this);
        }

        private void NewFile_Click(object sender, RoutedEventArgs e)
        {
            _path = string.Empty;
            filePathTextBox.Text = string.Empty;
            sourceTextBox.Text = string.Empty;
        }
        private void OpenFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.Filter = "Text files (*.txt)|*.txt|" +
                "Html files (*.html)|*.html|" +
                "Binary files (*.bin)|*.bin|" +
                "All files|*.*";

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                var loader = null as Loader;
                var data = string.Empty;
                _path = dialog.FileName;

                switch (Path.GetExtension(_path).ToLower())
                {
                    case ".txt":
                        loader = new TxtFile().GetLoader();
                        break;
                    case ".html":
                        loader = new HtmlFile().GetLoader();
                        break;
                    case ".bin":
                        loader = new BinFile().GetLoader();
                        break;
                }

                if (loader is null)
                {
                    MessageBox.Show("Даний формат файлу не підтримується.",
                        "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                data = Format(loader!.Load(_path));

                filePathTextBox.Text = _path;
                sourceTextBox.Text = data;
            }
        }
        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_path))
            {
                Save(sourceTextBox.Text, _path);
            }
            else SaveAsFile();
        }
        private void SaveAsFile_Click(object sender, RoutedEventArgs e)
        {
            SaveAsFile();
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void SwitchRegister_Click(object sender, RoutedEventArgs e)
        {
            if (sourceTextBox.SelectedText.Length > 0)
            {
                sourceTextBox.Text = SwitchRegister(sourceTextBox.Text,
                    sourceTextBox.SelectedText,
                    sourceTextBox.SelectionStart,
                    sourceTextBox.SelectionLength);
            }
        }
        private void Stats_Click(object sender, RoutedEventArgs e)
        {
            FileInfo? fileInfo;

            if (string.IsNullOrEmpty(_path))
                fileInfo = null;
            else
                fileInfo = new FileInfo(_path);

            var textStats = new TextStats(fileInfo, sourceTextBox.Text);
            textStats.Show();
        }
        private void ConstStats_Click(object sender, RoutedEventArgs e)
        {
            var constStats = new StatsWindow("Константи",
                "Усього констант:");
            constStats.Invoke(sourceTextBox.Text,
                @"(""|')\d{1,}\.\d{1,}(""|')",
                DescriptionMode.WithCounter);
            constStats.Show();
        }
        private void PostAddresses_Click(object sender, RoutedEventArgs e)
        {
            var postAddresses = new StatsWindow("Поштові адреси",
                "Усього поштових адрес:");
            postAddresses.Invoke(sourceTextBox.Text,
                @"\S{1,}\s\S{1,}\s\S{1,}\s\S{1,}.\s[\S ]{1,},\s\d{1,}\S{0,}(\s|,\sкв.\s\d{1,},\s)[м,с].\s[\S ]{1,}\s(\S{1,}\sр-н\s|)(\S{1,}\sобл.|Автономна Республіка Крим)\s\d{1,5}",
                DescriptionMode.WithCounter);
            postAddresses.Show();
        }
        private void InitialsStats_Click(object sender, RoutedEventArgs e)
        {
            var initialStats = new StatsWindow("Ініціали",
                "Усього ініціалів:");
            initialStats.Invoke(sourceTextBox.Text,
                @"[А-ЯІЄЇҐ][а-яієїґ']{1,} [А-ЯІЄЇҐ]. [А-ЯІЄЇҐ].",
                DescriptionMode.WithCounter);
            initialStats.Show();
            var sho = string.Empty;
        }
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Простий текстовий редактор\n" +
                "Версія 1.0\n" +
                "Автор: Ісхаков Роман", 
                "Про програму", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void FindWordButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(findWordTextBox.Text))
            {
                var sb = new StringBuilder();
                var words = sourceTextBox.Text
                    .Split(new char[] { ' ', '\n', '\r', '\t', '.', ',',
                    '!', '?' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (words.Length > 1)
                    sb.AppendLine("Неоднозначно");

                foreach (var word in words)
                {
                    if (word.ToLower().Contains(findWordTextBox.Text.ToLower()))
                        sb.AppendLine(word);
                }

                MessageBox.Show(sb.ToString(), "Знайдені слова", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void Request_Click(object sender, RoutedEventArgs e)
        {
            var newsList = Request(
                "https://www.znu.edu.ua/cms/index.php?action=news/view&start=0&site_id=27&lang=ukr");
            var count = newsCountIntegerUD.Value;
            var sb = new StringBuilder();

            _path = string.Empty;
            filePathTextBox.Text = string.Empty;

            for (int i = 0; i < count; i++)
            {
                sb.AppendLine(newsList[i]);
                sb.AppendLine();
            }

            sourceTextBox.Text = sb.ToString();
        }
        private void SourceTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var time = DateTime.Now;
            var charIndex = 0;
            var changeType = ChangesType.Added;

            foreach (var change in e.Changes)
            {
                if (change.RemovedLength > 0)
                {
                    var oldWordsCount = CountWord(_content);
                    var newWordsCount = CountWord(sourceTextBox.Text);

                    changeType = ChangesType.Removed;
                    _srcChanges.Notify(sourceTextBox, 
                        new ChangesEventArgs { 
                            Description = "Кількість видалених слів", 
                            Count = Math.Max(0, oldWordsCount - newWordsCount)
                        });
                }
                else
                {
                    var oldParagraphsCount = CountParagraphs(_content);
                    var newParagraphsCount = CountParagraphs(sourceTextBox.Text);

                    if (_path != string.Empty)
                    {
                        var desc = string.Empty;
                        try
                        {
                            Save(sourceTextBox.Text, _path);
                            desc = "Зміни збережено у файл.";
                        }
                        catch (Exception ex)
                        {
                            desc = "Помилка збереження файлу: " + ex.Message;
                        }
                        finally
                        {
                            _srcChanges.Notify(sourceTextBox,
                            new ChangesEventArgs
                            {
                                Description = desc,
                                Count = null
                            });
                        }
                    }
                }

                charIndex = change.Offset;
            }

            var log = new Log(time, 
                sourceTextBox.GetLineIndexFromCharacterIndex(charIndex) + 1,
                charIndex + 1,
                changeType);

            Logs.Instance.LogsList.Add(log);
            _content = sourceTextBox.Text;
        }
        private void Changes_Click(object sender, RoutedEventArgs e)
        {
            var changesWindow = new ChangesWindow();
            changesWindow.Show();
        }

        string ReadFile(Loader factory, string path)
        {
            try
            {
                return factory.Load(path);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Error reading file: " + ex.Message);
                return String.Empty;
            }
        }
        string Format(string text)
        {
            text = Regex.Replace(text, @"(\r?\n){2,}", "\n\n");
            text = Regex.Replace(text, @"[ \t]{1,}", " ");
            text = Regex.Replace(text, "[ ]{2,}", " ");
            return text;
        }
        string SwitchRegister(string text, string selectedText, 
            int startIndex, int length)
        {
            var sb = new StringBuilder(text);
            var switchedText = string.Empty;
            bool toUpper = false;

            foreach (var c in selectedText)
            {
                if (char.IsLower(c))
                {
                    toUpper = true;
                    break;
                }
            }

            if (toUpper)
                switchedText = selectedText.ToUpper();
            else
                switchedText = selectedText.ToLower();

            sb.Replace(selectedText, switchedText,
                startIndex, length);

            return sb.ToString();
        }

        void Save(string content, string path)
        {
            var saver = null as Saver;

            switch (Path.GetExtension(path).ToLower())
            {
                case ".txt":
                    saver = new TxtFile().GetSaver();
                    break;
                case ".html":
                    saver = new HtmlFile().GetSaver();
                    break;
                case ".bin":
                    saver = new BinFile().GetSaver();
                    break;
            }

            if (saver is null)
                throw new Exception("Даний формат файлу не підтримується.");

            saver!.Save(content, path);
        }
        void SaveAsFile()
        {
            var dialog = new Microsoft.Win32.SaveFileDialog();
            dialog.Filter = "Text files (*.txt)|*.txt|" +
                "Html files (*.html)|*.html|" +
                "Binary files (*.bin)|*.bin|" +
                "All files|*.*";

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                try
                {
                    Save(sourceTextBox.Text, dialog.FileName);
                } 
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка збереження файлу: " + ex.Message,
                        "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _path = dialog.FileName;
                filePathTextBox.Text = _path;
            }
        }
        List<string> Request(string uri)
        {
            Regex regex = new Regex("<h4>.{1,}\\s{1,}.{1,}</p>");
            var content = string.Empty;
            using HttpResponseMessage response = _client.GetAsync(uri).Result;
            response.EnsureSuccessStatusCode();

            content = response.Content.ReadAsStringAsync().Result;

            var matches = regex.Matches(content);
            var result = new List<string>();

            foreach (Match match in matches)
            {
                string news = Regex.Replace(match.Value, 
                    @"(<h4>.+"">|</a>|</h4>|<div.{1,}"">|<p>|</p>)",
                    "");
                news = Regex.Replace(news, @"(&\S{1,};|<\S{1,}>)",
                    "");

                result.Add(Format(news));
            }

            return result;
        }

        int CountWord(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            return text.Split(new char[] { ' ', '\n', '\r', '\t', '.', ',',
                    '!', '?' },
                    StringSplitOptions.RemoveEmptyEntries).Length;
        }

        int CountParagraphs(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            return text.Split(new string[] { "\r\n" },
                    StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public void OnNotified(object? sender, ChangesEventArgs e)
        {
            statusLabel.Content = $"{e.Description}" +
                $"{(e.Count is null ? "" : $": {e.Count}")}";
        }
    }
}