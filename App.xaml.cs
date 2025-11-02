using GestionEmpleadosApp.Servicios; // Asegúrate de tener este 'using'

namespace GestionEmpleadosApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Envolvemos la MainPage en un NavigationPage para que funcione la navegación (PushAsync, PopAsync)
            MainPage = new NavigationPage(new MainPage());
        }
    }
}