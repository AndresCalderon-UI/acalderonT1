using System.Text.RegularExpressions;

namespace acalderonT1.Views;

public partial class vInicio : ContentPage
{
	public vInicio()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
            if (pkIdent.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtNumero.Text) ||
                string.IsNullOrWhiteSpace(txtApellidoPaterno.Text) || string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) || string.IsNullOrWhiteSpace(txtConfCorreo.Text))
            {
                DisplayAlert("Error", "Complete todos los campos requeridos", "OK");
                return;
            }

            string tipo = pkIdent.SelectedItem.ToString();
            if (tipo == "CÉDULA" && txtNumero.Text.Length != 10)
            {
                DisplayAlert("Error", "La cédula debe tener 10 dígitos", "OK");
                return;
            }
            // Para validar que los correos son iguales
            if (txtCorreo.Text != txtConfCorreo.Text)
            {
                DisplayAlert("Error", "Los correos deben coincidir", "OK");
                return;
            }

            //Para validar que solo se ingresen letras
            if (!Regex.IsMatch(txtNombres.Text, @"^[a-zA-Z\s]+$") || !Regex.IsMatch(txtApellidoPaterno.Text, @"^[a-zA-Z\s]+$"))
            {
                DisplayAlert("Error", "Los nombres y apellidos deben contener solo letras", "OK");
                return;
            }

            string texto =
                $"FORMULARIO DE INSCRIPCIÓN\n\n" +
                $"Identificación: {tipo}\n" +
                $"Número: {txtNumero.Text}\n" +
                $"Apellidos: {txtApellidoPaterno.Text} {txtApellidoMaterno.Text}\n" +
                $"Nombres: {txtNombres.Text}\n" +
                $"Teléfono: {txtTelefono.Text}\n" +
                $"Correo: {txtCorreo.Text}\n" +
                $"Carrera: {pkCarrera.SelectedItem}\n" +
                $"Modalidad: {pkModalidad.SelectedItem}\n" +
                $"Campus: {pkCampus.SelectedItem}\n";

            // Para generar el archivo de texto en el escritorio
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "formulario_inscripcion.txt");
            File.WriteAllText(ruta, texto);

            DisplayAlert("MENSAJE", $"Archivo guardado en:\n{ruta}", "OK");
        }
		catch (Exception ex)
		{

			Console.WriteLine(ex.Message);
		}
    }
}