namespace jescobarExamen.Views;

public partial class Login : ContentPage
{

    private string[,] usuarios = new string[2, 2]
   {
        {"estudiante", "moviles"},
        {"uisrael", "2025"}
   };

    public Login()
    {
        InitializeComponent();
    }

    private void Iniciar_Clicked(object sender, EventArgs e)
    {
        string usuario = entryUsuario.Text;
        string clave = entryClave.Text;

        bool acceso = false;
        for (int i = 0; i < usuarios.GetLength(0); i++)
        {
            if (usuarios[i, 0] == usuario && usuarios[i, 1] == clave)
            {
                acceso = true;
                break;
            }
        }

        if (acceso)
        {
            Navigation.PushAsync(new Registro(usuario));
        }
        else
        {
            DisplayAlert("Error", "Usuario o contraseña incorrectos", "Aceptar");
        }


    }
}