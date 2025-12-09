using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication3.Model
{
    public class CarEventArgs : EventArgs
    {
        public Car Car { get; set; }

        public CarEventArgs(Car car)
        {
            Car = car;
        }
    }
}
