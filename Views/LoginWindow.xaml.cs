using System.Windows;

namespace ProdLogMinimal;

public partial class LoginWindow : Window
{
    public User? AuthenticatedUser { get; private set; }
    public List<string> AuthenticatedRoles { get; private set; } = new();

    public LoginWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => LoginBox.Focus();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            db.Seed();

            var login = LoginBox.Text.Trim();
            var user = db.Users.SingleOrDefault(item => item.Login == login);

            if (user is null || !user.IsActive ||
                !PasswordHasher.Verify(PasswordBox.Password, user.PasswordHash, user.PasswordSalt))
            {
                MessageBox.Show("Неверный логин или пароль.", "Вход");
                PasswordBox.Clear();
                PasswordBox.Focus();
                return;
            }

            AuthenticatedUser = user;
            AuthenticatedRoles = db.UserRoles
                .Where(item => item.UserId == user.Id)
                .Join(db.Roles, item => item.RoleId, role => role.Id, (_, role) => role.Code)
                .ToList();
            DialogResult = true;
        }
        catch (Exception exception)
        {
            ErrorLog.Write(exception);
            MessageBox.Show(ErrorText.Describe(exception), "Ошибка входа",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
