using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public class Veiculo
    {
        int velocida;
        public string Marca  { get; set; }="";
        public string Modelo { get; set; } ="";
        public int Ano { get; set; }
        public void Ligar()
        {
            Console.WriteLine("ligado ");
        }
         public void Desligar()
        {
            Console.WriteLine("ligado ");
        }
        public void Acelerar ()
        {
            int Aceleraracao = int.Parse(Console.ReadLine());
            velocida+= Aceleraracao;


        }
        public void buzinar ()
        {
            Console.WriteLine("biiiiii");
            


        }



    }
}