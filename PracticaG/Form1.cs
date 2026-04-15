using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PracticaG
{
    public partial class Form1 : Form
    {
        
        ProcesadorTickets procesadorGlobal = new ProcesadorTickets();

        public Form1()
        {
            InitializeComponent();

            // Conectamos los súper poderes visuales
            dgvTickets.CellFormatting += DgvTickets_CellFormatting;
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
        }

       

        // --- SEMÁFORO DE COLORES ---
        private void DgvTickets_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTickets.Columns[e.ColumnIndex].DataPropertyName == "Prioridad" && e.Value != null)
            {
                string prioridad = e.Value.ToString();

                if (prioridad == "Crítica")
                {
                    e.CellStyle.BackColor = Color.DarkRed;
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.Font = new Font(dgvTickets.Font, FontStyle.Bold);
                }
                else if (prioridad == "Alta")
                {
                    e.CellStyle.BackColor = Color.DarkOrange;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }

        // --- BUSCADOR EN TIEMPO REAL ---
        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (procesadorGlobal == null || procesadorGlobal.TicketsLimpios.Count == 0) return;

            string textoBusqueda = txtBuscar.Text.ToLower();
            List<TicketUnificado> ticketsFiltrados = new List<TicketUnificado>();

            foreach (var ticket in procesadorGlobal.TicketsLimpios)
            {
                if (ticket.ID.ToLower().Contains(textoBusqueda) ||
                    ticket.Equipo.ToLower().Contains(textoBusqueda) ||
                    ticket.Problema.ToLower().Contains(textoBusqueda))
                {
                    ticketsFiltrados.Add(ticket);
                }
            }

            dgvTickets.DataSource = null;
            dgvTickets.DataSource = ticketsFiltrados;
        }

        
        private void DibujarGraficaSegura(Dictionary<string, List<TicketUnificado>> agrupacion)
        {
            foreach (Control c in this.Controls)
            {
                if (c is Chart) { this.Controls.Remove(c); break; }
            }

            Chart grafica = new Chart();
            grafica.ChartAreas.Add(new ChartArea());
            grafica.Size = new Size(350, 300);
            grafica.Location = new Point(dgvTickets.Right + 20, 20);

            Series serie = new Series("Categorías");
            serie.ChartType = SeriesChartType.Column;

            foreach (var grupo in agrupacion)
            {
                serie.Points.AddXY(grupo.Key, grupo.Value.Count);
            }

            grafica.Series.Add(serie);
            this.Controls.Add(grafica);
        }

        private void btnFusionar_Click_1(object sender, EventArgs e)
        {
            try
            {
                // 1. RECOLECCIÓN
                List<TicketUnificado> todos = new List<TicketUnificado>();
                todos.AddRange(new LectorCSV().Leer(@"C:\DataFusion\datos_norte.csv"));
                todos.AddRange(new LectorJSON().Leer(@"C:\DataFusion\datos_sur.json"));
                todos.AddRange(new LectorSQL().Leer());

                // 2. PROCESAMIENTO
                procesadorGlobal = new ProcesadorTickets();
                procesadorGlobal.ProcesarDatos(todos);
                procesadorGlobal.OrdenarPorFecha();

                // 3. TABLA VISUAL
                dgvTickets.DataSource = null;
                dgvTickets.DataSource = procesadorGlobal.TicketsLimpios;

                // 4. GRÁFICA
                DibujarGraficaSegura(procesadorGlobal.AgrupacionPorCategoria);

                MessageBox.Show($"¡Fusión Exitosa!\nTickets procesados: {procesadorGlobal.TicketsLimpios.Count}\nDuplicados omitidos: {procesadorGlobal.Duplicados}", "Data Fusion Arena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error durante la fusión: " + ex.Message);
            }
        }
    }
}