namespace MauiAppCadastroEventos.Views;

public partial class Cadastro : ContentPage
{
	public Cadastro()
	{
		InitializeComponent();

        //PropriedadesApp = (App)Application.Current;

        

        dt_inicio.MinimumDate = DateTime.Now;
        dt_inicio.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dt_termino.MinimumDate = dt_inicio.Date.AddDays(1);
        dt_termino.MaximumDate = dt_inicio.Date.AddYears(2);
    }




    private void dt_inicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_inicio = elemento.Date;

        dt_termino.MinimumDate = data_selecionada_inicio.AddDays(1);
        dt_termino.MaximumDate = data_selecionada_inicio.AddMonths(6);
    }

    private void Button_Clicked(object sender, EventArgs e)
    {

    }
}