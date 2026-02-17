using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUI
{
    public class popo
    {
        public int id = 0;
        public string name;
   
        public void Print()
        {
            Console.WriteLine($"{id} {name}"); 
        }
    }
}
