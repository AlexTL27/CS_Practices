using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using NetCoreAudio;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace TorretaRotatoria
{
    internal class LienzoControl : Control
    {
        bool puedeDisparar;
        Pen lapiz = new Pen(Brushes.White, 3);
        Pen lapizDisparo = new Pen(Brushes.Yellow, 2);
        public Point posicionMouse;
        DispatcherTimer timerDisparo;
        
        Player reproductor = new Player();
        public LienzoControl()
        {
            timerDisparo = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(30),
            };
            timerDisparo.Tick += (s, e) =>
            {
                puedeDisparar = false;
                timerDisparo.Stop();
                InvalidateVisual(); 
            };
        }
        public override void Render(DrawingContext context)
        {
            base.Render(context);

            double ancho = Bounds.Width;
            double alto = Bounds.Height;
            Point centro = new Point(ancho / 2, alto  / 2);

            //Pintar un background
            context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));



            //Calcular punto final para linea
            //Se usa esta formula porque conocemos el ángulo (lo dió atan2), y la distancia entre los puntos
            //Fórmula Coordenadas polares(Distancia,angulo) a cartesianas(PuntoX,PuntoY)
            //  x = centroX + radio * cos(Angulo) Atan2 va en angulo
            //  y = centroY + radio * sin(Angulo)
            //
            //Atan 2 regresa el angulo de 2 puntos
            double dx = posicionMouse.X - centro.X;//Se le pasa la diferencia de los puntos
            double dy = posicionMouse.Y - centro.Y;
            double angulo = Math.Atan2(dy, dx);//devuelve radianes

            double radioTorreta = 50;
            double finalX = centro.X + radioTorreta * Math.Cos(angulo);
            double finalY = centro.Y + radioTorreta * Math.Sin(angulo);
            Point finalPoint = new Point(finalX,finalY);

            //Disparo
            if (puedeDisparar) Disparar(context, centro, posicionMouse);

            //Linea que simulará ser la torreta
            context.DrawLine(lapiz, centro,finalPoint);
            context.DrawEllipse(Brushes.Aqua, new Pen(Brushes.Azure, 3), centro, 30,30);
        }

        public void Disparar(DrawingContext context, Point centro, Point objetivo)
        {
        
            //Disparo
            context.DrawLine(lapizDisparo, centro, objetivo);            
        }


        protected override void OnPointerEntered(PointerEventArgs e)
        {
            base.OnPointerEntered(e);
            posicionMouse = e.GetPosition(this);
            InvalidateVisual();
        }
        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            posicionMouse = e.GetPosition(this);
            InvalidateVisual();
        }


        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            reproductor.Play("../../../pistola_laser.wav");
            puedeDisparar = true;
            timerDisparo.Start();
            InvalidateVisual();
        }
    }
}
