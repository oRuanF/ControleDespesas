namespace ControleDespesas.Views;
public class MenuPage : FlyoutPage
{
    public MenuPage()
    {
        var menu = new VerticalStackLayout { Padding = 20, Spacing = 15 };
        menu.Children.Add(new Label { Text = "Controle de Despesas", FontSize = 24, FontAttributes = FontAttributes.Bold });
        Adicionar(menu, "Início", () => new InicioPage());
        Adicionar(menu, "Categorias", () => new CategoriasPage());
        Adicionar(menu, "Formas de pagamento", () => new FormasPage());
        Flyout = new ContentPage { Title = "Menu", Content = menu };
        Detail = new NavigationPage(new InicioPage());
        FlyoutLayoutBehavior = FlyoutLayoutBehavior.Popover;
    }
    private void Adicionar(VerticalStackLayout menu, string texto, Func<Page> pagina)
    {
        var botao = new Button { Text = texto };
        botao.Clicked += (s, e) => { Detail = new NavigationPage(pagina()); IsPresented = false; };
        menu.Children.Add(botao);
    }
}
public class InicioPage : ContentPage
{
    public InicioPage()
    {
        Title = "Início";
        var abrir = new Button { Text = "Resumo e lançamentos" };
        abrir.Clicked += async (s,e) => await Navigation.PushModalAsync(new AbasPage());
        var categorias = new Button { Text = "Categorias", BackgroundColor = Color.FromArgb("#60786D") };
        categorias.Clicked += async (s,e) => await Navigation.PushAsync(new CategoriasPage());
        var formas = new Button { Text = "Formas de pagamento", BackgroundColor = Color.FromArgb("#60786D") };
        formas.Clicked += async (s,e) => await Navigation.PushAsync(new FormasPage());
        var novo = new Button { Text = "+ Novo lançamento" };
        novo.Clicked += async (s,e) => await Navigation.PushModalAsync(new LancamentoPage(new ControleDespesas.Models.Lancamento()));
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 25, Spacing = 16, Children = { new Image { Source = "carteira.png", HeightRequest = 100 }, new Label { Text = "Controle de Despesas Pessoais", FontSize = 26, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center }, new Label { HorizontalTextAlignment = TextAlignment.Center, Text = "Organize suas receitas e despesas e acompanhe seu saldo. Use o menu lateral para gerenciar categorias e formas de pagamento." }, novo, abrir, categorias, formas, new Label { Text = "Controle local • SQLite", HorizontalTextAlignment = TextAlignment.Center, TextColor = Color.FromArgb("#62766D"), FontSize = 12 } } } };
    }
}
public class AbasPage : TabbedPage
{
    public AbasPage()
    {
        Title = "Minhas finanças";
        BarBackgroundColor = Color.FromArgb("#23634B");
        BarTextColor = Colors.White;
        SelectedTabColor = Colors.White;
        UnselectedTabColor = Color.FromArgb("#C6DED2");
        Children.Add(new ResumoPage()); Children.Add(new LancamentosPage());

    }
}