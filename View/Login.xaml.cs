namespace efarinangoExamen.View;

public partial class Login : ContentPage
{
    private readonly Dictionary<string, string> _usuarios = new()
    {
        { "estudiante2025", "moviles" },
        { "uisrael", "2025" },
        { "sistemas", "2025_1" }
    };

    public Login()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            string usuario = txtUsuario.Text?.Trim() ?? "";
            string contrasena = txtContrasena.Text ?? "";

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                await DisplayAlert("Error", "Complete usuario y contraseña", "OK");
                return;
            }

            if (_usuarios.TryGetValue(usuario, out string pass) && pass == contrasena)
            {
                await Navigation.PushAsync(new Registro(usuario));
            }
            else
            {
                await DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
        }
    }
}