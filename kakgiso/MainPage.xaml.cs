namespace kakgiso
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void LoginClicked(object? sender, EventArgs e)
        {
            string email = EmailEntry.Text;
            string password = PasswordEntry.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ResultLabel.Text = "Please enter email and password.";
                ResultLabel.TextColor = Colors.Red;
            }
            else
            {
                ResultLabel.Text = $"Welcome to KG's Beauty Bar 💄✨";
                ResultLabel.TextColor = Colors.Green;




            }
        }
    }
}

