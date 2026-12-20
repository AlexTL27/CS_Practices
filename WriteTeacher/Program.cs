using System.Runtime.CompilerServices;

namespace WriteTeacher
{
    internal class Program
    {
        static string letras = "";

        static int correctas = 0;
        static int fallos = 0;


        //Candidatos a salir
        static char[] candidatoLetters = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
        static char[] candidatoNumbers = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        static char[] candidatoSpecial = { '!', '@', '#', '$', '%', '&', '*', '(', ')', '-', '_', '=', '+', '[', '{', ']', '}', ';', ':', ',', '.', '<', '>', '/', '?' };
        



        static void Main(string[] args)
        {
            Console.CursorVisible = false; // Oculta el cursor parpadeante

            Console.WriteLine("Teclea en Orden las Palabras");


            ConsoleKeyInfo teclaInfo;
            char siguienteLetra;
            char entrada;

            while (true) 
            {
                while (letras.Length <= 19) 
                {
                  
                    Rellenar();
                }
                siguienteLetra = letras[0];

                Console.SetCursorPosition(0, 5); // Sobrescribir Lineas

                Console.WriteLine($"Correctas: {correctas}, Errores: {fallos}, Total: {correctas + fallos}");
                Console.WriteLine($"Siguiente Caracter: {siguienteLetra}, Proximas: {letras}, Total: {letras.Length}");


                //Espera la entrada del usuaario
                teclaInfo = Console.ReadKey(intercept: true);
                entrada = teclaInfo.KeyChar;

                if (entrada == siguienteLetra)
                {
                    letras = letras.Substring(1);
                    Console.ForegroundColor = ConsoleColor.White;
                    correctas++;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    fallos++;
                }
            
            }
        }




        public static void Rellenar()
        {
            int random = Random.Shared.Next(0, 3);
            char proximo = ' ';

            switch (random) 
            {
                case 0:
                    proximo = PickLetter();
                    break;
                case 1:
                    proximo = PickNumber();
                    break;
                case 2:
                    proximo = PickSpecial();
                    break;
            }

            letras += proximo;
        }



        //Métodos para Seleccionar Caracter
        public static char PickLetter()
        {
            //letra a regresar
            char letra;
            int random = Random.Shared.Next(0, candidatoLetters.Length);

            letra = candidatoLetters[random];
            if (Random.Shared.Next(2) == 0)
            {
                letra = char.ToUpper(letra);
            }
            return letra;
        }

        public static char PickNumber()
        {
            int random = Random.Shared.Next(0, candidatoNumbers.Length);
            char number = candidatoNumbers[random];

            return number;
        }


        public static char PickSpecial()
        {
            int random = Random.Shared.Next(0, candidatoSpecial.Length);

            char special = candidatoSpecial[random];
            return special;
        }
    }
}
