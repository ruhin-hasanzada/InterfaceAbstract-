using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterAbs
{
     public abstract class Device
    {
        public  string Brand { get; }
        public  string Model { get; }

        public abstract void StartDevice();
        
        public void DisplayInfo()
        {
            Console.WriteLine($"Brand:  {Brand} , Model: {Model} ");
        }
    }
}
