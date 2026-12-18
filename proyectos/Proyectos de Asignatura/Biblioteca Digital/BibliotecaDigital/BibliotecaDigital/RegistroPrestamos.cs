using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace BibliotecaDigital
{
    internal sealed class RegistroPrestamos
    {
        private readonly string archivo;

        public RegistroPrestamos(string archivo)
        {
            this.archivo = Path.GetFullPath(archivo);
        }

        public string[] Activos()
        {
            return Cargar().Elements("libro").Select(item => (string)item.Attribute("titulo")).ToArray();
        }

        public void Prestar(Libro libro)
        {
            XElement registros = Cargar();
            if (Encontrar(registros, libro) != null) throw new InvalidOperationException("Este libro ya está prestado.");
            registros.Add(new XElement("libro",
                new XAttribute("titulo", libro.Titulo),
                new XAttribute("autor", libro.Autor),
                new XAttribute("anio", libro.Anio),
                new XAttribute("fecha", DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
            Guardar(registros);
        }

        public void Devolver(Libro libro)
        {
            XElement registros = Cargar();
            XElement registro = Encontrar(registros, libro);
            if (registro == null) throw new InvalidOperationException("Este libro no tiene un préstamo activo.");
            registro.Remove();
            Guardar(registros);
        }

        private static XElement Encontrar(XElement registros, Libro libro)
        {
            return registros.Elements("libro").FirstOrDefault(item =>
                (string)item.Attribute("titulo") == libro.Titulo &&
                (string)item.Attribute("autor") == libro.Autor &&
                (int?)item.Attribute("anio") == libro.Anio);
        }

        private XElement Cargar()
        {
            return File.Exists(archivo) ? XElement.Load(archivo) : new XElement("prestamos");
        }

        private void Guardar(XElement registros)
        {
            string temporal = archivo + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                registros.Save(temporal);
                if (File.Exists(archivo)) File.Replace(temporal, archivo, null);
                else File.Move(temporal, archivo);
            }
            finally
            {
                if (File.Exists(temporal)) File.Delete(temporal);
            }
        }
    }
}
