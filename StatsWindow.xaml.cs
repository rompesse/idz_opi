using System;
using System.Collections.Generic;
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
    public enum DescriptionMode
    {
        Simple,
        WithCounter
    }

    public partial class StatsWindow : Window
    {
        public StatsWindow(string title) : this(title, string.Empty) { }
        public StatsWindow(string title, string description)
        {
            InitializeComponent();

            titleLabel.Content = title;
            descLabel.Content = description;
        }

        public void Invoke(string text, string expression) =>
            Invoke(text, expression, DescriptionMode.Simple);
        public void Invoke(string text, string expression,
            DescriptionMode descMode)
        {
            var result = new StringBuilder();
            var regex = new Regex(expression);
            var matches = regex.Matches(text);

            if (descMode == DescriptionMode.WithCounter)
                descLabel.Content = $"{descLabel.Content} {matches.Count}";

            foreach (var match in matches)
            {
                result.AppendLine(match.ToString());
            }

            sourceTextBox.Text = result.ToString();
        }
    }
}
