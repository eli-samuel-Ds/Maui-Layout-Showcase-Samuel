namespace Practica3_Layouts_Eli_Samuel;

public partial class CaculadoraPage : ContentPage
{
    double primerNumero = 0;
    string operacionActual = "";
    bool esNuevaOperacion = true;

    public CaculadoraPage()
    {
        InitializeComponent();
    }

    private void OnNumeroClicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;

        if (lblResultado.Text == "0" || esNuevaOperacion)
        {
            lblResultado.Text = btn.Text;
            esNuevaOperacion = false;
        }
        else
        {
            lblResultado.Text += btn.Text;
        }
    }

    private void OnOperadorClicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        esNuevaOperacion = true;
        operacionActual = btn.Text;
        if (double.TryParse(lblResultado.Text, out double result))
        {
            primerNumero = result;
        }
    }

    private void OnIgualClicked(object sender, EventArgs e)
    {
        double segundoNumero = 0;
        double.TryParse(lblResultado.Text, out segundoNumero);

        double resultadoFinal = 0;

        if (operacionActual == "+") 
            resultadoFinal = primerNumero + segundoNumero;

        if (operacionActual == "-") 
            resultadoFinal = primerNumero - segundoNumero;

        if (operacionActual == "*") 
            resultadoFinal = primerNumero * segundoNumero;

        if (operacionActual == "/")
        {
            if (segundoNumero != 0)
                resultadoFinal = primerNumero / segundoNumero;
            else
                resultadoFinal = 0;
        }

        lblResultado.Text = resultadoFinal.ToString();
        esNuevaOperacion = true;
    }

    private void OnBorrarClicked(object sender, EventArgs e)
    {
        lblResultado.Text = "0";
        primerNumero = 0;
        operacionActual = "";
        esNuevaOperacion = true;
    }
}