using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace PracticaG
{
    // 1. EL MOLDE UNIVERSAL
    public class TicketUnificado
    {
        public string ID { get; set; }
        public string Sucursal { get; set; }
        public string Equipo { get; set; }
        public string Problema { get; set; }
        public string Categoria { get; set; }
        public string Prioridad { get; set; }
        public DateTime FechaReporte { get; set; }
    }

    // 2. LOS LECTORES (CSV, JSON, SQL)
    public class LectorCSV
    {
        public List<TicketUnificado> Leer(string ruta)
        {
            var lista = new List<TicketUnificado>();
            if (!File.Exists(ruta)) return lista;

            using (StreamReader lector = new StreamReader(ruta))
            {
                lector.ReadLine(); 
                string linea;
                while ((linea = lector.ReadLine()) != null)
                {
                    string[] d = linea.Split(',');
                    lista.Add(new TicketUnificado { ID = d[0], Sucursal = d[1], Equipo = d[2], Problema = d[3], Categoria = d[4], Prioridad = d[5], FechaReporte = DateTime.Parse(d[6]) });
                }
            }
            return lista;
        }
    }

    public class LectorJSON
    {
        public List<TicketUnificado> Leer(string ruta)
        {
            if (!File.Exists(ruta)) return new List<TicketUnificado>();
            string contenido = File.ReadAllText(ruta);
            return JsonSerializer.Deserialize<List<TicketUnificado>>(contenido) ?? new List<TicketUnificado>();
        }
    }

    public class LectorSQL
    {
        private string cadena = @"Server=HPCOMPUTER18\SQLEXPRESS01;Database=OficinaBD;Integrated Security=True;TrustServerCertificate=True;";

        public List<TicketUnificado> Leer()
        {
            var lista = new List<TicketUnificado>();
            try
            {
                using (SqlConnection cnx = new SqlConnection(cadena))
                {
                    cnx.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ID, Sucursal, Equipo, Problema, Categoria, Prioridad, FechaReporte FROM TicketsCentral", cnx))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new TicketUnificado { ID = reader.GetString(0), Sucursal = reader.GetString(1), Equipo = reader.GetString(2), Problema = reader.GetString(3), Categoria = reader.GetString(4), Prioridad = reader.GetString(5), FechaReporte = reader.GetDateTime(6) });
                        }
                    }
                }
            }
            catch { /* Ignoramos errores de SQL para que el programa no colapse */ }
            return lista;
        }
    }

    // 3. EL PROCESADOR (Diccionarios y Ordenamiento)
    public class ProcesadorTickets
    {
        public Dictionary<string, TicketUnificado> IndicePorID = new Dictionary<string, TicketUnificado>();
        public Dictionary<string, List<TicketUnificado>> AgrupacionPorCategoria = new Dictionary<string, List<TicketUnificado>>();
        public List<TicketUnificado> TicketsLimpios = new List<TicketUnificado>();
        public int Duplicados = 0;

        public void ProcesarDatos(List<TicketUnificado> crudos)
        {
            foreach (var t in crudos)
            {
                if (IndicePorID.ContainsKey(t.ID)) { Duplicados++; continue; }

                IndicePorID.Add(t.ID, t);
                TicketsLimpios.Add(t);

                if (!AgrupacionPorCategoria.ContainsKey(t.Categoria))
                    AgrupacionPorCategoria.Add(t.Categoria, new List<TicketUnificado>());

                AgrupacionPorCategoria[t.Categoria].Add(t);
            }
        }

        public void OrdenarPorFecha()
        {
            int n = TicketsLimpios.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (TicketsLimpios[j].FechaReporte < TicketsLimpios[j + 1].FechaReporte)
                    {
                        var temp = TicketsLimpios[j];
                        TicketsLimpios[j] = TicketsLimpios[j + 1];
                        TicketsLimpios[j + 1] = temp;
                    }
                }
            }
        }
    }
}