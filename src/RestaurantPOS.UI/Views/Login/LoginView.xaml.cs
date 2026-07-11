using System.Windows.Controls;

namespace RestaurantPOS.UI.Views.Login;

public partial class LoginView : UserControl
{
    public LoginView() => InitializeComponent();

    private void BtnPasswordLogin_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ViewModels.LoginViewModel vm)
        {
            vm.Password = TxtPassword.Password;
        }
    }
}
