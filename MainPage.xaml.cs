using GestionEmpleadosApp.Modelos;
using GestionEmpleadosApp.Pages;
using GestionEmpleadosApp.Servicios;

namespace GestionEmpleadosApp
{
    public partial class MainPage : ContentPage
    {
        private EmpleadoService _empleadoService;

        public MainPage()
        {
            InitializeComponent();
            _empleadoService = new EmpleadoService();
            // La lista se cargará cuando la página aparezca (ver OnAppearing)
        }

        // Se ejecuta cada vez que la página se hace visible (incluyendo después de agregar un empleado)
        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarEmpleados();
        }

        // Método para cargar y mostrar la lista de empleados
        private async void CargarEmpleados()
        {
            List<Empleado> empleados = await _empleadoService.ObtenerTodosLosEmpleados();
            // Asigna la lista de empleados al CollectionView
            EmpleadosCollectionView.ItemsSource = empleados;
        }

        // Manejador del botón "Agregar Empleado"
        private async void AgregarEmpleado_Clicked(object sender, EventArgs e)
        {
            // Navega a la página del formulario
            await Navigation.PushAsync(new AddEmployeePage());
        }
    }
}