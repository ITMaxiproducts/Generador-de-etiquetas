using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Generador_de_etiquetas.Reports;
using log4net.Filter;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using File = System.IO.File;
using RadioButton = System.Windows.Forms.RadioButton;
using TextBox = System.Windows.Forms.TextBox;

namespace Generador_de_etiquetas
{
    public partial class Form1 : Form
    {
        private enum Tipo
        {
            Manual = 0,
            Sage = 1
        }

        #region confManual
        private string basePath = "Reports\\";

        private string ohyeahdosificado_in = $"ohyeahdosif.rpt";
        public string ohyeahdosificado_out = $"ohyeahdosif";

        private string ohyeahcajamaster_in = "ohyeahcajamaster.rpt";
        public string ohyeahcajamaster_out = "ohyeahcajamaster";

        private string maximaster_in = "maximaster.rpt";
        public string maximaster_out = "maximaster";

        private string maxidosif_in = "maxidosif.rpt";
        public string maxidosif_out = "maxidosif";

        private string maxidisplay_in = "maxidisplay.rpt";
        public string maxidisplay_out = "maxidisplay";

        private string honestgreenmaster_in = "honestgreenmaster.rpt";
        public string honestgreenmaster_out = "honestgreenmaster";

        private string honestgreendosif_in = "honestgreendosif.rpt";
        public string honestgreendosif_out = "honestgreendosif";

        private string honestgreendisplay_in = "honestgreendisplay.rpt";
        public string honestgreendisplay_out = "honestgreendisplay";


        private Dictionary<string,string> design = new Dictionary<string,string>
        {
            { "MAXI|DISPLAY", "8x2.png" },
            { "MAXI|MASTER", "2x2.png" },
            { "MAXI|DOSIF", "5x3.png" },

            { "HG|DISPLAY", "8x2.png" },
            { "HG|MASTER", "2x2.png" },
            { "HG|DOSIF", "5x3.png" },

            { "OHYEAH|MASTER", "2x2.png" },
            { "OHYEAH|DOSIF", "5x3.png" },
            { "SAGEMASTER", "2x2.png" },
            { "SAGEDISPLAY", "5x2.png" },
            { "SAGEDOSIF", "4x2.png" },
        };
        #endregion

        #region confsage
        private string ohyeahdosificadosage_in = $"ohyeahdosifsage.rpt";
        public string ohyeahdosificadosage_out = $"ohyeahdosifsage.pdf";

        private string ohyeahcajamastersage_in = "ohyeahcajamastersage.rpt";
        public string ohyeahcajamastersage_out = "ohyeahcajamastersage.pdf";

        private string maximastersage_in = "maximastersage.rpt";
        public string maximastersage_out = "maximastersage.pdf";

        private string maxidosifsage_in = "maxidosifsage.rpt";
        public string maxidosifsage_out = "maxidosifsage.pdf";

        private string maxidisplaysage_in = "maxidisplaysage.rpt";
        public string maxidisplaysage_out = "maxidisplaysage.pdf";

        private string ohyeahdisplaysage_in = "ohyeahdisplaysage.rpt";
        public string ohyeahdisplaysage_out = "ohyeahdisplaysage.pdf";
        #endregion

        private Tipo menu = Tipo.Manual;

        DataTable pedido = new DataTable();
        public Form1(string path):this()
        {
            Properties.Settings.Default.RutaSalida = path;
            Properties.Settings.Default.Save(); // ← Persistir
            inicializadorRutas();
        }
        public Form1()
        {
            InitializeComponent();
            InstalarFuentesDesdeCarpeta("Fuentes");
            inicializadorRutas();
        }

        public void inicializadorRutas()
        {
            string PathOut = Properties.Settings.Default.RutaSalida;
            string ruta = $"{PathOut}";

            if (!Directory.Exists(ruta))
            {
                Directory.CreateDirectory(ruta);
                Console.WriteLine("Directorio creado: " + ruta);
            }
            else
            {
                Console.WriteLine("La ruta ya existe.");
            }

            #region initManual
            ohyeahdosificado_in = $"{basePath}{ohyeahdosificado_in}";
            ohyeahdosificado_out = $"{PathOut}{ohyeahdosificado_out}";

            ohyeahcajamaster_in = $"{basePath}{ohyeahcajamaster_in}";
            ohyeahcajamaster_out = $"{PathOut}{ohyeahcajamaster_out}";

            maximaster_in = $"{basePath}{maximaster_in}";
            maximaster_out = $"{PathOut}{maximaster_out}";

            maxidosif_in = $"{basePath}{maxidosif_in}";
            maxidosif_out = $"{PathOut}{maxidosif_out}";

            maxidisplay_in = $"{basePath}{maxidisplay_in}";
            maxidisplay_out = $"{PathOut}{maxidisplay_out}";

            honestgreenmaster_in = $"{basePath}{honestgreenmaster_in}";
            honestgreenmaster_out = $"{PathOut}{honestgreenmaster_out}";

            honestgreendosif_in = $"{basePath}{honestgreendosif_in}";
            honestgreendosif_out = $"{PathOut}{honestgreendosif_out}";

            honestgreendisplay_in = $"{basePath}{honestgreendisplay_in}";
            honestgreendisplay_out = $"{PathOut}{honestgreendisplay_out}";
            #endregion

            #region initSage
            ohyeahdosificadosage_in = $"{basePath}{ohyeahdosificadosage_in}";
            ohyeahdosificadosage_out = $"{PathOut}{ohyeahdosificadosage_out}";

            ohyeahcajamastersage_in = $"{basePath}{ohyeahcajamastersage_in}";
            ohyeahcajamastersage_out = $"{PathOut}{ohyeahcajamastersage_out}";

            maximastersage_in = $"{basePath}{maximastersage_in}";
            maximastersage_out = $"{PathOut}{maximastersage_out}";

            maxidosifsage_in = $"{basePath}{maxidosifsage_in}";
            maxidosifsage_out = $"{PathOut}{maxidosifsage_out}";

            maxidisplaysage_in = $"{basePath}{maxidisplaysage_in}";
            maxidisplaysage_out = $"{PathOut}{maxidisplaysage_out}";

            ohyeahdisplaysage_in = $"{basePath}{ohyeahdisplaysage_in}";
            ohyeahdisplaysage_out = $"{PathOut}{ohyeahdisplaysage_out}";
            #endregion
        }

