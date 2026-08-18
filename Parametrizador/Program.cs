using Generador_de_etiquetas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parametrizador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Verificar 2 parámetros
            if (args.Length != 3)
            {
                Console.WriteLine("Error: Se requieren 3 parámetros.");
                Console.WriteLine("Uso: programa.exe <string_param> <int_param> <string_param>");
                return;
            }

            string param1 = args[0];

            if (!int.TryParse(args[1], out int param2))
            {
                Console.WriteLine("Error: El segundo parámetro debe ser un número entero.");
                return;
            }

            string param3 = args[2];

            string empresa = Backend.checkReference(param1, out _, out _);
            if (empresa == "")
            {
                Console.WriteLine($@"La referencia {param1} no ha sido encontrada.");
                return;
            }

            Console.WriteLine($"Parámetro 1 (string): {param1}");
            Console.WriteLine($"Parámetro 2 (int): {param2}");
            Console.WriteLine($"Parámetro 3 (string): {param3}");

            DataTable dt = new DataTable();
            dt.Columns.Add("REFERENCIA", typeof(string));
            dt.Columns.Add("CANTIDAD", typeof(int));
            dt.Columns.Add("LOTE", typeof(string));
            dt.Columns.Add("EMPRESA", typeof(string));
            dt.Columns.Add("TIPO", typeof(string));

            DataRow dr = dt.NewRow();
            dr["REFERENCIA"] = param1;
            dr["CANTIDAD"] = param2;
            dr["LOTE"] = param3;
            dr["EMPRESA"] = empresa;
            dr["TIPO"] = "MASTER";
            dt.Rows.Add(dr);
            Form1 form = new Form1();
            Console.WriteLine(form.Generar(dt,0, false));
            form.Close();
        }
    }
}
