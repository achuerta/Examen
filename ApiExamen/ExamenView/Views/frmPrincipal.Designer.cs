namespace ExamenView.Views
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgExamen = new DataGridView();
            btnNuevo = new Button();
            cmEliminar = new ContextMenuStrip(components);
            eliminarExamenToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgExamen).BeginInit();
            cmEliminar.SuspendLayout();
            SuspendLayout();
            // 
            // dgExamen
            // 
            dgExamen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dgExamen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgExamen.Location = new Point(12, 100);
            dgExamen.Name = "dgExamen";
            dgExamen.RowHeadersVisible = false;
            dgExamen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgExamen.Size = new Size(574, 450);
            dgExamen.TabIndex = 0;
            dgExamen.CellContentDoubleClick += dgExamen_CellContentDoubleClick;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(12, 12);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(121, 33);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "Nuevo Examen";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // cmEliminar
            // 
            cmEliminar.Items.AddRange(new ToolStripItem[] { eliminarExamenToolStripMenuItem });
            cmEliminar.Name = "cmEliminar";
            cmEliminar.ShowCheckMargin = true;
            cmEliminar.Size = new Size(203, 48);
            // 
            // eliminarExamenToolStripMenuItem
            // 
            eliminarExamenToolStripMenuItem.Name = "eliminarExamenToolStripMenuItem";
            eliminarExamenToolStripMenuItem.Size = new Size(202, 22);
            eliminarExamenToolStripMenuItem.Text = "Eliminar Examen";
            eliminarExamenToolStripMenuItem.Click += eliminarExamenToolStripMenuItem_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(598, 562);
            Controls.Add(btnNuevo);
            Controls.Add(dgExamen);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            Load += frmPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)dgExamen).EndInit();
            cmEliminar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgExamen;
        private Button btnNuevo;
        private ContextMenuStrip cmEliminar;
        private ToolStripMenuItem eliminarExamenToolStripMenuItem;
    }
}