        public string Generar(DataTable dt, int _tipo = 0, bool show = true)
        {
            string resultado = "";
            if (Enum.IsDefined(typeof(Tipo), _tipo))
            {
                Tipo menu = (Tipo)_tipo;
                switch (menu)
                {
                    #region manual
                    case Tipo.Manual:

                        if (dt != null && dt.Rows.Count > 0)
                        {
                            DataTable data = new DataTable();
                            string message = "";
                            foreach (DataRow dr in dt.Rows)
                            {
                                string referencia = dr.Field<string>("REFERENCIA").Trim();
                                int cantidad = dr.Field<int>("CANTIDAD");
                                string empresaText = dr.Field<string>("EMPRESA").Trim();
                                int empresa = empresaText == "MAXI" ? 2 : (empresaText == "OH YEAH" ? 3 : 1);
                                List<bool> bools = new List<bool>() { false, false, false };
                                // MASTER, DOSIFICADO, DISPLAY
                                string tipo = dr.Field<string>("TIPO").Trim();
                                switch (tipo)
                                {
                                    case "MASTER":
                                        bools[0] = true;
                                        break;
                                    case "DOSIFICADO":
                                        bools[1] = true;
                                        break;
                                    case "DISPLAY":
                                        bools[2] = true;
                                        break;
                                }
                                string lote = dr.Field<string>("LOTE").Trim();

                                DataTable info = Backend.getInfo(referencia, cantidad, lote, empresa, bools[0], bools[1], bools[2]);

                                if (data.Rows.Count == 0)
                                {
                                    data = info.Clone();
                                }

                                info.TableName = "DataTable1";
                                DataSet ds = new DataSet();
                                ds.DataSetName = "DataSet1";
                                ds.Tables.Add(info);

                                foreach (DataRow row in info.Rows)
                                {
                                    data.ImportRow(row);
                                }
                            }

                            // GENERAMOS DATATABLES POR EMPRESA Y TIPO

                            if (data.Rows.Count > 0)
                            {
                                // CLAVES DE AGRUPACION
                                List<(int empresa, string etiqueta)> dict = new List<(int, string)>() {
                                    ( 1, "ETIQMASTER" ),
                                    ( 1, "ETIQDOSIF" ),
                                    ( 1, "ETIQEXPOS" ),
                                    ( 2, "ETIQMASTER" ),
                                    ( 2, "ETIQDOSIF" ),
                                    ( 2, "ETIQEXPOS" ),
                                    ( 3, "ETIQDOSIF" ),
                                    ( 3, "ETIQMASTER" )
                                };

                                foreach (var item in dict)
                                {
                                    var result = data.AsEnumerable().Where(x => x.Field<int>("PRO_EMPRESA") == item.empresa && x.Field<string>(item.etiqueta).Trim() == "S");
                                    if (result != null && result.Any())
                                    {
                                        DataSet ds = new DataSet();
                                        ds.DataSetName = "DataSet1";
                                        DataTable table = result.CopyToDataTable();
                                        // Se añaden los saltos
                                        int saltos = int.Parse(txtSaltos.Text);
                                        for (int i = 0; i < saltos; i++)
                                        {
                                            table.Rows.InsertAt(table.NewRow(), 0);
                                        }
                                        table.TableName = "DataTable1";
                                        ds.Tables.Add(table);

                                        string etq = "";
                                        string _in = "";
                                        string _out = "";

                                        if (item.empresa == 1)
                                        {
                                            etq = "HONEST GREEN";
                                            switch (item.etiqueta)
                                            {
                                                case "ETIQMASTER":
                                                    _in = honestgreenmaster_in;
                                                    //_out = honestgreenmaster_out;
                                                    _out = honestgreenmaster_out;
                                                    etq += " MASTER";
                                                    break;
                                                case "ETIQDOSIF":
                                                    _in = honestgreendosif_in;
                                                    //_out = honestgreendosif_out;
                                                    _out = honestgreendosif_out;
                                                    etq += " DOSIFICADO";
                                                    break;
                                                case "ETIQEXPOS":
                                                    _in = honestgreendisplay_in;
                                                    //_out = honestgreendisplay_out;
                                                    _out = honestgreendisplay_out;
                                                    etq += " DISPLAY";
                                                    break;
                                            }
                                            _out = "ETI_PEDIDO_MAXI_Manipulacion.txt";
                                        }
                                        else if (item.empresa == 2)
                                        {
                                            etq = "MAXI";
                                            switch (item.etiqueta)
                                            {
                                                case "ETIQMASTER":
                                                    _in = maximaster_in;
                                                    //_out = maximaster_out;
                                                    _out = maximaster_out;
                                                    etq += " MASTER";
                                                    break;
                                                case "ETIQDOSIF":
                                                    _in = maxidosif_in;
                                                    //_out = maxidosif_out;
                                                    _out = maxidosif_out;
                                                    etq += " DOSIFICADO";
                                                    break;
                                                case "ETIQEXPOS":
                                                    _in = maxidisplay_in;
                                                    //_out = maxidisplay_out;
                                                    _out = maxidisplay_out;
                                                    etq += " DISPLAY";
                                                    break;
                                            }
                                            _out = "ETI_PEDIDO_MAXI_Manipulacion.txt";
                                            table.Columns["COD_CONTRATO_COMPRA"].ColumnName = "COD_COD_ORDEN_COMPRA";
                                            table.Columns["UNIDADES_PACK"].ColumnName = "PRO_UMAS_X_PACK";
                                        }
                                        else if (item.empresa == 3)
                                        {
                                            etq = "OH YEAH";
                                            switch (item.etiqueta)
                                            {
                                                case "ETIQMASTER":
                                                    _in = ohyeahcajamaster_in;
                                                    _out = ohyeahcajamaster_out;
                                                    _out = ohyeahcajamaster_out;
                                                    etq += " MASTER";
                                                    break;
                                                case "ETIQDOSIF":
                                                    _in = ohyeahdosificado_in;
                                                    _out = ohyeahdosificado_out;
                                                    _out = ohyeahdosificado_out;
                                                    etq += " DOSIFICADO";
                                                    break;
                                            }
                                            _out = "ETI_PEDIDO_OHYEAH_Manipulacion.txt";
                                            //table.Columns.Remove("PRINTQTY");
                                        }

                                        try
                                        {
                                            SaveData(txtPath.Text, _out,table);


                                            //string ruta = $@"{_out}_{DateTime.Now.ToString("dd.MM.yy_HH.mm_fff")}.pdf";
                                            //ReportDocument report = new ReportDocument();
                                            //report.Load(_in);
                                            //report.SetDataSource(ds);
                                            //report.ExportToDisk(ExportFormatType.PortableDocFormat, ruta);

                                            //report.Clone();
                                            //report.Dispose();
                                        }
                                        catch (Exception ex)
                                        {
                                            message += $@"Error al generar el tipo de etiqueta {etq}:\n{ex.Message}\n\n";
                                        }

                                    }
                                }

                            }

                            if (show)
                            {
                                if (message == "")
                                {
                                    resultado = $@"Todas tus peticiones han sido generadas con exito";
                                    MessageBox.Show($@"Todas tus peticiones han sido generadas con exito en el directorio {Properties.Settings.Default.RutaSalida}", "EXITO");
                                }
                                else MessageBox.Show($@"{message}", "ERRORES");
                            }
                            resultado = message;
                        }
                        else if (show)
                        {
                            MessageBox.Show("No hay datos. Selecciona las etiquetas a obtener", "Atención");
                        }

                        break;
                    #endregion
                    case Tipo.Sage:
                        if (pedido.Rows.Count > 0)
                        {
                            HashSet<string> list = new HashSet<string>() { "CARCOFILM", "PPPAP", "CARFILM" };

                            var filtrado = pedido.AsEnumerable().Where(x => x.Field<string>("ETIQMASTER") == "S" && x.Field<string>("COD_PLANTA") != 1001.ToString());
                            if (filtrado.Any())
                            {
                                ReportDocument report = new ReportDocument();
                                DataTable ohyeahmaster = filtrado.CopyToDataTable();

                                DataSet ds = new DataSet();
                                ds.DataSetName = "DataSet1";
                                ohyeahmaster.TableName = "DataTable1";
                                ds.Tables.Add(ohyeahmaster);

                                report.Load(ohyeahcajamastersage_in);
                                report.SetDataSource(ds);
                                report.ExportToDisk(ExportFormatType.PortableDocFormat, ohyeahcajamastersage_out);

                                report.Clone();
                                report.Dispose();
                            }

                            filtrado = pedido.AsEnumerable().Where(x => list.Contains(x.Field<string>("ETIQDOSIF")) && x.Field<string>("COD_PLANTA") != 1001.ToString());
                            if (filtrado.Any())
                            {
                                ReportDocument report = new ReportDocument();
                                DataTable ohyeahdosificado = filtrado.CopyToDataTable();

                                DataSet ds = new DataSet();
                                ds.DataSetName = "DataSet1";
                                ohyeahdosificado.TableName = "DataTable1";
                                ds.Tables.Add(ohyeahdosificado);

                                report.Load(ohyeahdosificadosage_in);
                                report.SetDataSource(ds);
                                report.ExportToDisk(ExportFormatType.PortableDocFormat, ohyeahdosificadosage_out);

                                report.Clone();
                                report.Dispose();
                            }

                            filtrado = pedido.AsEnumerable().Where(x => x.Field<string>("ETIQMASTER") == "S" && x.Field<string>("COD_PLANTA") == 1001.ToString());
                            if (filtrado.Any())
                            {
                                ReportDocument report = new ReportDocument();
                                DataTable maximaster = filtrado.CopyToDataTable();

                                DataSet ds = new DataSet();
                                ds.DataSetName = "DataSet1";
                                maximaster.TableName = "DataTable1";
                                ds.Tables.Add(maximaster);

                                report.Load(maximastersage_in);
                                report.SetDataSource(ds);
                                report.ExportToDisk(ExportFormatType.PortableDocFormat, maximastersage_out);

                                report.Clone();
                                report.Dispose();
                            }

                            filtrado = pedido.AsEnumerable().Where(x => list.Contains(x.Field<string>("ETIQDOSIF")) && x.Field<string>("COD_PLANTA") == 1001.ToString());
                            if (filtrado.Any())
                            {
                                ReportDocument report = new ReportDocument();
                                DataTable maxidosificado = filtrado.CopyToDataTable();

                                DataSet ds = new DataSet();
                                ds.DataSetName = "DataSet1";
                                maxidosificado.TableName = "DataTable1";
                                ds.Tables.Add(maxidosificado);

                                report.Load(maxidosifsage_in);
                                report.SetDataSource(ds);
                                report.ExportToDisk(ExportFormatType.PortableDocFormat, maxidosifsage_out);

                                report.Clone();
                                report.Dispose();
                            }

                            filtrado = pedido.AsEnumerable().Where(x => x.Field<string>("ETIQEXPOS") == "S" && x.Field<string>("COD_PLANTA") != 1001.ToString());
                            if (filtrado.Any())
                            {
                                ReportDocument report = new ReportDocument();
                                DataTable ohyeahdisplay = filtrado.CopyToDataTable();

                                DataSet ds = new DataSet();
                                ds.DataSetName = "DataSet1";
                                ohyeahdisplay.TableName = "DataTable1";
                                ds.Tables.Add(ohyeahdisplay);

                                report.Load(ohyeahdisplaysage_in);
                                report.SetDataSource(ds);
                                report.ExportToDisk(ExportFormatType.PortableDocFormat, ohyeahdisplaysage_out);

                                report.Clone();
                                report.Dispose();
                            }

                            filtrado = pedido.AsEnumerable().Where(x => x.Field<string>("ETIQEXPOS") == "S" && x.Field<string>("COD_PLANTA") == 1001.ToString());
                            if (filtrado.Any())
                            {
                                ReportDocument report = new ReportDocument();
                                DataTable maxidisplay = filtrado.CopyToDataTable();

                                DataSet ds = new DataSet();
                                ds.DataSetName = "DataSet1";
                                maxidisplay.TableName = "DataTable1";
                                ds.Tables.Add(maxidisplay);

                                report.Load(maxidisplaysage_in);
                                report.SetDataSource(ds);
                                report.ExportToDisk(ExportFormatType.PortableDocFormat, maxidisplaysage_out);

                                report.Clone();
                                report.Dispose();
                            }

                            if(show) MessageBox.Show($@"Todas tus peticiones han sido generadas con exito en el directorio {Properties.Settings.Default.RutaSalida}", "EXITO");
                        }

                        break;
                }
            }
            return resultado;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource is DataTable dt)
            {
                Generar(dt, (int)menu);
            }
            
