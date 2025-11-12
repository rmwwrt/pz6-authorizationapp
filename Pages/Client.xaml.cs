using System.Windows.Controls;
using UI_Design_Practice_3.Models;

namespace UI_Design_Practice_3.Pages
{
    public partial class Client : Page
    {
        public Client(User user = null, string role = "Гость")
        {
            InitializeComponent();
            
            if (user != null)
            {
                txtWelcome.Text = $"Добро пожаловать, {user.UserLogin}!";
                txtUserInfo.Text = $"Пользователь: {user.UserLogin}";
                txtRoleInfo.Text = $"Роль: {role}";
                
                switch (role.ToLower())
                {
                    case "администратор":
                        txtAdditionalInfo.Text = "У вас есть полные права администратора!";
                        break;
                    case "менеджер":
                        txtAdditionalInfo.Text = "У вас есть права менеджера.";
                        break;
                    case "клиент":
                        txtAdditionalInfo.Text = "Добро пожаловать в клиентскую зону!";
                        break;
                }
            }
            else
            {
                txtWelcome.Text = "Добро пожаловать, Гость!";
                txtUserInfo.Text = "Пользователь: Гость";
                txtRoleInfo.Text = "Роль: Гость";
                txtAdditionalInfo.Text = "Вы вошли как гость. Ограниченные возможности.";
            }
        }
    }
}