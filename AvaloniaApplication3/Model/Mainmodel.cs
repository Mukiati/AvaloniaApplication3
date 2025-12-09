using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaloniaApplication3.Persistence;

namespace AvaloniaApplication3.Model
{
    public class Mainmodel
    {
      private  IDataAccess dataAccess;
        public event EventHandler<CarEventArgs> CarCreated;

        public List<Car> cars;
       public Mainmodel(IDataAccess acces)
        {
            dataAccess = acces;
            cars = new List<Car>();
            
        }

       

        public async Task<List<Car>> Load(string path)
        {
            return await dataAccess.Load("C:\\Users\\Bertok.attila\\Desktop\\asd.txt");
        }

        public void  Save(string path)
        {
            dataAccess.Save("C:\\Users\\Bertok.attila\\Desktop\\asd.txt", cars);
        }


        public void geeratecar(int num)
        {
            for (int i = 0; i < num; i++)
            {
                string name = "audi";
                int hp = 20 + i;
                int ev = 25 + i;
                string color = "yellow";
                Car car = new Car(name, hp, ev, color);
                cars.Add(car);
                
            }
        }
    }
}
