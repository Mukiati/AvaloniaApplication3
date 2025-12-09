 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication3.Model
{
    public class Car
    {
        public string Name { get; private set; }
        public int Hp { get; private set; }
        public int Ev { get; private set; }
        public string Color { get; private set; }

        public RelayCommand Delete { get; set; }
        public RelayCommand Info { get; set; }
        public RelayCommand EditCommand { get; set; }


        public Car(string name, int hp, int ev, string color)
        {
            Name = name;
            Hp = hp;
            Ev = ev;
            Color = color;
        }
        public override string ToString()
        {
            return Name+","+Hp+","+Ev+","+Color;
        }
    }
}
