using A5._1_PlantillaDatosComida.ViewModels;
using A5._1_PlantillaDatosComida.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System.Configuration;
using System.Data;
using System.Security.Principal;
using System.Windows;

namespace A5._1_PlantillaDatosComida
{
    // Su objetivo principal es configurar el contenedor de dependencias,
    // registrar los objetos que necesita la aplicación, crear la ventana principal,
    // asignarle su ViewModel y mostrarla. Cuando se cierra la aplicación,
    // libera los recursos del contenedor DI.
    public partial class App : Application
    {
        // Contenedor de dependencias (DI)
        private ServiceProvider _provider = null!;

        // Configuración de la aplicación al iniciar.
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Colección donde vamos registrando todas las clases que posteriormente
            // queremos que gestione el contenedor DI.
            var services = new ServiceCollection();

            // Servicios de interfaz (no definido todavía).

            // Registramos la ventana principal y su ViewModel
            // como singletons para que se compartan en toda la aplicación.
            services.AddSingleton<MainWindow>();
            services.AddSingleton<MainWindowVM>();

            // Navegación (no definido todavía para varias sub-vistas (UserControl) dentro
            // de la ventana principal).

            // Ventanas independientes (no definidas todavía).

            // Diálogos específicos (no definidos todavía).

            // Construir el contenedor de dependencias.
            _provider = services.BuildServiceProvider();

            // Obtener las instancias de la ventana principal y su ViewModel desde el
            // contenedor de dependencias.
            var mainWindow = _provider.GetRequiredService<MainWindow>();
            var mainViewModel = _provider.GetRequiredService<MainWindowVM>();

            // El "DataContext" de la vista "MainWindow" permite que los elementos XAML
            // puedan acceder a las propiedades y comandos del ViewModel mediante Binding.
            mainWindow.DataContext = mainViewModel;

            // Mostrar la ventana principal.
            mainWindow.Show();
        }

        // Liberar los recursos del contenedor de inyección de dependencias (DI).
        // Es llamado automáticamente cuando la aplicación se cierra.
        protected override void OnExit(ExitEventArgs e)
        {
            _provider?.Dispose();

            base.OnExit(e);
        }
    }
}
