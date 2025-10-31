namespace efarinangoExamen.View;

public partial class Resumen : ContentPage
{
    public Resumen(string usuario, string nombre, string apellido, string va,
                       DateTime fecha, string ciudad, double montoInicial,
                       double cuotaMensual, double pagoTotal)
    {
        InitializeComponent();
        try
        {
            lblUsuario.Text = $"Usuario conectado: {usuario}";
            lblNombre.Text = nombre;
            lblApellido.Text = apellido;
            lblVA.Text = va;
            lblFecha.Text = fecha.ToString("dd/MM/yyyy");
            lblCiudad.Text = ciudad;
            lblMontoInicial.Text = montoInicial.ToString("C2");
            lblCuotaMensual.Text = cuotaMensual.ToString("C2");
            lblPagoTotal.Text = pagoTotal.ToString("C2");
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        try
        {
            Application.Current.MainPage = new NavigationPage(new Login());
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", ex.Message, "OK");
        }
    }
}