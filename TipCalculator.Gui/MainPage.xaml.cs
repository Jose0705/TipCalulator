namespace TipCalculator.Gui
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void Calcular(object sender, EventArgs e)
        {
            decimal consumo = Convert.ToDecimal(importe.Text);
            decimal personas = Convert.ToDecimal(persona.Text);
            decimal porcentajePropina = Convert.ToDecimal(propina.Text);

            decimal importefinal = consumo * (porcentajePropina / 100);
            decimal propinafinal = importefinal / personas;
            decimal importefinal2 = consumo + importefinal;
            decimal importe_por_persona_final = importefinal2 / personas;

            propina2.Text = importefinal.ToString("C3");
            propinaxpersona.Text = propinafinal.ToString("C3");
            importefinales.Text = importefinal2.ToString("C3");
            importexpersona.Text = importe_por_persona_final.ToString("C3");
        }

        private void Limpiar(object sender, EventArgs e)
        {
            importe.Text = "";
            persona.Text = "";
            propina.Text = "";
            propinaxpersona.Text = "";
            importefinales.Text = "";
            importexpersona.Text = "";
            propina2.Text = "";

        }

    }
}
