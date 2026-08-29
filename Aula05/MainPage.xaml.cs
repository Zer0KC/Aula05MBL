using Xamarin.Google.Crypto.Tink.Shaded.Protobuf;

namespace Aula05
{
    public partial class MainPage : ContentPage
    {
        int gorjeta;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Gorjeta15PorcentoBotao_Clicked(object sender, EventArgs e)
        {

            gorjeta = 15;

        }

        private void Gorjeta20PorcentoBotao_Clicked(object sender, EventArgs e)
        {

        }

        private void ArredondarParaBaixoBotao_Clicked(object sender, EventArgs e)
        {

        }

        private void ArredondarParaCimaBotao_Clicked(object sender, EventArgs e)
        {

        }

        private void SelecionarPorcentagemGorjetaSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {

            PorcentagemGorjetaLabel.Text = $"(PorcentagemGorjetaSlider.Value)";

        }
    }
}
