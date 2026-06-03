using dcasagalloS6.Modelos;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace dcasagalloS6.Views;

public partial class vEstudiante : ContentPage
{
    // Variales Globales
    private const string URL = "http://192.168.100.199:8080/ws_estudiante/ws.php";
    private readonly HttpClient cliente = new HttpClient();
    private ObservableCollection<Estudiantes> _estud;

    public async void Get()
    {
        var content = await cliente.GetStringAsync(URL);
        List<Estudiantes> objEstudiantes = JsonConvert.DeserializeObject<List<Estudiantes>>(content);
        _estud = new ObservableCollection<Estudiantes>(objEstudiantes);

        ListaEstudiantes.ItemsSource = _estud;
    }

    public vEstudiante()
    {
        InitializeComponent();
        Get();
    }

    private void Agregar_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new vAgregarEstudiante());
    }

    private void ListaEstudiantes_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        var objetoEstudiante = (Estudiantes)e.SelectedItem;
        Navigation.PushAsync(new vActualizarEliminar(objetoEstudiante));
    }
}