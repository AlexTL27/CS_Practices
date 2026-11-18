using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace RelogAnalogico;

public class LienzoControl : Control
{
    
   
    private readonly int _radio = 200;

    private readonly int _radioHoras = 90;
    private readonly int _radioMinutos = 150;
    private readonly int _radioSegundos = 200;
    
    //360 / 24 = 15
    private readonly int _desplazamientoGradosHoras = 15;
    //360 / 60 = 6
    private readonly int _desplazamientoGradosMinuto = 6;
    
    private readonly DispatcherTimer _timer;
    
    public LienzoControl()
    {
      
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1) // Se dispara cada 1 segundo
        };

        _timer.Tick += (sender, e) => InvalidateVisual();
        _timer.Start();
    }
    public override void Render(DrawingContext context)
    {
        
        base.Render(context);
        var lapiz = new Pen(Brushes.AliceBlue, 3);
      
        double ancho = Bounds.Width;
        double alto = Bounds.Height;
        Point centro = new Point(ancho / 2, alto / 2);
        
        
        //Elipse de radio 20
        context.DrawEllipse( Brushes.Transparent,lapiz,centro, _radio, _radio);
        
        DateTime ahora = DateTime.Now;
        
       
        
     

        //Calcular manecilla para la hora
        var horas = (ahora.Hour + (ahora.Minute / 60.0)) * _desplazamientoGradosHoras;
        double radianesHora = horas * Math.PI / 180;
        
        var posX = centro.X + (_radioHoras * Math.Sin(radianesHora));
        var posY = centro.Y - (_radioHoras * Math.Cos(radianesHora));
        
        
        
        //Calcular manecilla para los minutos
    
        var minutos = (ahora.Minute + (ahora.Second / 60.0)) * _desplazamientoGradosMinuto;
        double radianesMinutos = minutos * Math.PI / 180;
        
        var posXMinutos = centro.X + (_radioMinutos * Math.Sin(radianesMinutos));
        var posYMinutos = centro.Y - (_radioMinutos * Math.Cos(radianesMinutos));

  
        //calcular segundos
        var segundos = ahora.Second * _desplazamientoGradosMinuto;
        double radianesSegundos = segundos * Math.PI / 180;
        
        var posXSegundos = centro.X + (_radioSegundos * Math.Sin(radianesSegundos));
        var posYSegundos = centro.Y - (_radioSegundos * Math.Cos(radianesSegundos));

        context.DrawLine(lapiz, centro,new Point(posX,posY));
        
        context.DrawLine(lapiz, centro,new Point(posXMinutos,posYMinutos));

        context.DrawLine(lapiz, centro,new Point(posXSegundos,posYSegundos));
        
    }
}