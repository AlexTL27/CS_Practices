using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RelogAnalogico.ViewModels;

public partial class MainViewModel : ViewModelBase
{
   [ObservableProperty] private double _horasGrados = 0;

   public MainViewModel()
   {
      ActulizarHora();
   }
   
   public void ActulizarHora()
   {  
      DateTime ahora = DateTime.Now;
      HorasGrados = (ahora.Hour + (ahora.Minute / 60.0)) * 15;
       
   }
}
