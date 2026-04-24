
namespace Interface_de_Planejamento___Prensa_v2
{
    partial class Horarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Horarios));
            this.btSALVAR = new System.Windows.Forms.Button();
            this.cbOPE1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbHORA = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btSALVAR
            // 
            this.btSALVAR.Location = new System.Drawing.Point(287, 39);
            this.btSALVAR.Name = "btSALVAR";
            this.btSALVAR.Size = new System.Drawing.Size(75, 23);
            this.btSALVAR.TabIndex = 0;
            this.btSALVAR.Text = "SALVAR";
            this.btSALVAR.UseVisualStyleBackColor = true;
            this.btSALVAR.Click += new System.EventHandler(this.btSALVAR_Click);
            // 
            // cbOPE1
            // 
            this.cbOPE1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbOPE1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOPE1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbOPE1.FormattingEnabled = true;
            this.cbOPE1.Location = new System.Drawing.Point(82, 12);
            this.cbOPE1.Name = "cbOPE1";
            this.cbOPE1.Size = new System.Drawing.Size(280, 21);
            this.cbOPE1.TabIndex = 5;
            this.cbOPE1.SelectedIndexChanged += new System.EventHandler(this.cbOPE1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "OPERADOR";
            // 
            // cbHORA
            // 
            this.cbHORA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbHORA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHORA.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbHORA.FormattingEnabled = true;
            this.cbHORA.Location = new System.Drawing.Point(82, 39);
            this.cbHORA.Name = "cbHORA";
            this.cbHORA.Size = new System.Drawing.Size(102, 21);
            this.cbHORA.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "HORARIO";
            // 
            // Horarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(374, 75);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbHORA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbOPE1);
            this.Controls.Add(this.btSALVAR);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Horarios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Horarios";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btSALVAR;
        private System.Windows.Forms.ComboBox cbOPE1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbHORA;
        private System.Windows.Forms.Label label1;
    }
}