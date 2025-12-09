using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaloniaApplication3.Model;

namespace AvaloniaApplication3.Persistence
{
    public  interface IDataAccess
    {
        // void
        Task Save(string path,List<Car> cars);

        //reutn  listát
        Task<List<Car>> Load(string path);
    }
}
