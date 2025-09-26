using System.IO;
using EspacioCadeteria;
using EspacioCadete;
using System.Text.Json;

namespace EspacioCargaDatos
{
    public interface IAccesoADatos
    {
        Cadeteria CargaDatos(string rutaCadeteria, string rutaCadetes);
    }
    public class AccesoADatosCSV : IAccesoADatos
    {
        public Cadeteria CargaDatos(string rutaCadeteria, string rutaCadetes)
        {
            string[] lineaCadeteria = File.ReadAllLines(rutaCadeteria);
            string[] camposCadeteria = lineaCadeteria[0].Split(',');
            string nombreCadeteria = camposCadeteria[0];
            string telCadeteria = camposCadeteria[1];

            Cadeteria cadeteria = new Cadeteria(nombreCadeteria, telCadeteria);

            string[] lineasCadetes = File.ReadAllLines(rutaCadetes);
            foreach (var linea in lineasCadetes)
            {
                string[] campos = linea.Split(',');
                int id = int.Parse(campos[0]);
                string nombre = campos[1];
                string direccion = campos[2];
                string telefono = campos[3];

                Cadete cadete = new Cadete(id, nombre, direccion, telefono);
                cadeteria.ListaCadetes.Add(cadete);
            }
            return cadeteria;
        }
    }

    public class AccesoADatosJSON : IAccesoADatos
    {
        public Cadeteria CargaDatos(string rutaCadeteria, string rutaCadetes)
        {
            try
            {
                // Leer y deserializar cadetería
                string jsonCadeteria = File.ReadAllText(rutaCadeteria);
                Cadeteria cadeteria = JsonSerializer.Deserialize<Cadeteria>(jsonCadeteria);

                // Leer y deserializar cadetes
                string jsonCadetes = File.ReadAllText(rutaCadetes);
                List<Cadete> cadetes = JsonSerializer.Deserialize<List<Cadete>>(jsonCadetes);

                foreach (var c in cadetes)
                {
                    cadeteria.ListaCadetes.Add(c);
                }

                return cadeteria;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}