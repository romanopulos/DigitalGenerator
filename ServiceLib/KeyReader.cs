using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLib
{
    public enum Keys
    {
        Cancelation = 1,
        Printing = 2,
        Default = 3
    }
    public class KeyReader
    {
        public static Keys KeyResult { get; set; }
        public static async Task SetKeyReader()
        {
                Console.WriteLine("Test");
                KeyResult = Keys.Default;
                await Task.Factory.StartNew(() =>
                {
                    while (true)
                    {
                        var keyPressed = Console.ReadKey(true).Key;
                        if (keyPressed == ConsoleKey.Escape)
                        {
                            KeyResult = Keys.Cancelation;
                        }
                        else
                        if (keyPressed == ConsoleKey.Enter)
                        {
                            KeyResult = Keys.Printing;
                        }                        
                        if (KeyResult == Keys.Cancelation)
                        {
                            break;
                        }
                    }

                });                        
        }
    }
}
