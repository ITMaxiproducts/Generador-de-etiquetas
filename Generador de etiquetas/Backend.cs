using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Generador_de_etiquetas.Reports;

namespace Generador_de_etiquetas
{
    public static class Backend
    {
        public static Dictionary<string, string> connection = new Dictionary<string, string>
        {
            {"datadec","Server = 192.168.200.101; Database = DATADEC; User Id = sa; Password = -a123456"},
            {"sage","Server=10.0.0.4\\X3V12;Database=SARAO; User Id=sa;Password=Liernet#2024#13"}
        };

        public static DataTable getPedido(string numPedido)
        {
            string sql = $@"SELECT ITMREF_0 AS PRO_PRODUCTO,
                            (SELECT TOP (1) ITMDES1_0 FROM [ITMMASTER] WHERE ITMREF_0 = P0.ITMREF_0) AS PRO_DESCRIPCION,
                            (SELECT TOP (1) ZEAN13_0 FROM [ITMMASTER] WHERE ITMREF_0 = P0.ITMREF_0) AS PRO_EAN13,
                            (SELECT TOP (1) ZUEDUN14_0 FROM [ITMMASTER] WHERE ITMREF_0 = P0.ITMREF_0) AS PRO_DUN14,
                            CONCAT('(EN) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'ENG' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_1, // EN
                            CONCAT('(FR) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'FRA' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_2, // FR
                            CONCAT('(PT) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'POR' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_3, // PT
                            CONCAT('(IT) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'ITA' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_4, // IT
                            CONCAT('(DE) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'GER' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_5, // DE (GER)
                            CONCAT('(CH) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'CHI' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_6, // CH
                            CONCAT('(CS) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'CZE' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_7, // CS
                            CONCAT('(DA) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'DAN' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_8, // DA
                            CONCAT('(EL) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'GRE' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_9, // EL
                            CONCAT('(FI) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'FIN' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_10,// FI
                            CONCAT('(HR) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'HBS' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_11,// HR
                            CONCAT('(NL) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'DUT' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_12,// NL
                            CONCAT('(NB) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'NOR' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_13,// NB
                            CONCAT('(PL) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'POL' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_14,// PL
                            CONCAT('(SV) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'SWE' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_15,// SV
                            CONCAT('(SL) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'SLV' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_16,// SL
                            CONCAT('(AR) ',(SELECT TEXTE_0 FROM [ATEXTRA] WHERE CODFIC_0='ITMMASTER' AND ZONE_0='DES3AXX' AND LANGUE_0 = 'ARA' AND IDENT1_0 = P0.ITMREF_0)) AS DENOMINACION_17,// AR
                            '' AS IDIOMAS,
                            (SELECT TOP (1) TSICOD_4 FROM [ITMMASTER] WHERE ITMREF_0 = P0.ITMREF_0) AS PRO_MARCA,
                            ZPCUSTUCAJA_0 AS UNIDADES_CAJA,
                            ZPCUSTUDOSIF_0 AS UNIDADES_DOSIF,
                            ZQTYCAJA_0 AS CANT_CAJAS,
                            ZQTYDOSIF_0 AS CANT_DOSIF,
                            QTYUOM_0 AS UNIDADES,
                            ZLOTD_0 AS LOTE,
                            '' AS ETIQMASTER,
                            '' AS ETIQDOSIF,
                            '' AS ETIQEXPOS,
                            (SELECT TOP (1) FCYNAM_0 FROM [FACILITY] WHERE FCY_0 = P0.POHFCY_0 ) AS NOM_PLANTA,
                            POHFCY_0 AS COD_PLANTA
                      FROM PORDERQ P0 WHERE POHNUM_0 = '{numPedido}'";

            DataTable dt = getDataSage(sql, out string error);


            if (dt.Rows.Count > 0)
            {
                string sql2 = $@"SELECT A1.ITMREF_0 AS PRO_PRODUCTO,

                                        CASE 
                                            WHEN MAX(CASE WHEN A1.IATATR_0 = 'ETIQMASTER' AND (A2.IATVAL_0 IN ('S', 'SI')) THEN 'S' ELSE NULL END) IS NOT NULL
                                                THEN 'S'
                                            ELSE 'N'
                                        END AS ETIQMASTER,
    
                                        CASE 
		                                    WHEN MAX(CASE WHEN A1.IATATR_0 = 'ETIQDOSIF' AND (A2.IATVAL_0 IN ('S', 'SI')) THEN 'S' ELSE NULL END) IS NOT NULL
			                                    THEN 'S'
		                                    WHEN MAX(CASE WHEN A1.IATATR_0 = 'ETIQDOSIF' AND (A2.IATVAL_0 = 'CARFILM') THEN 'CARFILM' ELSE NULL END) IS NOT NULL
			                                    THEN 'CARFILM'
                                            WHEN MAX(CASE WHEN A1.IATATR_0 = 'ETIQDOSIF' AND (A2.IATVAL_0 = 'CARCOFILM') THEN 'CARCOFILM' ELSE NULL END) IS NOT NULL
			                                    THEN 'CARCOFILM'
                                            WHEN MAX(CASE WHEN A1.IATATR_0 = 'ETIQDOSIF' AND (A2.IATVAL_0 = 'PPPAP') THEN 'PPPAP' ELSE NULL END) IS NOT NULL
			                                    THEN 'PPPAP'
		                                    ELSE 'N'
	                                    END AS ETIQDOSIF,
    
                                        CASE 
                                            WHEN MAX(CASE WHEN A1.IATATR_0 = 'ETIQEXPOS' AND (A2.IATVAL_0 IN ('S', 'SI')) THEN 'S' ELSE NULL END) IS NOT NULL
                                                THEN 'S'
                                            ELSE 'N'
                                        END AS ETIQEXPOS

                                    FROM 
                                        [ZITMATRA] AS A1
                                    LEFT OUTER JOIN
                                        [ZITMATRV] AS A2 
                                        ON A2.IATKEY_0 = A1.IATKEY_0 AND A2.LAN_0 = 'SPA'
                                    LEFT OUTER JOIN
                                        [ATEXTRA] AS A3 
                                        ON A3.LANGUE_0 = 'SPA' AND A3.ZONE_0 = 'LNGDES' AND A3.IDENT1_0 = 7001 AND A3.IDENT2_0 = A1.IATATR_0
                                    WHERE 
                                        A1.IATATR_0 IN ('ETIQMASTER', 'ETIQDOSIF', 'ETIQEXPOS') AND A1.ITMREF_0 IN (#REF)
                                    GROUP BY A1.ITMREF_0 ORDER BY PRO_PRODUCTO";

                sql2 = sql2.Replace("#REF", string.Join(",", dt.AsEnumerable().Select(x => x.Field<string>("PRO_PRODUCTO").Trim()).ToList().Select(i => $"'{i}'").ToList()));

                DataTable etq = getDataSage(sql2, out _);


                foreach (DataRow row in dt.Rows)
                {
                    row["ETIQEXPOS"] = "N";
                    row["ETIQDOSIF"] = "N";
                    row["ETIQMASTER"] = "N";

                    List<string> idiomas = new List<string>();

                    for (int i = 1; i <= 17; i++)
                    {
                        string campo = row.Field<string>($"DENOMINACION_{i}");
                        if (!string.IsNullOrEmpty(campo) && campo.Length > 5)
                        {
                            idiomas.Add(campo);
                        }
                    }
                    row["IDIOMAS"] = string.Join(", ", idiomas);
                }

                if (etq.Rows.Count > 0)
                {
                    Dictionary<string, DataRow> mapEtq = etq.AsEnumerable().ToDictionary(x => x.Field<string>("PRO_PRODUCTO"), x => x);

                    foreach (DataRow row in dt.Rows)
                    {
                        string art = row.Field<string>("PRO_PRODUCTO").Trim();
                        if (mapEtq.ContainsKey(art))
                        {
                            row["ETIQEXPOS"] = mapEtq[art].Field<string>("ETIQEXPOS");
                            row["ETIQDOSIF"] = mapEtq[art].Field<string>("ETIQDOSIF");
                            row["ETIQMASTER"] = mapEtq[art].Field<string>("ETIQMASTER");
                        }
                    }
                }
            }

            return dt;
        }

        public static string checkReference(string referencia, out string msg, out HashSet<string> referencesError)
        {
            msg = "";
            referencesError = new HashSet<string>();
            string[] referencias = referencia.Split(' ');
            referencia = string.Join(" ", referencias.Select(x => x.Trim().Split(':')[0]).ToList());

            string sql = $@"SELECT * FROM vw_InfoEtiquetasManuales WHERE PRO_PRODUCTO IN 
                            ({string.Join(",", referencia.Split(' ').ToList().Select(s => $"'{s}'"))}) ORDER BY PRO_EMPRESA";
            DataTable dt = new DataTable();

            dt = getDataSage(sql, out string _);

            if (dt != null && dt.Rows.Count > 0)
            {
                string empresa = dt.Rows[0].IsNull("PRO_MARCA") ? "" : dt.Rows[0].Field<string>("PRO_MARCA").Trim();
                return  empresa.Contains("MAXI") ? "MAXI" : (empresa.Contains("OHYEAH") ? "OH YEAH" : empresa.Contains("HG") ? "HONEST GREEN" : "");
            }
            return "";
        }

        public static bool checkReference(string referencia, string empresa, out string msg, out HashSet<string> referencesError)
        {
            msg = "";
            referencesError = new HashSet<string>();
            string[] referencias = referencia.Split(' ');
            referencia = string.Join(" ",referencias.Select(x => x.Trim().Split(':')[0]).ToList());

            string text = empresa == "HG" ? "HONEST GREEN" : (empresa == "MAXI" ? empresa : "OH YEAH");
            string sql = $@"SELECT * FROM vw_InfoEtiquetasManuales WHERE
                            (PRO_MARCA LIKE '%{empresa}%' {(empresa == "HG" ? "OR PRO_MARCA LIKE '%O&C%'" : "")})
                            AND PRO_PRODUCTO IN 
                            ({string.Join(",",referencia.Split(' ').ToList().Select(s => $"'{s}'"))}) ORDER BY PRO_EMPRESA";
            DataTable dt = new DataTable();

            dt = getDataSage(sql, out string _);

            HashSet<string> columns = new HashSet<string> { "PRO_PRODUCTO", "DENOMINACION_1", "DENOMINACION_2", "DENOMINACION_3", "DENOMINACION_4", "DENOMINACION_5" };
            if (dt != null && dt.Rows.Count > 0)
            {
                DataTable filter = dt.Clone();

                foreach (string rf in referencias)
                {
                    bool flag = true;
                    // VALIDAR LAS REFERENCIAS ENCONTRADAS Y QUEDARNOS CON LA PRIMERA APARICION DE CADA UNA
                    DataRow dr = dt.AsEnumerable().FirstOrDefault(row => row.Field<string>("PRO_PRODUCTO").Trim().ToUpper() == rf.ToUpper());
                    
                    if (dr != null) {
                        foreach (DataColumn col in dt.Columns)
                        {
                            string name = col.ColumnName.Trim();
                            if (columns.Contains(name))
                            {
                                if (dr.IsNull(name) || dr.Field<string>(name).Trim() == "")
                                {
                                    // DEJAR EN FALSE SI SE QUIEREN DESCARTAR LAS REFERENCIAS QUE NO TIENEN TODOS LOS IDIOMAS
                                    //flag = false;
                                    flag = true;
                                }
                            }
                        }

                        if (flag)
                        {
                            filter.ImportRow(dr);
                        }
                        else
                        {
                            msg += $"La referencia {rf} no tiene todas las descripciones. Consultar con producto.";
                            referencesError.Add(rf);
                        }
                    }
                    else
                    {
                        msg += $"La referencia {rf} no ha sido encontrada en {text}\n";
                        referencesError.Add(rf);
                    }
                }

                return  true;
            }

            return false;
        }

        public static DataTable getInfo(string referencia, int cantidad, string lote, int empresa, bool GenEtiqMaster, bool GenEtiqDosif, bool GenEtiqDisp)
        {
            string text = empresa == 2 ? "MAXI" : (empresa == 1 ? "HG" : "OHYEAH");
            string sql = $@"SELECT TOP (1) * FROM vw_InfoEtiquetasManuales WHERE
                            (PRO_MARCA LIKE '%{text}%' {(text == "HG" ? "OR PRO_MARCA LIKE '%O&C%'" : "")})
                            AND PRO_PRODUCTO IN ('{referencia}')
                            ORDER BY PRO_EMPRESA";
            DataTable dt = new DataTable();

            dt = getDataSage(sql, out string _);
            
            dt.Columns.Add("COD_CONTRATO_COMPRA", typeof(string));
            dt.Columns.Add("ETIQDOSIF", typeof(string));
            dt.Columns.Add("ETIQMASTER", typeof(string));
            dt.Columns.Add("ETIQEXPOS", typeof(string));
            dt.Columns.Add("PRINTQTY", typeof(int));

            DataTable res = dt.Clone();
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                
                string articulo = row.Field<string>("PRO_PRODUCTO");
                row["COD_CONTRATO_COMPRA"] = lote;
                row["ETIQDOSIF"] = (GenEtiqDosif ? "S" : "N");
                row["ETIQMASTER"] = (GenEtiqMaster ? "S" : "N");
                row["ETIQEXPOS"] = (GenEtiqDisp ? "S" : "N");
                //row["PRINTQTY"] = qty[art].Count;
                row["PRINTQTY"] = cantidad;
                row["PRO_EMPRESA"] = empresa;

                for (int i = 0; i < cantidad; i++)
                {
                    res.ImportRow(row);
                }
            }

            return res;
        }

        public static DataTable getDataGollum(string sql, out string error)
        {
            return query(sql,"datadec",out error);
        }

        public static DataTable getDataSage(string sql, out string error)
        {
            return query(sql, "sage", out error);
        }

        public static DataTable query(string sql,string bd, out string error)
        {
            error = "";
            using (SqlConnection connection = new SqlConnection(Backend.connection[bd]))
            {
                try
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                    DataSet dataSet = new DataSet();

                    adapter.Fill(dataSet);

                    connection.Close();

                    if (dataSet != null && dataSet.Tables.Count > 0)
                    {
                        return dataSet.Tables[0];
                    }
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
            return new DataTable();
        }
    }
}
