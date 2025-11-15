using MauiAppCadastroEventos.Models;
using System.Diagnostics;
using System.Threading.Tasks;

namespace MauiAppCadastroEventos.Views;


public partial class Cadastro : ContentPage
{
	public Cadastro()
	{
		InitializeComponent();

        
        dt_inicio.MinimumDate = DateTime.Now;
        dt_inicio.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dt_termino.MinimumDate = dt_inicio.Date.AddDays(1);
        dt_termino.MaximumDate = dt_inicio.Date.AddYears(2);
    }


    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            double custo;
            if (!double.TryParse(custo_participante_evento.Text, out custo))
            {
                await DisplayAlert("Erro", "Digite um valor válido para o custo.", "OK");
                return;
            }
            Evento h = new Evento
            {
                NomeEvento = nome_evento.Text,
                DataInicio= dt_inicio.Date,
                DataTermino = dt_termino.Date,
                QtdParticipantes = Convert.ToInt32(num_participante.Value),
                LocalEvento = local_evento.Text,
                CustoParticipante = custo
            };

            await Navigation.PushAsync(new EventoCadastrado(h));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "Ok");
        }

       
        
    }

    private void dt_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_inicio = elemento.Date;

        dt_termino.MinimumDate = data_selecionada_inicio.AddDays(1);
        dt_termino.MaximumDate = data_selecionada_inicio.AddMonths(6);
    }

    
}
