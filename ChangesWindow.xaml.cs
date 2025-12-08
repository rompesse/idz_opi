using System.Windows;

namespace lab3
{
    public partial class ChangesWindow : Window
    {
        public ChangesWindow()
        {
            InitializeComponent();
            changesGrid.ItemsSource = Logs.Instance.LogsList;
        }
    }
}
