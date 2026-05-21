using dcasagalloS6.Modelos;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace dcasagalloS6.Views;

public partial class vEstudiante : ContentPage
{
    // Variales Globales
    private const string URL = "http://192.168.17.57/ws_estudiante/ws.php";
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
}