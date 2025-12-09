using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using AvaloniaApplication3.Model;
using AvaloniaApplication3.Persistence;
using AvaloniaApplication3.ViewModels;
using AvaloniaApplication3.Views;

namespace AvaloniaApplication3;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);
        taskdataaccesc dataAccess = new taskdataaccesc();
        Mainmodel model = new Mainmodel(dataAccess);
        MainViewModel viewmodel = new MainViewModel(model);
        

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = viewmodel
            };
            
            viewmodel.Changeview += (s,e) =>
            {
                desktop.MainWindow.DataContext = e.Car;
                desktop.MainWindow.Content = new Carpanel();
               
            };
            viewmodel.ChangeBack += (s, e) =>
            {
                desktop.MainWindow.Content = new MainView
                {
                    DataContext = viewmodel
                };

            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainWindow
            {
                DataContext = viewmodel
            };
        }

        base.OnFrameworkInitializationCompleted();

       

    }
}
