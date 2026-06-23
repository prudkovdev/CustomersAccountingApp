namespace CustomersAccountingApp.Forms
{
    partial class IndividualSearchForm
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
            this.innMTB = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.innRB = new System.Windows.Forms.RadioButton();
            this.numberTB = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.seriesTB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.seriesAndNumberRB = new System.Windows.Forms.RadioButton();
            this.cancelButton = new System.Windows.Forms.Button();
            this.searchButton = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panel1.Controls.Add(this.innMTB);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.innRB);
            this.panel1.Controls.Add(this.numberTB);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.seriesTB);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.seriesAndNumberRB);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(528, 176);
            this.panel1.TabIndex = 0;
            // 
            // innMTB
            // 
            this.innMTB.Enabled = false;
            this.innMTB.Location = new System.Drawing.Point(104, 128);
            this.innMTB.Mask = "999999999000";
            this.innMTB.Name = "innMTB";
            this.innMTB.Size = new System.Drawing.Size(200, 22);
            this.innMTB.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(48, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "ИНН:";
            // 
            // innRB
            // 
            this.innRB.AutoSize = true;
            this.innRB.Location = new System.Drawing.Point(24, 96);
            this.innRB.Name = "innRB";
            this.innRB.Size = new System.Drawing.Size(473, 20);
            this.innRB.TabIndex = 5;
            this.innRB.Text = "С помощью идентификационного номера налогоплательщика (ИНН)";
            this.innRB.UseVisualStyleBackColor = true;
            this.innRB.CheckedChanged += new System.EventHandler(this.InnRB_CheckedChanged);
            // 
            // numberTB
            // 
            this.numberTB.Location = new System.Drawing.Point(288, 56);
            this.numberTB.Name = "numberTB";
            this.numberTB.Size = new System.Drawing.Size(96, 22);
            this.numberTB.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(224, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Номер:";
            // 
            // seriesTB
            // 
            this.seriesTB.Location = new System.Drawing.Point(112, 56);
            this.seriesTB.Name = "seriesTB";
            this.seriesTB.Size = new System.Drawing.Size(96, 22);
            this.seriesTB.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Серия:";
            // 
            // seriesAndNumberRB
            // 
            this.seriesAndNumberRB.AutoSize = true;
            this.seriesAndNumberRB.Checked = true;
            this.seriesAndNumberRB.Location = new System.Drawing.Point(24, 24);
            this.seriesAndNumberRB.Name = "seriesAndNumberRB";
            this.seriesAndNumberRB.Size = new System.Drawing.Size(269, 20);
            this.seriesAndNumberRB.TabIndex = 0;
            this.seriesAndNumberRB.TabStop = true;
            this.seriesAndNumberRB.Text = "С помощью серии и номера паспорта";
            this.seriesAndNumberRB.UseVisualStyleBackColor = true;
            this.seriesAndNumberRB.CheckedChanged += new System.EventHandler(this.SeriesAndNumberRB_CheckedChanged);
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(296, 192);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(96, 23);
            this.cancelButton.TabIndex = 1;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // searchButton
            // 
            this.searchButton.Location = new System.Drawing.Point(408, 192);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(96, 23);
            this.searchButton.TabIndex = 2;
            this.searchButton.Text = "Найти";
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.SearchButton_Click);
            // 
            // IndividualSearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 233);
            this.Controls.Add(this.searchButton);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "IndividualSearchForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Поиск клиента - физлица";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox numberTB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox seriesTB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton seriesAndNumberRB;
        private System.Windows.Forms.MaskedTextBox innMTB;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton innRB;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button searchButton;
    }
}