            //DataSet ds = new DataSet();
            //ds.DataSetName = "DataSet5";
            //filter.TableName = "DataTable1";
            //ds.Tables.Add(filter);
            //ds.WriteXml("datosmaximaster.xml", XmlWriteMode.WriteSchema);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cargarGrid();
            //cargarGrid2();
            txtPath.Text = Properties.Settings.Default.RutaSalida;
            txtPath2.Text = Properties.Settings.Default.RutaPdf;

            //pictDisplay.Image = System.Drawing.Image.FromFile($"Imagenes\\{design["SAGEDISPLAY"]}");
            //pictMaster.Image = System.Drawing.Image.FromFile($"Imagenes\\{design["SAGEMASTER"]}");
            //pictDosif.Image = System.Drawing.Image.FromFile($"Imagenes\\{design["SAGEDOSIF"]}");
        }

        #region Funciones

        public bool SaveData(string FilePath, string FileName, DataTable dt)
        {
            string str = FileName.Substring(FileName.LastIndexOf('.'));
            FileName = FileName.Remove(FileName.LastIndexOf('.'));
            FileName = FileName + "_" + DateTime.Now.ToString("yyyyMMddTHHmmss.fff") + str;
            string filePath = Path.Combine(FilePath, FileName);
            try
            {
                DataTableToCSV(dt, filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el fichero: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        public static void DataTableToCSV(DataTable DataTable, string FilePath)
        {
            string directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (StreamWriter streamWriter = new StreamWriter(FilePath, false, Encoding.UTF8))
            {
                string[] value = (from DataColumn column in DataTable.Columns
                                  select column.ColumnName).ToArray<string>();
                streamWriter.WriteLine(string.Join(";", value));
                foreach (object obj in DataTable.Rows)
                {
                    DataRow dataRow = (DataRow)obj;
                    streamWriter.WriteLine(string.Join(";", dataRow.ItemArray));
                }
            }
        }

        public static void EscribirCsvAppend(string rutaArchivo, string linea)
        {
            using (StreamWriter sw = new StreamWriter(rutaArchivo, true, new UTF8Encoding(false), 1024))
            {
                sw.NewLine = "\n";
                sw.WriteLine(linea);
            }
        }

        #endregion

        #region Grid

        private void cargarGrid()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("REFERENCIA", typeof(string));
            dt.Columns.Add("CANTIDAD", typeof(int));
            dt.Columns.Add("LOTE", typeof(string));
            dt.Columns.Add("EMPRESA", typeof(string));
            dt.Columns.Add("TIPO", typeof(string));
            
            dataGridView1.DataSource = dt;
        }

        private void cargarGrid2()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("REFERENCIA", typeof(string));
            dt.Columns.Add("CANTIDAD", typeof(int));
            dt.Columns.Add("LOTE", typeof(string));
            dt.Columns.Add("EMPRESA", typeof(string));
            dt.Columns.Add("TIPO", typeof(string));
            dt.Columns.Add("COD_PLANTA", typeof(int));

            //dataGridView2.DataSource = dt;
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            int totalAncho = dataGridView1.ClientSize.Width;

            if (menu == Tipo.Manual)
            {
                dataGridView1.Columns[0].Width = (int)(0.22 * totalAncho);
                dataGridView1.Columns[1].Width = (int)(0.17 * totalAncho);
                dataGridView1.Columns[2].Width = (int)(0.12 * totalAncho);
                dataGridView1.Columns[3].Width = (int)(0.30 * totalAncho);
                dataGridView1.Columns[4].Width = (int)(0.18 * totalAncho);

                dataGridView1.Columns[0].ReadOnly = true;
                dataGridView1.Columns[1].ReadOnly = false;
                dataGridView1.Columns[2].ReadOnly = false;
                dataGridView1.Columns[3].ReadOnly = true;
                dataGridView1.Columns[4].ReadOnly = true;
            }
        }

        private void dataGridView2_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            //int totalAncho = dataGridView2.ClientSize.Width;

            //if (menu == Tipo.Sage)
            //{
            //    dataGridView2.Columns[0].Width = (int)(0.20 * totalAncho);
            //    dataGridView2.Columns[1].Width = (int)(0.20 * totalAncho);
            //    dataGridView2.Columns[2].Width = (int)(0.20 * totalAncho);
            //    dataGridView2.Columns[3].Width = (int)(0.20 * totalAncho);
            //    dataGridView2.Columns[4].Width = (int)(0.20 * totalAncho);
            //    dataGridView2.Columns[5].Visible = false;

            //    dataGridView2.Columns[0].ReadOnly = true;
            //    dataGridView2.Columns[1].ReadOnly = true;
            //    dataGridView2.Columns[2].ReadOnly = true;
            //    dataGridView2.Columns[3].ReadOnly = true;
            //    dataGridView2.Columns[4].ReadOnly = true;
            //}
        }

