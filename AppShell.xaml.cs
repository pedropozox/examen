namespace PJPozoExamen
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Registrar rutas para navegación por nombre
            Routing.RegisterRoute(nameof(Views.RegistroPage), typeof(Views.RegistroPage));
            Routing.RegisterRoute(nameof(Views.ResumenPage), typeof(Views.ResumenPage));
        }
    }
}
