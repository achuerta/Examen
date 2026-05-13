using Newtonsoft.Json;
using Shared.Entities;
using Shared.Responses;

namespace ExamenView.Views;

public partial class frmPrincipal : Form
{
    public frmPrincipal()
    {
        InitializeComponent();
    }
    private async Task LoadData()
    {
        var api = new ApiExamen.ClsExamen(2);

        var data = await api.ConsultarTodos();
        if (data.WasSuccess)
        {
            dgExamen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgExamen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgExamen.DataSource = data!.Result;
        }
        else
        {
            MessageBox.Show(data.Message);
        }
    }

    private async void frmPrincipal_Load(object sender, EventArgs e)
    {
        await LoadData();
    }

    private async void btnNuevo_Click(object sender, EventArgs e)
    {
        using frmNuevo nuevo = new(new Examen { IdExamen = 0 }); //Se inicializa en 0 o en el contructor se inicializa en null el parametro
        nuevo.ShowDialog();
        await LoadData();
    }

    private async void dgExamen_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        var examen = (Examen)dgExamen!.CurrentRow!.DataBoundItem!;
        if (examen.IdExamen > 0)
        {
            using frmNuevo nuevo = new(examen);
            nuevo.ShowDialog();
            await LoadData();
        }
    }

    private async void eliminarExamenToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var examen = dgExamen!.CurrentRow!.DataBoundItem as Examen;
        if (examen is not null)
        {
            DialogResult result = MessageBox.Show($"Desea eliminar el examen {examen.Nombre}", "Examen", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var api = new ApiExamen.ClsExamen(2);
                var response = await api.EliminarExamen(examen.IdExamen);
                if (response.WasSuccess)
                {
                    MessageBox.Show(response.Result!);
                }
            }
        }
        
    }
}
