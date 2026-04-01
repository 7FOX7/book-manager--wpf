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
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        // for startup
        public LoginView()
        {
            InitializeComponent();
        }

        // No need to bind a view model manually (data template is handling it for us)

        //public LoginView(LoginViewModel viewModel)
        //{
        //    InitializeComponent();
        //    this.viewModel = viewModel;
        //}

        private void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            // Data context is set automatically for us when the view is first initialized
            if (DataContext is LoginViewModel loginViewModel)
            {
                string password = ((PasswordBox)sender).Password;
                loginViewModel.Password = password;
            }
        }
    }
}
