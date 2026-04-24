
namespace Interface_de_Planejamento___Prensa_v2
{
    partial class Ofs_Prensa
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ofs_Prensa));
            this.dgwOFS = new System.Windows.Forms.DataGridView();
            this.dgwLINK = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btSALVA = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cbOPE1 = new System.Windows.Forms.ComboBox();
            this.dgwOPE = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.btHORARIO = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgwOFS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwLINK)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwOPE)).BeginInit();
            this.SuspendLayout();
            // 
            // dgwOFS
            // 
            this.dgwOFS.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgwOFS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwOFS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwOFS.Location = new System.Drawing.Point(12, 33);
            this.dgwOFS.Name = "dgwOFS";
            this.dgwOFS.ReadOnly = true;
            this.dgwOFS.Size = new System.Drawing.Size(377, 371);
            this.dgwOFS.TabIndex = 0;
            this.dgwOFS.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgwOFS_CellDoubleClick);
            // 
            // dgwLINK
            // 
            this.dgwLINK.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgwLINK.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwLINK.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwLINK.Location = new System.Drawing.Point(399, 33);
            this.dgwLINK.Name = "dgwLINK";
            this.dgwLINK.ReadOnly = true;
            this.dgwLINK.Size = new System.Drawing.Size(377, 220);
            this.dgwLINK.TabIndex = 1;
            this.dgwLINK.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgwLINK_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "OF\'s Planejadas";
            // 
            // btSALVA
            // 
            this.btSALVA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btSALVA.Location = new System.Drawing.Point(701, 415);
            this.btSALVA.Name = "btSALVA";
            this.btSALVA.Size = new System.Drawing.Size(75, 23);
            this.btSALVA.TabIndex = 3;
            this.btSALVA.Text = "SALVAR";
            this.btSALVA.UseVisualStyleBackColor = true;
            this.btSALVA.Click += new System.EventHandler(this.btSALVA_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(516, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "OPERADOR";
            // 
            // cbOPE1
            // 
            this.cbOPE1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbOPE1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOPE1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbOPE1.FormattingEnabled = true;
            this.cbOPE1.Location = new System.Drawing.Point(591, 6);
            this.cbOPE1.Name = "cbOPE1";
            this.cbOPE1.Size = new System.Drawing.Size(185, 21);
            this.cbOPE1.TabIndex = 4;
            this.cbOPE1.SelectedIndexChanged += new System.EventHandler(this.cbOPE1_SelectedIndexChanged);
            // 
            // dgwOPE
            // 
            this.dgwOPE.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.dgwOPE.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwOPE.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwOPE.Location = new System.Drawing.Point(399, 277);
            this.dgwOPE.Name = "dgwOPE";
            this.dgwOPE.ReadOnly = true;
            this.dgwOPE.Size = new System.Drawing.Size(377, 127);
            this.dgwOPE.TabIndex = 6;
            this.dgwOPE.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgwOPE_CellClick);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(396, 261);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "TEMPO DE TRABALHO";
            // 
            // btHORARIO
            // 
            this.btHORARIO.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btHORARIO.Location = new System.Drawing.Point(12, 415);
            this.btHORARIO.Name = "btHORARIO";
            this.btHORARIO.Size = new System.Drawing.Size(75, 23);
            this.btHORARIO.TabIndex = 8;
            this.btHORARIO.Text = "HORARIO";
            this.btHORARIO.UseVisualStyleBackColor = true;
            this.btHORARIO.Click += new System.EventHandler(this.btHORARIO_Click);
            // 
            // Ofs_Prensa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 450);
            this.Controls.Add(this.btHORARIO);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgwOPE);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbOPE1);
            this.Controls.Add(this.btSALVA);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgwLINK);
            this.Controls.Add(this.dgwOFS);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Ofs_Prensa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OF\'s PLANEJADAS";
            ((System.ComponentModel.ISupportInitialize)(this.dgwOFS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwLINK)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwOPE)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgwOFS;
        private System.Windows.Forms.DataGridView dgwLINK;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btSALVA;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbOPE1;
        private System.Windows.Forms.DataGridView dgwOPE;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btHORARIO;
    }
}