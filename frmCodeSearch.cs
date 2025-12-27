using Check_Usage_of_Tables.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Check_Usage_of_Tables
{
    public partial class frmCodeSearch : Form
    {
        public frmCodeSearch()
        {
            InitializeComponent();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                btnSearch.Enabled = false;
                lblStatus.Text = "Buscando...";

                DataTable result = await TfvcLookup(textBBDD.Text, textSchema.Text, textTable.Text);

                if (result.Rows.Count > 0)

                    gridResults.DataSource = result;

                lblStatus.Text = "Finalizado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
            finally
            {
                btnSearch.Enabled = true;
            }
            
        }
        static async Task<DataTable> TfvcLookup(string bbdd, string schema, string table)
        {
            string organization = Settings.Default.Azure_ORG;
            string project = Settings.Default.Azure_Project;
            string pat = Settings.Default.Azure_PAT;

            var client = new TfvcClient(organization, project, pat);

            // 1. Listar todos los archivos
            string itemsJson = await client.GetAsync(
                $"items?scopePath=$/{project}/Desarollo&recursionLevel=Full&api-version=7.0"
            );

            var items = JsonConvert.DeserializeObject<TfvcItemsResponse>(itemsJson);
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("filePath", typeof(string));

            foreach (var item in items.Value.Where(i => !i.IsFolder))
            {
                // 2. Descargar contenido del archivo
                string fileContent = await client.GetAsync(
                    $"items?path={Uri.EscapeDataString(item.Path)}&includeContent=true&api-version=7.0"
                );

                fileContent = fileContent.Replace("[", "").Replace("]", "");

                //var regexPattern = $@"(?<![#@\w])(?:\b\w+\.)?\b{Regex.Escape(schema)}\.{Regex.Escape(table)}\b";
                var regexPattern = $@"(?is)\b(delete\s+from|truncate\s+table)\s+(?:\b\w+\.)?\b{Regex.Escape(schema)}\.{Regex.Escape(table)}\b";

                var regex = new Regex(
                    regexPattern,
                    RegexOptions.IgnoreCase |
                    RegexOptions.Compiled |
                    RegexOptions.Multiline
                );

                if (regex.IsMatch(fileContent))
                {
                    Console.WriteLine($"✔ Encontrado en: {item.Path}");
                    dataTable.Rows.Add(item.Path);
                }
            }

            Console.WriteLine("Búsqueda finalizada.");
            Console.ReadLine();

            return dataTable;
        }
    }
}
