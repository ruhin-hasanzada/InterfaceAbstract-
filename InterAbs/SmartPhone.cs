using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterAbs
{
    public class SmartPhone : Device, ICompl
    {
        public void ConnectToWifi()
        {
            Console.WriteLine("Phone wifi baglandi");
        }

        public void DisconnectToWifi()
        {
            Console.WriteLine("Phone wifi dan ayrildi");
        }

        public override void StartDevice()
        {
            Console.WriteLine("Phone ise dusdu");
        }
    }
}
