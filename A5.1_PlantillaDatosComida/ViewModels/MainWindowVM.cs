using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using A5._1_PlantillaDatosComida.Models;
using A5._1_PlantillaDatosComida.Services;
using CommunityToolkit.Mvvm.Input;

namespace A5._1_PlantillaDatosComida.ViewModels
{
    public partial class MainWindowVM : ObservableObject
    {
        // Las propiedades para cada campo se generán automáticamente al utilizar
        // el atributo "ObservableProperty".
        [ObservableProperty]
        private ObservableCollection<Plato>? _listaPlatos;

        [ObservableProperty]
        private Plato? _platoSeleccionado;

        [ObservableProperty]
        private ObservableCollection<String>? _listaTipos;

        // Constructor.
        // Inicializamos las listas observables.
        // Inicializamos el puntero al plato seleccionado.
        public MainWindowVM() 
        {
            ListaPlatos = DataService.GetSamples();
            ListaTipos= DataService.GetTipos();

            LimpiarSelección();
        }

        
        // Gestión automática del comando "LimpiarSelecciónCommand" al utilizar
        // el atributo "RelayCommand".
        [RelayCommand]
        private void LimpiarSelección()
        {
            PlatoSeleccionado = null;
        }
    }
}
