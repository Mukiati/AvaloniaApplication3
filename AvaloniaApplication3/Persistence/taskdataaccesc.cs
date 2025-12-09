using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaloniaApplication3.Model;

namespace AvaloniaApplication3.Persistence
{
    public class taskdataaccesc : IDataAccess
    {
        
        public async Task<List<Car>> Load(string path)
        {
            List<Car> cars = new List<Car>();
            using (StreamReader reader = new StreamReader(path))
            {
                try
                {
                    string numberofpeople = await reader.ReadLineAsync();

                    for (int i = 0; i < int.Parse(numberofpeople); i++)
                    {
                        string line = await reader.ReadLineAsync();
                        string[] data = line.Split(",");
                        Car car = new Car(data[0], int.Parse(data[1]), int.Parse(data[2]), data[3]);
                        cars.Add(car);
                    }
                }
                catch (Exception e)
                {

                    
                }
                
            }
            return cars;
            
                
            
            
        }

        public async Task Save(string path, List<Car> cars)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                try
                {
                    string num = cars.Count.ToString();
                    await writer.WriteLineAsync(num);
                    for (int i = 0; i < cars.Count; i++)
                    {
                        string line = cars[i].ToString();
                        await writer.WriteLineAsync(line);
                    }
                }
                catch (Exception)
                {


                }
            }
        }
    }
}
