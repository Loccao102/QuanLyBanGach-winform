using BanGachApp.UI;

namespace BanGachApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        
        while (true)
        {
            using var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm());
                if (Session.CurrentUser == null)
                {
                    continue;
                }
                else
                {
                    break;
                }
            }
            else
            {
                break; 
            }
        }
    }
}
