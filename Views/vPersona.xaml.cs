namespace dcasagalloS5.Views;
using dcasagalloS5.Models;

public partial class vPersona : ContentPage
{
    
    Persona personaSeleccionada;
    public vPersona()
	{
		InitializeComponent();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        App._personRepo.AddPerson(txtNombre.Text);
        lblStatus.Text = App._personRepo.Status;
    }

    private void btnListar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        List<Persona> people = App._personRepo.GetAllPerson();
        listaPersonas.ItemsSource = people;
    }

    private void btnActualizar_Clicked(object sender, EventArgs e)
    {
        if (personaSeleccionada != null)
        {
            personaSeleccionada.Name = txtNombre.Text;

            App._personRepo.UpdatePerson(personaSeleccionada);

            lblStatus.Text = App._personRepo.Status;

            listaPersonas.ItemsSource = App._personRepo.GetAllPerson();

            txtNombre.Text = "";
        }
    }

    private void btnEditar_Clicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        
        Persona person = (Persona)btn.CommandParameter;

        personaSeleccionada = person;

        txtNombre.Text = person.Name;
    }

    private void btnEliminar_Clicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;

        Persona person = (Persona)btn.CommandParameter;

        App._personRepo.DeletePerson(person);

        lblStatus.Text = App._personRepo.Status;

        listaPersonas.ItemsSource = App._personRepo.GetAllPerson();
    }
}