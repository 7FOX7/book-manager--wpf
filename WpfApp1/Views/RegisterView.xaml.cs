using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp1.ViewModels;

namespace WpfApp1.Views
{
    /// <summary>
    /// Interaction logic for RegisterView.xaml
    /// </summary>
    public partial class RegisterView : UserControl
    {
        // for startup
        public RegisterView()
        {
            InitializeComponent();
        }

        private void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            // Data context is set automatically for us when the view is first initialized
            if (DataContext is RegisterViewModel registerViewModel)
            {
                string password = ((PasswordBox)sender).Password;
                registerViewModel.Password = password;
            }
        }

        private void OnConfirmPasswordChanged(object sender, RoutedEventArgs e)
        {
            // Data context is set automatically for us when the view is first initialized
            if (DataContext is RegisterViewModel registerViewModel)
            {
                string password = ((PasswordBox)sender).Password;
                registerViewModel.ConfirmPassword = password;
            }
        }
    }
}
