using Avalonia;
using Avalonia.Controls;

namespace PlayerApp.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        //this.Bind(ViewModel, vm => vm.Position, v => v.Position);
    }
}