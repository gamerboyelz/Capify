using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppCapify
{
  class Capitalize
    {
        public void Capitalizer() 
        {
            Console.WriteLine("Enter a Word you wish to convert to upperCase: ");
            string clientWord = Console.ReadLine() ?? "";
            Console.WriteLine(clientWord.ToUpper());
        }
    }
}
