namespace CustomersAccountingApp.Forms
{
    partial class CompanySearchForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.ogrnMTB = new System.Windows.Forms.MaskedTextBox();
            this.innMTB = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.innRB = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.ogrnRB = new System.Windows.Forms.RadioButton();
            this.searchButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panel1.Controls.Add(this.ogrnMTB);
            this.panel1.Controls.Add(this.innMTB);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.innRB);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.ogrnRB);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(568, 176);
            this.panel1.TabIndex = 3;
            // 
            // ogrnMTB
            // 
            this.ogrnMTB.Location = new System.Drawing.Point(112, 56);
            this.ogrnMTB.Mask = "9999999999999";
            this.ogrnMTB.Name = "ogrnMTB";
            this.ogrnMTB.Size = new System.Drawing.Size(200, 22);
            this.ogrnMTB.TabIndex = 2;
            // 
            // innMTB
            // 
            this.innMTB.Enabled = false;
            this.innMTB.Location = new System.Drawing.Point(112, 128);
            this.innMTB.Mask = "9999999999";
            this.innMTB.Name = "innMTB";
            this.innMTB.Size = new System.Drawing.Size(200, 22);
            this.innMTB.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(48, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "ИНН:";
            // 
            // innRB
            // 
            this.innRB.AutoSize = true;
            this.innRB.Location = new System.Drawing.Point(24, 96);
            this.innRB.Name = "innRB";
            this.innRB.Size = new System.Drawing.Size(473, 20);
            this.innRB.TabIndex = 3;
            this.innRB.Text = "С помощью идентификационного номера налогоплательщика (ИНН)";
            this.innRB.UseVisualStyleBackColor = true;
            this.innRB.CheckedChanged += new System.EventHandler(this.innRB_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "ОГРН:";
            // 
            // ogrnRB
            // 
            this.ogrnRB.AutoSize = true;
            this.ogrnRB.Checked = true;
            this.ogrnRB.Location = new System.Drawing.Point(24, 24);
            this.ogrnRB.Name = "ogrnRB";
            this.ogrnRB.Size = new System.Drawing.Size(519, 20);
            this.ogrnRB.TabIndex = 0;
            this.ogrnRB.TabStop = true;
            this.ogrnRB.Text = "С помощью основного государственного регистрационного номера (ОГРН)";
            this.ogrnRB.UseVisualStyleBackColor = true;
            this.ogrnRB.CheckedChanged += new System.EventHandler(this.ogrnRB_CheckedChanged);
            // 
            // searchButton
            // 
            this.searchButton.Location = new System.Drawing.Point(448, 192);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(96, 23);
            this.searchButton.TabIndex = 5;
            this.searchButton.Text = "Найти";
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(336, 192);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(96, 23);
            this.cancelButton.TabIndex = 4;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // CompanySearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(568, 233);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.searchButton);
            this.Controls.Add(this.cancelButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CompanySearchForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Поиск клиента - юрлица";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.MaskedTextBox innMTB;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton innRB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton ogrnRB;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.MaskedTextBox ogrnMTB;
    }
}