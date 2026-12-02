namespace ControleDespesas.Views;
public static class Aviso
{
    public static void Mostrar(string texto)
    {
#if ANDROID
        Android.Widget.Toast.MakeText(Android.App.Application.Context, texto, Android.Widget.ToastLength.Short)?.Show();
#endif
    }
}