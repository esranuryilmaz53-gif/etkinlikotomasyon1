namespace EtkinlikOtomasyonSistemi
{
    partial class PresidentForm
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
            dgvKulupEtkinlikleri = new DataGridView();
            btnCreate = new Button();
            txtEventName = new TextBox();
            txtEventTime = new TextBox();
            txtEventLocation = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            E = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvKulupEtkinlikleri).BeginInit();
            SuspendLayout();
            // 
            // dgvKulupEtkinlikleri
            // 
            dgvKulupEtkinlikleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKulupEtkinlikleri.Location = new Point(44, 29);
            dgvKulupEtkinlikleri.Name = "dgvKulupEtkinlikleri";
            dgvKulupEtkinlikleri.RowHeadersWidth = 51;
            dgvKulupEtkinlikleri.Size = new Size(675, 367);
            dgvKulupEtkinlikleri.TabIndex = 0;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(230, 323);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(205, 29);
            btnCreate.TabIndex = 1;
            btnCreate.Text = "Etkinlik Oluştur";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // txtEventName
            // 
            txtEventName.Location = new Point(269, 124);
            txtEventName.Name = "txtEventName";
            txtEventName.Size = new Size(226, 27);
            txtEventName.TabIndex = 2;
            // 
            // txtEventTime
            // 
            txtEventTime.Location = new Point(269, 237);
            txtEventTime.Name = "txtEventTime";
            txtEventTime.Size = new Size(145, 27);
            txtEventTime.TabIndex = 3;
            // 
            // txtEventLocation
            // 
            txtEventLocation.Location = new Point(269, 181);
            txtEventLocation.Name = "txtEventLocation";
            txtEventLocation.Size = new Size(177, 27);
            txtEventLocation.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(154, 127);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 5;
            label1.Text = "Etkinlik Adı :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(154, 184);
            label2.Name = "label2";
            label2.Size = new Size(91, 20);
            label2.TabIndex = 6;
            label2.Text = "Etkinlik yeri :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(130, 240);
            label3.Name = "label3";
            label3.Size = new Size(115, 20);
            label3.TabIndex = 7;
            label3.Text = "Etkinlik zamanı :";
            // 
            // E
            // 
            E.AutoSize = true;
            E.Location = new Point(269, 68);
            E.Name = "E";
            E.Size = new Size(174, 20);
            E.TabIndex = 8;
            E.Text = "Etkinlik Oluşturma Formu";
            // 
            // PresidentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(E);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEventLocation);
            Controls.Add(txtEventTime);
            Controls.Add(txtEventName);
            Controls.Add(btnCreate);
            Controls.Add(dgvKulupEtkinlikleri);
            Name = "PresidentForm";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dgvKulupEtkinlikleri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvKulupEtkinlikleri;
        private Button btnCreate;
        private TextBox txtEventName;
        private TextBox txtEventTime;
        private TextBox txtEventLocation;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label E;
    }
}