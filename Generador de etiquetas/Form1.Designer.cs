namespace Generador_de_etiquetas
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtReferencia = new System.Windows.Forms.TextBox();
            this.chkMaxi = new System.Windows.Forms.RadioButton();
            this.chkOY = new System.Windows.Forms.RadioButton();
            this.chkDosif1 = new System.Windows.Forms.RadioButton();
            this.chkMaster = new System.Windows.Forms.RadioButton();
            this.chkDisplay = new System.Windows.Forms.RadioButton();
            this.lblRef = new System.Windows.Forms.Label();
            this.gbEmpresa = new System.Windows.Forms.GroupBox();
            this.chkHG = new System.Windows.Forms.RadioButton();
            this.gbEtq = new System.Windows.Forms.GroupBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.txtCant = new System.Windows.Forms.TextBox();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.lblPathOut = new System.Windows.Forms.Label();
            this.btnRuta = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.lblLote = new System.Windows.Forms.Label();
            this.txtLote = new System.Windows.Forms.TextBox();
            this.btnIr = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.Manuales = new System.Windows.Forms.TabPage();
            this.imgDesign = new System.Windows.Forms.PictureBox();
            this.txtSaltos = new System.Windows.Forms.TextBox();
            this.lblSaltos = new System.Windows.Forms.Label();
            this.txtPath2 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnRuta2 = new System.Windows.Forms.Button();
            this.btnIr2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gbEmpresa.SuspendLayout();
            this.gbEtq.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.Manuales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgDesign)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(636, 312);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            this.dataGridView1.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dataGridView1_DataBindingComplete);
            this.dataGridView1.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dataGridView1_EditingControlShowing);
            // 
            // txtReferencia
            // 
            this.txtReferencia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReferencia.Location = new System.Drawing.Point(781, 14);
            this.txtReferencia.Name = "txtReferencia";
            this.txtReferencia.Size = new System.Drawing.Size(129, 26);
            this.txtReferencia.TabIndex = 1;
            // 
            // chkMaxi
            // 
            this.chkMaxi.AutoSize = true;
            this.chkMaxi.Location = new System.Drawing.Point(10, 24);
            this.chkMaxi.Name = "chkMaxi";
            this.chkMaxi.Size = new System.Drawing.Size(67, 24);
            this.chkMaxi.TabIndex = 2;
            this.chkMaxi.TabStop = true;
            this.chkMaxi.Text = "MAXI";
            this.chkMaxi.UseVisualStyleBackColor = true;
            this.chkMaxi.CheckedChanged += new System.EventHandler(this.chkMaxi_CheckedChanged);
            // 
            // chkOY
            // 
            this.chkOY.AutoSize = true;
            this.chkOY.Location = new System.Drawing.Point(10, 52);
            this.chkOY.Name = "chkOY";
            this.chkOY.Size = new System.Drawing.Size(103, 24);
            this.chkOY.TabIndex = 3;
            this.chkOY.TabStop = true;
            this.chkOY.Text = "OH YEAH";
            this.chkOY.UseVisualStyleBackColor = true;
            this.chkOY.CheckedChanged += new System.EventHandler(this.chkOY_CheckedChanged);
            // 
            // chkDosif1
            // 
            this.chkDosif1.AutoSize = true;
            this.chkDosif1.Location = new System.Drawing.Point(6, 81);
            this.chkDosif1.Name = "chkDosif1";
            this.chkDosif1.Size = new System.Drawing.Size(131, 24);
            this.chkDosif1.TabIndex = 4;
            this.chkDosif1.TabStop = true;
            this.chkDosif1.Text = "DOSIFICADO";
            this.chkDosif1.UseVisualStyleBackColor = true;
            this.chkDosif1.CheckedChanged += new System.EventHandler(this.chkDosif_CheckedChanged);
            // 
            // chkMaster
            // 
            this.chkMaster.AutoSize = true;
            this.chkMaster.Location = new System.Drawing.Point(6, 52);
            this.chkMaster.Name = "chkMaster";
            this.chkMaster.Size = new System.Drawing.Size(96, 24);
            this.chkMaster.TabIndex = 5;
            this.chkMaster.TabStop = true;
            this.chkMaster.Text = "MASTER";
            this.chkMaster.UseVisualStyleBackColor = true;
            this.chkMaster.CheckedChanged += new System.EventHandler(this.chkMaster_CheckedChanged);
            // 
            // chkDisplay
            // 
            this.chkDisplay.AutoSize = true;
            this.chkDisplay.Location = new System.Drawing.Point(6, 24);
            this.chkDisplay.Name = "chkDisplay";
            this.chkDisplay.Size = new System.Drawing.Size(97, 24);
            this.chkDisplay.TabIndex = 6;
            this.chkDisplay.TabStop = true;
            this.chkDisplay.Text = "DISPLAY";
            this.chkDisplay.UseVisualStyleBackColor = true;
            this.chkDisplay.CheckedChanged += new System.EventHandler(this.chkDisplay_CheckedChanged);
            // 
            // lblRef
            // 
            this.lblRef.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRef.AutoSize = true;
            this.lblRef.Location = new System.Drawing.Point(655, 17);
            this.lblRef.Name = "lblRef";
            this.lblRef.Size = new System.Drawing.Size(120, 20);
            this.lblRef.TabIndex = 7;
            this.lblRef.Text = "REFERENCIA:";
            // 
            // gbEmpresa
            // 
            this.gbEmpresa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gbEmpresa.Controls.Add(this.chkHG);
            this.gbEmpresa.Controls.Add(this.chkMaxi);
            this.gbEmpresa.Controls.Add(this.chkOY);
            this.gbEmpresa.Location = new System.Drawing.Point(649, 158);
            this.gbEmpresa.Name = "gbEmpresa";
            this.gbEmpresa.Size = new System.Drawing.Size(116, 116);
            this.gbEmpresa.TabIndex = 8;
            this.gbEmpresa.TabStop = false;
            this.gbEmpresa.Text = "MARCA";
            // 
            // chkHG
            // 
            this.chkHG.AutoSize = true;
            this.chkHG.Location = new System.Drawing.Point(10, 81);
            this.chkHG.Name = "chkHG";
            this.chkHG.Size = new System.Drawing.Size(108, 24);
            this.chkHG.TabIndex = 4;
            this.chkHG.TabStop = true;
            this.chkHG.Text = "H. GREEN";
            this.chkHG.UseVisualStyleBackColor = true;
            this.chkHG.CheckedChanged += new System.EventHandler(this.chkHG_CheckedChanged);
            // 
            // gbEtq
            // 
            this.gbEtq.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.gbEtq.Controls.Add(this.chkDisplay);
            this.gbEtq.Controls.Add(this.chkMaster);
            this.gbEtq.Controls.Add(this.chkDosif1);
            this.gbEtq.Location = new System.Drawing.Point(771, 158);
            this.gbEtq.Name = "gbEtq";
            this.gbEtq.Size = new System.Drawing.Size(139, 116);
            this.gbEtq.TabIndex = 9;
            this.gbEtq.TabStop = false;
            this.gbEtq.Text = "ETIQUETA";
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Location = new System.Drawing.Point(649, 281);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(116, 37);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Añadir";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLimpiar.Location = new System.Drawing.Point(771, 281);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(139, 37);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Text = "Cancelar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // txtCant
            // 
            this.txtCant.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCant.Location = new System.Drawing.Point(781, 51);
            this.txtCant.Name = "txtCant";
            this.txtCant.Size = new System.Drawing.Size(127, 26);
            this.txtCant.TabIndex = 12;
            this.txtCant.Text = "1";
            this.txtCant.Leave += new System.EventHandler(this.txtCant_Leave);
            // 
            // txtPath
            // 
            this.txtPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPath.Location = new System.Drawing.Point(165, 368);
            this.txtPath.Name = "txtPath";
            this.txtPath.Size = new System.Drawing.Size(691, 26);
            this.txtPath.TabIndex = 13;
            // 
            // lblPathOut
            // 
            this.lblPathOut.AutoSize = true;
            this.lblPathOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPathOut.Location = new System.Drawing.Point(8, 371);
            this.lblPathOut.Name = "lblPathOut";
            this.lblPathOut.Size = new System.Drawing.Size(160, 20);
            this.lblPathOut.TabIndex = 14;
            this.lblPathOut.Text = "Directorio de salida:";
            // 
            // btnRuta
            // 
            this.btnRuta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRuta.Location = new System.Drawing.Point(865, 364);
            this.btnRuta.Name = "btnRuta";
            this.btnRuta.Size = new System.Drawing.Size(51, 30);
            this.btnRuta.TabIndex = 15;
            this.btnRuta.Text = "...";
            this.btnRuta.UseVisualStyleBackColor = true;
            this.btnRuta.Click += new System.EventHandler(this.btnRuta_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(1076, 364);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(76, 30);
            this.btnReset.TabIndex = 16;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnGenerar
            // 
            this.btnGenerar.BackColor = System.Drawing.SystemColors.Control;
            this.btnGenerar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerar.Location = new System.Drawing.Point(974, 364);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(96, 30);
            this.btnGenerar.TabIndex = 17;
            this.btnGenerar.Text = "Generar";
            this.btnGenerar.UseVisualStyleBackColor = false;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // lblLote
            // 
            this.lblLote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLote.AutoSize = true;
            this.lblLote.Location = new System.Drawing.Point(655, 92);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(58, 20);
            this.lblLote.TabIndex = 19;
            this.lblLote.Text = "LOTE:";
            // 
            // txtLote
            // 
            this.txtLote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLote.Location = new System.Drawing.Point(719, 86);
            this.txtLote.MaxLength = 10;
            this.txtLote.Name = "txtLote";
            this.txtLote.Size = new System.Drawing.Size(191, 26);
            this.txtLote.TabIndex = 18;
            this.txtLote.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLote_KeyPress);
            // 
            // btnIr
            // 
            this.btnIr.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIr.Location = new System.Drawing.Point(922, 366);
            this.btnIr.Name = "btnIr";
            this.btnIr.Size = new System.Drawing.Size(46, 30);
            this.btnIr.TabIndex = 20;
            this.btnIr.Text = "Ir";
            this.btnIr.UseVisualStyleBackColor = true;
            this.btnIr.Click += new System.EventHandler(this.btnIr_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(655, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 20);
            this.label1.TabIndex = 21;
            this.label1.Text = "CANTIDAD:";
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.Manuales);
            this.tabControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl.Location = new System.Drawing.Point(2, 3);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1154, 361);
            this.tabControl.TabIndex = 24;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // Manuales
            // 
            this.Manuales.Controls.Add(this.imgDesign);
            this.Manuales.Controls.Add(this.txtSaltos);
            this.Manuales.Controls.Add(this.lblSaltos);
            this.Manuales.Controls.Add(this.label1);
            this.Manuales.Controls.Add(this.dataGridView1);
            this.Manuales.Controls.Add(this.lblRef);
            this.Manuales.Controls.Add(this.lblLote);
            this.Manuales.Controls.Add(this.txtReferencia);
            this.Manuales.Controls.Add(this.txtLote);
            this.Manuales.Controls.Add(this.txtCant);
            this.Manuales.Controls.Add(this.gbEmpresa);
            this.Manuales.Controls.Add(this.btnLimpiar);
            this.Manuales.Controls.Add(this.gbEtq);
            this.Manuales.Controls.Add(this.btnAdd);
            this.Manuales.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Manuales.Location = new System.Drawing.Point(4, 29);
            this.Manuales.Name = "Manuales";
            this.Manuales.Padding = new System.Windows.Forms.Padding(3);
            this.Manuales.Size = new System.Drawing.Size(1146, 328);
            this.Manuales.TabIndex = 0;
            this.Manuales.Text = "Manuales";
            this.Manuales.UseVisualStyleBackColor = true;
            // 
            // imgDesign
            // 
            this.imgDesign.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imgDesign.Location = new System.Drawing.Point(916, 6);
            this.imgDesign.Name = "imgDesign";
            this.imgDesign.Size = new System.Drawing.Size(224, 312);
            this.imgDesign.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgDesign.TabIndex = 24;
            this.imgDesign.TabStop = false;
            // 
            // txtSaltos
            // 
            this.txtSaltos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSaltos.Location = new System.Drawing.Point(740, 123);
            this.txtSaltos.MaxLength = 4;
            this.txtSaltos.Name = "txtSaltos";
            this.txtSaltos.Size = new System.Drawing.Size(170, 26);
            this.txtSaltos.TabIndex = 23;
            this.txtSaltos.Text = "0";
            this.txtSaltos.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSaltos_KeyPress);
            this.txtSaltos.Leave += new System.EventHandler(this.txtSaltos_Leave);
            // 
            // lblSaltos
            // 
            this.lblSaltos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSaltos.AutoSize = true;
            this.lblSaltos.Location = new System.Drawing.Point(655, 126);
            this.lblSaltos.Name = "lblSaltos";
            this.lblSaltos.Size = new System.Drawing.Size(80, 20);
            this.lblSaltos.TabIndex = 22;
            this.lblSaltos.Text = "SALTOS:";
            // 
            // txtPath2
            // 
            this.txtPath2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPath2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPath2.Location = new System.Drawing.Point(165, 400);
            this.txtPath2.Name = "txtPath2";
            this.txtPath2.Size = new System.Drawing.Size(691, 26);
            this.txtPath2.TabIndex = 25;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(32, 403);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(127, 20);
            this.label8.TabIndex = 26;
            this.label8.Text = "Directorio PDF:";
            // 
            // btnRuta2
            // 
            this.btnRuta2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRuta2.Location = new System.Drawing.Point(865, 398);
            this.btnRuta2.Name = "btnRuta2";
            this.btnRuta2.Size = new System.Drawing.Size(51, 30);
            this.btnRuta2.TabIndex = 27;
            this.btnRuta2.Text = "...";
            this.btnRuta2.UseVisualStyleBackColor = true;
            this.btnRuta2.Click += new System.EventHandler(this.btnRuta2_Click);
            // 
            // btnIr2
            // 
            this.btnIr2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIr2.Location = new System.Drawing.Point(922, 398);
            this.btnIr2.Name = "btnIr2";
            this.btnIr2.Size = new System.Drawing.Size(46, 30);
            this.btnIr2.TabIndex = 28;
            this.btnIr2.Text = "Ir";
            this.btnIr2.UseVisualStyleBackColor = true;
            this.btnIr2.Click += new System.EventHandler(this.btnIr2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1159, 432);
            this.Controls.Add(this.btnIr2);
            this.Controls.Add(this.btnRuta2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtPath2);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.lblPathOut);
            this.Controls.Add(this.btnRuta);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.btnIr);
            this.Controls.Add(this.btnReset);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generador de etiquetas";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gbEmpresa.ResumeLayout(false);
            this.gbEmpresa.PerformLayout();
            this.gbEtq.ResumeLayout(false);
            this.gbEtq.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.Manuales.ResumeLayout(false);
            this.Manuales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgDesign)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtReferencia;
        private System.Windows.Forms.RadioButton chkMaxi;
        private System.Windows.Forms.RadioButton chkOY;
        private System.Windows.Forms.RadioButton chkDosif1;
        private System.Windows.Forms.RadioButton chkMaster;
        private System.Windows.Forms.RadioButton chkDisplay;
        private System.Windows.Forms.Label lblRef;
        private System.Windows.Forms.GroupBox gbEmpresa;
        private System.Windows.Forms.GroupBox gbEtq;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.TextBox txtCant;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Label lblPathOut;
        private System.Windows.Forms.Button btnRuta;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Label lblLote;
        private System.Windows.Forms.TextBox txtLote;
        private System.Windows.Forms.Button btnIr;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage Manuales;
        private System.Windows.Forms.TextBox txtSaltos;
        private System.Windows.Forms.Label lblSaltos;
        private System.Windows.Forms.PictureBox imgDesign;
        private System.Windows.Forms.RadioButton chkHG;
        private System.Windows.Forms.TextBox txtPath2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnRuta2;
        private System.Windows.Forms.Button btnIr2;
    }
}

