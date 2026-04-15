namespace PracticaG
{
    partial class Form1 : System.Windows.Forms.Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnFusionar = new Button();
            dgvTickets = new DataGridView();
            txtBuscar = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            // 
            // btnFusionar
            // 
            btnFusionar.Location = new Point(1012, 522);
            btnFusionar.Name = "btnFusionar";
            btnFusionar.Size = new Size(185, 87);
            btnFusionar.TabIndex = 0;
            btnFusionar.Text = "Mostrar Datos";
            btnFusionar.UseVisualStyleBackColor = true;
            btnFusionar.Click += btnFusionar_Click_1;
            // 
            // dgvTickets
            // 
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new Point(12, 55);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.Size = new Size(920, 662);
            dgvTickets.TabIndex = 1;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(12, 12);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "🔍 Buscar ticket por ID, Equipo o Problema...";
            txtBuscar.Size = new Size(920, 27);
            txtBuscar.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1281, 729);
            Controls.Add(txtBuscar);
            Controls.Add(dgvTickets);
            Controls.Add(btnFusionar);
            Name = "Form1";
            Text = "Data Fusion Arena";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnFusionar;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.TextBox txtBuscar;
    }
}