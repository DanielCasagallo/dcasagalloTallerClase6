using dcasagalloS6.Modelos;
using System.Net;
using System.Text;

namespace dcasagalloS6.Views;

public partial class vActualizarEliminar : ContentPage
{
    string url = "http://192.168.100.199:8080/ws_estudiante/ws.php";

    public vActualizarEliminar(Estudiantes datos)
    {
        InitializeComponent();

        txtCodigo.Text = datos.codigo.ToString();
        txtNombre.Text = datos.nombre;
        txtApellido.Text = datos.apellido;
        txtEdad.Text = datos.edad.ToString();

        txtCodigo.IsEnabled = false;
    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            using WebClient cliente = new WebClient();

            string parametros =
                $"codigo={txtCodigo.Text}&nombre={txtNombre.Text}&apellido={txtApellido.Text}&edad={txtEdad.Text}";

            cliente.UploadString(url + "?" + parametros, "PUT", "");

            await DisplayAlert("Correcto", "Estudiante actualizado", "OK");
            await Navigation.PushAsync(new vEstudiante());
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert(
            "Confirmar",
            "¿Desea eliminar este estudiante?",
            "Sí",
            "No"
        );

        if (!confirmar)
            return;

        try
        {
            using WebClient cliente = new WebClient();

            cliente.UploadString(url + "?codigo=" + txtCodigo.Text, "DELETE", "");

            await DisplayAlert("Correcto", "Estudiante eliminado", "OK");
            await Navigation.PushAsync(new vEstudiante());
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}