using System.Threading.Tasks;

namespace SupliMed.Views;

public partial class LoadingPage : ContentPage
{
    bool _running = true;

    public LoadingPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Inicia a animação das bolinhas (não bloqueante)
        _ = AnimateDots();

        // Simule carregamentos aqui (ex.: init, checagens, restore session)
        // await InitAsync();
        await Task.Delay(3200); // placeholder

        // Faz um fade OUT desta tela
        await this.FadeTo(0, 350, Easing.CubicOut);
        _running = false;

        // Cria a tela inicial já com Opacity=0 para FADE IN
        var next = new MainPage { Opacity = 0 };

        // Corrige possível referência nula de Application.Current
        if (Application.Current != null)
        {
            Application.Current.MainPage = next;
            await next.FadeTo(1, 350, Easing.CubicIn);
        }
    }

    async Task AnimateDots()
    {
        var dots = new View[] { Dot1, Dot2, Dot3 };
        int i = 0;

        while (_running)
        {
            var dot = dots[i % 3];
            // pulso: sobe levemente e aumenta opacidade
            var t1 = dot.TranslateTo(0, -4, 180, Easing.SinOut);
            var o1 = dot.FadeTo(1, 180);
            await Task.WhenAll(t1, o1);

            // volta ao lugar reduzindo opacidade
            var t2 = dot.TranslateTo(0, 0, 180, Easing.SinIn);
            var o2 = dot.FadeTo(0.3, 180);
            await Task.WhenAll(t2, o2);

            i++;
        }
    }
}