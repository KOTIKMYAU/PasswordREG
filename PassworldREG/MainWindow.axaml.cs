using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PassworldREG;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }


    private void Button_OnClick_SavePassword(object? sender, RoutedEventArgs e)
    {
        string password = Password.Text;
        string passwordAgain = PasswordAgain.Text;

        for (int i = 0; i < password.Length; i++)
        {

            var myChar = password[i];

            int code = (int)myChar;


            if (!(code >= 33 && code <= 133))
            {
                ErrorSymbols.Text = "Пароль не должен содержать не латинские символы.";
            }
            
            if (password.Length < 8)
            {
                ErrorLenght.Text = "Длина минимум 8 знаков.";
            }
            
            if (password != passwordAgain)
            {
                ErrorPasNO.Text = "Пароли не совподают.";
            }

            if (!(myChar >= 65 && myChar <= 90))
            {
                ErrorG.Text = "Пароль должен содержать заглавные буквы.";
            }

            if (!(myChar >= 48 && myChar <= 57))
            {
                ErrorNum.Text = "Пароль должен содержать цифры.";
            }

            if (myChar >= 65 && myChar <= 90 && myChar >= 48 && myChar <= 57 && password == passwordAgain
                && password.Length >= 8 && code >= 33 && code <= 133)
            {
                Valid.Text = "Пароль одобрен спидвагоном";
            }
        }
    }
}