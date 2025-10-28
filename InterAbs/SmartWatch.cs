using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterAbs
{
    internal class SmartWatch:Device , ICompl
    {

        public void ConnectToWifi()
        {
            Console.WriteLine("Watch wifi ye baglandi");
        }

        public void DisconnectToWifi()
        {
            Console.WriteLine("Watch wifi dan ayrildi");
        }

        public override void StartDevice()
        {
            Console.WriteLine("Ise basladi");
        }
    }
}