        #endregion

        #region Fuentes

        [DllImport("gdi32.dll", EntryPoint = "AddFontResourceEx")]
        private static extern int AddFontResourceEx(string lpszFilename, uint fl, IntPtr pdv);

        private const uint FR_PRIVATE = 0x10;
        private const uint FR_NOT_ENUM = 0x20;

        public static void InstalarFuentesDesdeCarpeta(string carpetaFuentes)
        {
            foreach (var archivoFuente in Directory.GetFiles(carpetaFuentes, "*.ttf"))
            {
                InstalarFuenteSiNoExiste(archivoFuente);
            }

            foreach (var archivoFuente in Directory.GetFiles(carpetaFuentes, "*.otf"))
            {
                InstalarFuenteSiNoExiste(archivoFuente);
            }
        }

        private static void InstalarFuenteSiNoExiste(string rutaFuente)
        {
            try
            {
                string nombreFuente = ObtenerNombreFuenteDesdeArchivo(rutaFuente);
                if (!FuenteInstalada(nombreFuente))
                {
                    // Copiar al directorio Fonts del sistema
                    string destino = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), Path.GetFileName(rutaFuente));
                    if (!File.Exists(destino))
                        File.Copy(rutaFuente, destino);

                    // Instalar en Windows
                    AddFontResourceEx(destino, FR_PRIVATE, IntPtr.Zero);
                    Console.WriteLine($"✔ Fuente instalada: {nombreFuente}");
                }
                else
                {
                    Console.WriteLine($"✓ Ya estaba instalada: {nombreFuente}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠ Error instalando fuente: {rutaFuente}\n{ex.Message}");
            }
        }

        private static bool FuenteInstalada(string nombre)
        {
            InstalledFontCollection fonts = new InstalledFontCollection();
            foreach (var font in fonts.Families)
            {
                if (font.Name.Equals(nombre, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }

        private static string ObtenerNombreFuenteDesdeArchivo(string ruta)
        {
            using (PrivateFontCollection pfc = new PrivateFontCollection())
            {
                pfc.AddFontFile(ruta);
                return pfc.Families[0].Name;
            }
        }

        #endregion

        #region PestañaManual

        private bool isMarked(GroupBox grupo)
        {
            foreach (Control control in grupo.Controls)
            {
                if (control is RadioButton rb && rb.Checked)
                {
                    return true;
                }
            }
            return false;
        }
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void DesmarcarRadioButtons(GroupBox grupo)
        {
            foreach (Control control in grupo.Controls)
            {
                if (control is RadioButton rb)
                {
                    rb.Checked = false;
                }
            }
        }

        private void Limpiar()
        {
            DesmarcarRadioButtons(gbEmpresa);
            DesmarcarRadioButtons(gbEtq);
            txtReferencia.Text = "";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void txtCant_Leave(object sender, EventArgs e)
        {
            string text = txtCant.Text;
            if (int.TryParse(text, out int num))
            {
                if (num <= 0)
                {
                    txtCant.Text = "1";
                }
            }
            else txtCant.Text = "1";
        }

        private void txtLote_KeyPress(object sender, KeyPressEventArgs e)
        {
            SoloNumeros_KeyPress(sender, e);
        }



        private void txtSaltos_Leave(object sender, EventArgs e)
        {
            string text = txtSaltos.Text;
            if (int.TryParse(text, out int num))
            {
                if (num < 0)
                {
                    txtSaltos.Text = "0";
                }
            }
            else txtSaltos.Text = "0";
        }

        private void txtSaltos_KeyPress(object sender, KeyPressEventArgs e)
        {
            SoloNumeros_KeyPress(sender, e);
        }

        private void chkDisplay_CheckedChanged(object sender, EventArgs e)
        {
            string empresa = chkMaxi.Checked ? "MAXI" : (chkOY.Checked ? "OHYEAH" : "HG");
            string tipo = chkDisplay.Checked ? "DISPLAY" : "";

            if (design.ContainsKey($"{empresa}|{tipo}"))
            {
                imgDesign.Image = System.Drawing.Image.FromFile($"Imagenes\\{design[$"{empresa}|{tipo}"]}");
            }
        }

        private void chkMaster_CheckedChanged(object sender, EventArgs e)
        {
            string empresa = chkMaxi.Checked ? "MAXI" : (chkOY.Checked ? "OHYEAH" : "HG");
            string tipo = chkMaster.Checked ? "MASTER" : "";

            if (design.ContainsKey($"{empresa}|{tipo}"))
            {
                imgDesign.Image = System.Drawing.Image.FromFile($"Imagenes\\{design[$"{empresa}|{tipo}"]}");
                imgDesign.Refresh();
            }
        }

        private void chkDosif_CheckedChanged(object sender, EventArgs e)
        {
            string empresa = chkMaxi.Checked ? "MAXI" : (chkOY.Checked ? "OHYEAH" : "HG");
            string tipo = chkDosif1.Checked ? "DOSIF" : "";

            if (design.ContainsKey($"{empresa}|{tipo}"))
            {
                imgDesign.Image = System.Drawing.Image.FromFile($"Imagenes\\{design[$"{empresa}|{tipo}"]}");
                imgDesign.Refresh();
            }
        }

        private void chkMaxi_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMaxi.Checked)
            {
                chkDisplay.Enabled = true;

                string empresa = chkMaxi.Checked ? "MAXI" : "";
                string tipo = chkDosif1.Checked ? "DOSIF" : (chkMaster.Checked ? "MASTER" : (chkDisplay.Checked ? "DISPLAY" : ""));

                if (design.ContainsKey($"{empresa}|{tipo}"))
                {
                    imgDesign.Image = System.Drawing.Image.FromFile($"Imagenes\\{design[$"{empresa}|{tipo}"]}");
                    imgDesign.Refresh();
                }
            }
        }

        private void chkOY_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOY.Checked)
            {
                chkDisplay.Checked = false;
                chkDisplay.Enabled = false;

                if (imgDesign.Image != null)
                {
                    imgDesign.Image.Dispose();
                    imgDesign.Image = null;
                }


                string empresa = chkOY.Checked ? "OHYEAH" : "";
                string tipo = chkDosif1.Checked ? "DOSIF" : (chkMaster.Checked ? "MASTER" : (chkDisplay.Checked ? "DISPLAY" : ""));

                if (design.ContainsKey($"{empresa}|{tipo}"))
                {
                    imgDesign.Image = System.Drawing.Image.FromFile($"Imagenes\\{design[$"{empresa}|{tipo}"]}");
                    imgDesign.Refresh();
                }
            }
        }

        private void chkHG_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHG.Checked)
            {
                chkDisplay.Enabled = true;

                string empresa = chkHG.Checked ? "HG" : "";
                string tipo = chkDosif1.Checked ? "DOSIF" : (chkMaster.Checked ? "MASTER" : (chkDisplay.Checked ? "DISPLAY" : ""));

                if (design.ContainsKey($"{empresa}|{tipo}"))
                {
                    imgDesign.Image = System.Drawing.Image.FromFile($"Imagenes\\{design[$"{empresa}|{tipo}"]}");
                    imgDesign.Refresh();
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string referencia = txtReferencia.Text;
            string lote = txtLote.Text.Trim();

            if (lote.Trim() == "")
            {
                MessageBox.Show($@"No se pueden añadir referencias sin lote", "ATENCIÓN");
                return;
            }

            if (referencia.Trim() != "" && int.TryParse(txtCant.Text, out int num) && num > 0 && isMarked(gbEmpresa) && isMarked(gbEtq))
            {
                string search = "";
                string empresa = "";

                if (chkMaxi.Checked)
                {
                    search = empresa = "MAXI";
                }
                else if (chkOY.Checked)
                {
                    empresa = "OH YEAH";
                    search = "OHYEAH";
                }
                else
                {
                    empresa = "HONEST GREEN";
                    search = "HG";
                }

                string tipo = "";
                if (chkDisplay.Checked)
                {
                    tipo = "DISPLAY";
                }
                else if (chkDosif1.Checked)
                {
                    tipo = "DOSIFICADO";
                }
                else if (chkMaster.Checked)
                {
                    tipo = "MASTER";
                }
                else if (chkHG.Checked)
                {
                    tipo = "HG";
                }

                if (!Backend.checkReference(referencia.Trim(), search, out string msg, out HashSet<string> ignorar))
                {
                    MessageBox.Show($"Referencia no encontrada en {empresa}", "ANTENCIÓN");
                    return;
                }
                else if (msg.Length > 0) {
                    MessageBox.Show(msg, "ANTENCIÓN");
                }

                if (dataGridView1.DataSource is DataTable dt)
                {
                    foreach (string rf in referencia.Trim().Split(' ').ToList())
                    {
                        if (!ignorar.Contains(rf))
                        {
                            string cant = rf.Split(':').Count() > 1 ? rf.Split(':')[1] : "";
                            if (!int.TryParse(cant, out int aux) || aux <= 0)
                            {
                                cant = "";
                            }
                            DataRow dr = dt.NewRow();
                            dr["REFERENCIA"] = rf.Split(':')[0];
                            dr["CANTIDAD"] = cant != "" ? cant : txtCant.Text;
                            dr["LOTE"] = lote;
                            dr["EMPRESA"] = empresa;
                            dr["TIPO"] = tipo;
                            dt.Rows.Add(dr);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Revisa todos los campos", "ANTENCIÓN");
            }

        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dataGridView1.CurrentCell.OwningColumn.Name == "CANTIDAD")
            {
                if (e.Control is TextBox tb)
                {
                    tb.KeyPress -= SoloNumeros_KeyPress;
                    tb.KeyPress += SoloNumeros_KeyPress;
                }
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;

            if (dgv.Columns[e.ColumnIndex].Name == "CANTIDAD")
            {
                var celda = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
                var valor = celda.Value?.ToString();

                if (string.IsNullOrWhiteSpace(valor) || valor == "0")
                {
                    celda.Value = 1;
                }
            }
        }

        #endregion

        #region PestañaSage

        private void txtPedido_KeyPress(object sender, KeyPressEventArgs e)
        {
            //string refPedido = txtPedido.Text.Trim();
            //if (e.KeyChar == (char)Keys.Enter && refPedido != "")
            //{
            //    e.Handled = true;

            //    if (dataGridView2.DataSource != null && dataGridView2.DataSource is DataTable dt)
            //    {
            //        if (dt != null)
            //        {
            //            dt.Clear();

            //            pedido.Clear();
            //            pedido = Backend.getPedido(refPedido);

            //            /* FORZANDO TIPOS DE ETIQUETAS * /
            //            pedido = Backend.getPedido("PCO100125005610"); // Desarrollo 10100 10003
            //            pedido = Backend.getPedido("PCO100125000004");
            //            DataTable ej = Backend.getPedido("PCO110125000001");

            //            foreach (DataRow row in ej.Rows)
            //            {
            //                pedido.ImportRow(row);
            //            }

            //            pedido.Rows.RemoveAt(1);


            //            DataRow row0 = pedido.Rows[0];
            //            row0["ETIQMASTER"] = "S";
            //            row0["ETIQDOSIF"] = "CARCOFILM";

            //            DataRow nuevaFila = pedido.NewRow();
            //            nuevaFila.ItemArray = (object[])row0.ItemArray.Clone();
            //            nuevaFila["ETIQDOSIF"] = "CARFILM";
            //            pedido.Rows.Add(nuevaFila);

            //            DataRow nuevaFila2 = pedido.NewRow();
            //            nuevaFila2.ItemArray = (object[])row0.ItemArray.Clone();
            //            nuevaFila2["ETIQDOSIF"] = "PPPAP";
            //            pedido.Rows.Add(nuevaFila2);

            //            DataRow row1 = pedido.Rows[1];
            //            row1["ETIQMASTER"] = "S";
            //            row1["ETIQEXPOS"] = "S";
            //            row0["ETIQDOSIF"] = "CARCOFILM";

            //            DataRow nuevaFila3 = pedido.NewRow();
            //            nuevaFila3.ItemArray = (object[])row1.ItemArray.Clone();
            //            nuevaFila3["ETIQDOSIF"] = "PPPAP";
            //            pedido.Rows.Add(nuevaFila3);

            //            DataRow nuevaFila4 = pedido.NewRow();
            //            nuevaFila4.ItemArray = (object[])row1.ItemArray.Clone();
            //            nuevaFila4["ETIQDOSIF"] = "CARFILM";
            //            pedido.Rows.Add(nuevaFila4);

            //            var filasOriginales = pedido.AsEnumerable().ToList();

            //            foreach (DataRow fila in filasOriginales)
            //            {
            //                for (int i = 0; i < 5; i++)
            //                {
            //                    DataRow nf = pedido.NewRow();
            //                    nf.ItemArray = (object[])fila.ItemArray.Clone();
            //                    pedido.Rows.Add(nf);
            //                }
            //            }

            //            /**/

            //            foreach (DataRow dr in pedido.Rows)
            //            {
            //                DataRow dtr = dt.NewRow();

            //                dtr["REFERENCIA"] = dr.Field<string>("PRO_PRODUCTO");
            //                dtr["CANTIDAD"] = 1;
            //                dtr["LOTE"] = dr["LOTE"];
            //                dtr["EMPRESA"] = dr["NOM_PLANTA"];
            //                dtr["COD_PLANTA"] = dr["COD_PLANTA"];

            //                List<string> tipo = new List<string>();
            //                if (dr.Field<string>("ETIQEXPOS").Trim() == "S")
            //                {
            //                    tipo.Add("DISPLAY");
            //                }
                            
            //                if (dr.Field<string>("ETIQDOSIF").Trim() != "" && dr.Field<string>("ETIQDOSIF").Trim() != "N")
            //                {
            //                    tipo.Add("DOSIFICADO");
            //                }
                            
            //                if (dr.Field<string>("ETIQMASTER").Trim() == "S")
            //                {
            //                    tipo.Add("MASTER");
            //                }

            //                if (tipo.Count > 0)
            //                {
            //                    dtr["TIPO"] = string.Join("|", tipo);
            //                }
            //                else
            //                {
            //                    dtr["TIPO"] = "DESCONOCIDO";
            //                }

            //                dt.Rows.Add(dtr);
            //            }

            //            DataSet ds = new DataSet();
            //            ds.DataSetName = "DataSetPedido";
            //            pedido.TableName = "DataTable1";
            //            ds.Tables.Add(pedido.Copy());
            //            //ds.WriteXml("datospedido.xml", XmlWriteMode.WriteSchema);
            //        }
            //    }
            //}
        }

        #endregion

        #region General

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            menu = (Tipo)tabControl.SelectedIndex;
/*
#if DEBUG            
            if (menu == Tipo.Sage)
            {
                cargarGrid2();
            }
#endif

#if !DEBUG
            if (menu == Tipo.Sage)
            {
                MessageBox.Show("Proximamente", "ANTENCIÓN");
                tabControl.SelectedIndex = 0;
            }
#endif
*/
        }

        private void btnRuta_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialogo = new FolderBrowserDialog())
            {
                dialogo.Description = "Selecciona la carpeta donde se guardarán las etiquetas";
                dialogo.ShowNewFolderButton = true;

                if (dialogo.ShowDialog() == DialogResult.OK)
                {
                    string rutaSeleccionada = dialogo.SelectedPath;

                    txtPath.Text = rutaSeleccionada;

                    Properties.Settings.Default.RutaSalida = rutaSeleccionada;
                    Properties.Settings.Default.Save();
                }
            }
        }

        private void btnRuta2_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialogo = new FolderBrowserDialog())
            {
                dialogo.Description = "Selecciona la carpeta donde bartender inprime las etiquetas";
                dialogo.ShowNewFolderButton = true;

                if (dialogo.ShowDialog() == DialogResult.OK)
                {
                    string rutaSeleccionada = dialogo.SelectedPath;

                    txtPath2.Text = rutaSeleccionada;

                    Properties.Settings.Default.RutaPdf = rutaSeleccionada;
                    Properties.Settings.Default.Save();
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Reset();
            Properties.Settings.Default.Save();
            txtPath.Text = Properties.Settings.Default.RutaSalida;
            txtPath2.Text = Properties.Settings.Default.RutaPdf;
        }

        private void btnIr_Click(object sender, EventArgs e)
        {
            string ruta = txtPath.Text;

            if (Directory.Exists(ruta))
            {
                // Abre la carpeta con el explorador de Windows
                System.Diagnostics.Process.Start("explorer.exe", ruta);
            }
            else
            {
                MessageBox.Show("La carpeta indicada no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnIr2_Click(object sender, EventArgs e)
        {
            string ruta = txtPath2.Text;

            if (Directory.Exists(ruta))
            {
                // Abre la carpeta con el explorador de Windows
                System.Diagnostics.Process.Start("explorer.exe", ruta);
            }
            else
            {
                MessageBox.Show("La carpeta indicada no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        private void txtPedido_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
