using Shared.Entities;
using Shared.Responses;

namespace ExamenView.Views
{
    public partial class frmNuevo : Form
    {
        private Examen _examen;
        public frmNuevo(Examen examen)
        {
            InitializeComponent();
            _examen = examen;
            if (_examen.IdExamen > 0)
            {
                btnAceptar.Text = "Editar examen";
                this.Text = "Editar Examen";
                txtNombre.Text = _examen.Nombre!;
                txtDescripcion.Text = _examen.Descripcion!;

            }
            else
            {
                btnAceptar.Text = "Agregar Examen";
                this.Text = "Agregar Examene";
            }
        }

        private async void btnAceptar_Click(object sender, EventArgs e)
        {
            var api = new ApiExamen.ClsExamen(2);

            var examen = new Examen
            {
                IdExamen = _examen.IdExamen > 0 ? _examen.IdExamen : 0,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text
            };

            ActionResponse<string> response = new();


            if (_examen.IdExamen > 0)
            {
                response = await api.ActualizarExamen(examen);
            }
            else
            {
                response = await api.AgregarExamen(examen);
            }

            if (response.WasSuccess)
            {
                MessageBox.Show(response.Result!);
                this.Close();
            }
            else
            {
                MessageBox.Show(response.Message!);
            }
        }
    }
}
