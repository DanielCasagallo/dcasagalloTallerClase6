//using Android.Views;
using System.Linq.Expressions;
using System.Net;

namespace dcasagalloS6.Views;

public partial class vAgregarEstudiante : ContentPage
{
	public vAgregarEstudiante()
	{
		InitializeComponent();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {

        try { 

		    WebClient cliente = new WebClient();
            var parametros = new System.Collections.Specialized.NameValueCollection();
            parametros.Add("nombre", txtNombre.Text);
            parametros.Add("apellido", txtApellido.Text);
            parametros.Add("edad", txtEdad.Text);

            cliente.UploadValues("http://192.168.100.199:8080/ws_estudiante/ws.php", "POST", parametros);
            DisplayAlertAsync("Alerta", "Dato Ingresado", "OK");
            Navigation.PushAsync(new vEstudiante());
            }
            catch (Exception ex)
            {

                DisplayAlertAsync("Error", ex.Message, "OK");
            }    
        }

    private void btnCancelar_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new vEstudiante());
    }
}