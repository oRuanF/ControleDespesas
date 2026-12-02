using ControleDespesas.Views;
namespace ControleDespesas;
public partial class App : Application
{
    public App() { InitializeComponent(); }
    protected override Window CreateWindow(IActivationState? activationState) => new Window(new MenuPage());
}