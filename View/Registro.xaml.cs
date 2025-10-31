namespace efarinangoExamen.View;

public partial class Registro : ContentPage
{
    private const double CostoUPS = 300.0;
    private const double PorcentajeInicial = 0.15;
    private const double InteresCuota = 0.05;
    private readonly string _usuario;

    public Registro(string usuario)
    {
        InitializeComponent();
        _usuario = usuario;
        lblUsuarioConectado.Text = $"Usuario conectado: {usuario}";
        txtMontoInicial.Text = (CostoUPS * PorcentajeInicial).ToString("F2");
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        try
        {
            double restante = CostoUPS * (1 - PorcentajeInicial);
            double cuota = (restante / 3) * (1 + InteresCuota);
            txtCuotaMensual.Text = cuota.ToString("F2");
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnVerResumenClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                pickerVA.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtCuotaMensual.Text))
            {
                await DisplayAlert("Error", "Complete todos los campos", "OK");
                return;
            }

            double cuota = double.Parse(txtCuotaMensual.Text);
            double pagoTotal = (CostoUPS * PorcentajeInicial) + (cuota * 3);

            await Navigation.PushAsync(new Resumen(
                _usuario,
                txtNombre.Text,
                txtApellido.Text,
                pickerVA.SelectedItem.ToString(),
                datePicker.Date,
                pickerCiudad.SelectedItem.ToString(),
                CostoUPS * PorcentajeInicial,
                cuota,
                pagoTotal
            ));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnAcercaDeClicked(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(new AcercaDe(_usuario));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}