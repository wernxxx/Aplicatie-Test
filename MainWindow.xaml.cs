using System;
using System.Windows;
using System.Windows.Controls;

namespace Aplicatie_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonAddName_Click(object sender, RoutedEventArgs e)
        {
            var name = txtName.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                return;

            if (!lstNames.Items.Contains(name))
            {
                lstNames.Items.Add(name);
                txtName.Clear();
            }
        }
    }
}