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
                Password.Text = "";
                PasswordAgain.Text = "";
            }
            else
            {
                ErrorSymbols.Text = "";
            }
            
            if (password.Length < 8)
            {
                ErrorLenght.Text = "Длина минимум 8 знаков.";
                Password.Text = "";
                PasswordAgain.Text = "";
            }
            else
            {
                ErrorLenght.Text = "";
            }
            
            if (password != passwordAgain)
            {
                ErrorPasNO.Text = "Пароли не совподают.";
                Password.Text = "";
                PasswordAgain.Text = "";
            }
            else
            {
                ErrorPasNO.Text = "";
            }

            if (myChar >= 65 && myChar <= 90)
            {
                ErrorG.Text = "Пароль должен содержать заглавные буквы.";
                Password.Text = "";
                PasswordAgain.Text = "";
            }
            else
            {
                ErrorG.Text = "";
            }

            if (myChar >= 48 && myChar <= 57)
            {
                ErrorNum.Text = "Пароль должен содержать цифры.";
                Password.Text = "";
                PasswordAgain.Text = "";
            }
            else
            {
                ErrorNum.Text = "";
            }

            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(passwordAgain))
            {
                ErrorPROB.Text = "Пароль не должен содержать пробелы";
                Password.Text = "";
                PasswordAgain.Text = "";
            }
            else
            {
                ErrorPROB.Text = "";
            }

            if (!(myChar >= 65 && myChar <= 90) && !(myChar >= 48 && myChar <= 57) && password == passwordAgain
                && password.Length >= 8 && code >= 33 && code <= 133)
            {
                Valid.Text = "Пароль одобрен спидвагоном";
            }
            else
            {
                Valid.Text = "";
                Password.Text = "";
                PasswordAgain.Text = "";
            }

            
        }
    }
}