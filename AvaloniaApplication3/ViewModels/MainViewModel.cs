using System;
using System.Collections.ObjectModel;
using AvaloniaApplication3.Model;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication3.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private Mainmodel _model;
    public string Name { get; set; }
    public int Hp { get; set; }

    public int Ev { get; set; }
    public string Color { get; set; }


    public RelayCommand Addcar { get; set; }
    public RelayCommand Savecar { get; set; }
    public RelayCommand Loadcar { get; set; }

    public ObservableCollection<Car> Car { get; set; }
   

    public event EventHandler<CarEventArgs> Changeview;

    public event EventHandler<CarEventArgs> ChangeBack;

    public MainViewModel(Mainmodel model)
    {
        _model = model;
        _model.CarCreated += _model_carcreated;
        Car = new ObservableCollection<Car>();
        Addcar = new RelayCommand(addcar);
        Savecar = new RelayCommand(() => { model.Save("asd");});
        Loadcar = new RelayCommand(() => { List<Car> newcar = await model.Load("asd");
            foreach (Car item in newcar)
            {
                item.Delete = new RelayCommand(() => { Car.Remove(item); });
                item.EditCommand = new RelayCommand(() => ChangeBack.Invoke(this, new CarEventArgs(item)));
                Car.Add(item);
            }
        });
        //_model.geeratecar(5);
       
        
    }

    private void _model_carcreated(object? sender, CarEventArgs e)
    {
        Car suzuki = new Car(Name, Hp, Ev, Color);
        suzuki.Delete = new RelayCommand(() => Car.Remove(suzuki));
        suzuki.Info = new RelayCommand(() => Changeview.Invoke(this, new CarEventArgs(suzuki)));
        suzuki.EditCommand = new RelayCommand(() => ChangeBack.Invoke(this, new CarEventArgs(suzuki)));
        Car.Add(suzuki);
    }

    private void addcar()
    {

        Car suzuki = new Car(Name, Hp, Ev, Color);
        suzuki.Delete = new RelayCommand(() => Car.Remove(suzuki));
        suzuki.Info = new RelayCommand(() => Changeview.Invoke(this, new CarEventArgs(suzuki)));
        suzuki.EditCommand = new RelayCommand(() => ChangeBack.Invoke(this, new CarEventArgs(suzuki)));
        Car.Add(suzuki);

    }
}
