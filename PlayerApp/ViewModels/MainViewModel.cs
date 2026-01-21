using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using PlayerApp.Models;
using PlayerApp.Services.Configuration;
using Splat;

namespace PlayerApp.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    [ObservableProperty] 
    private string _greeting = "Welcome to Avalonia!";

    private PixelPoint? _position;
    
    private readonly Configuration _configuration;

    public MainViewModel()
    {
        var service = Locator.Current.GetService<IConfigurationService>()!;
        _configuration = service.Get();
        _position = new PixelPoint().WithX(_configuration.Location.X).WithY(_configuration.Location.Y);
    }

    #region  public

    public int Width
    {
        get => _configuration.Size.Width;
        set => SetProperty(_configuration.Size.Width, value, _configuration.Size, (c, v) => c.Width = v);
    }

    public int Height
    {
        get => _configuration.Size.Height;
        set => SetProperty(_configuration.Size.Height, value, _configuration.Size, (c, v) => c.Height = v);
    }


    public PixelPoint Position
    {
        get => _position ?? new PixelPoint();
        set
        {
            SetProperty(ref _position, value);
            _configuration.Location.WithX(value.X).WithY(value.Y);
        }
    }

    #endregion
    
}