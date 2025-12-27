namespace Check_Usage_of_Tables
{
    partial class frmCodeSearch
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBBDD = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.textSchema = new System.Windows.Forms.TextBox();
            this.textTable = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
            this.SuspendLayout();
            // 
            // textBBDD
            // 
            this.textBBDD.Location = new System.Drawing.Point(12, 12);
            this.textBBDD.Name = "textBBDD";
            this.textBBDD.Size = new System.Drawing.Size(158, 20);
            this.textBBDD.TabIndex = 0;
            this.textBBDD.Text = "BBDD";
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(530, 10);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // textSchema
            // 
            this.textSchema.Location = new System.Drawing.Point(191, 12);
            this.textSchema.Name = "textSchema";
            this.textSchema.Size = new System.Drawing.Size(158, 20);
            this.textSchema.TabIndex = 2;
            this.textSchema.Text = "SCHEMA";
            // 
            // textTable
            // 
            this.textTable.Location = new System.Drawing.Point(366, 12);
            this.textTable.Name = "textTable";
            this.textTable.Size = new System.Drawing.Size(158, 20);
            this.textTable.TabIndex = 3;
            this.textTable.Text = "TABLE";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.Location = new System.Drawing.Point(170, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "].[";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label2.Location = new System.Drawing.Point(347, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(21, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "].[";
            // 
            // gridResults
            // 
            this.gridResults.BackgroundColor = System.Drawing.Color.White;
            this.gridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResults.GridColor = System.Drawing.Color.Black;
            this.gridResults.Location = new System.Drawing.Point(12, 54);
            this.gridResults.Name = "gridResults";
            this.gridResults.Size = new System.Drawing.Size(593, 384);
            this.gridResults.TabIndex = 6;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.lblStatus.Location = new System.Drawing.Point(12, 35);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 17);
            this.lblStatus.TabIndex = 7;
            // 
            // frmCodeSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(617, 450);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.gridResults);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textTable);
            this.Controls.Add(this.textSchema);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.textBBDD);
            this.Name = "frmCodeSearch";
            this.Text = "Searh Form";
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBBDD;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox textSchema;
        private System.Windows.Forms.TextBox textTable;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gridResults;
        private System.Windows.Forms.Label lblStatus;
    }
}

