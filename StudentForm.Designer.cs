using System;
using System.Drawing;
using System.Linq;
namespace EtkinlikOtomasyonSistemi
{
    partial class StudentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvKatildigimEtkinlikler = new System.Windows.Forms.DataGridView();
            this.dgvTumEtkinlikler = new System.Windows.Forms.DataGridView();
            this.btnKatil = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKatildigimEtkinlikler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumEtkinlikler)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Katıldığım Etkinlikler";
            // 
            // dgvKatildigimEtkinlikler
            // 
            this.dgvKatildigimEtkinlikler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKatildigimEtkinlikler.Location = new System.Drawing.Point(12, 32);
            this.dgvKatildigimEtkinlikler.Name = "dgvKatildigimEtkinlikler";
            this.dgvKatildigimEtkinlikler.RowHeadersWidth = 51;
            this.dgvKatildigimEtkinlikler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKatildigimEtkinlikler.Size = new System.Drawing.Size(750, 150);
            this.dgvKatildigimEtkinlikler.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 195);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tüm Etkinlikler";
            // 
            // dgvTumEtkinlikler
            // 
            this.dgvTumEtkinlikler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTumEtkinlikler.Location = new System.Drawing.Point(12, 218);
            this.dgvTumEtkinlikler.Name = "dgvTumEtkinlikler";
            this.dgvTumEtkinlikler.RowHeadersWidth = 51;
            this.dgvTumEtkinlikler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTumEtkinlikler.Size = new System.Drawing.Size(750, 150);
            this.dgvTumEtkinlikler.TabIndex = 1;
            // 
            // btnKatil
            // 
            this.btnKatil.Location = new System.Drawing.Point(597, 385);
            this.btnKatil.Name = "btnKatil";
            this.btnKatil.Size = new System.Drawing.Size(165, 40);
            this.btnKatil.TabIndex = 2;
            this.btnKatil.Text = "Seçili Etkinliğe Katıl";
            this.btnKatil.UseVisualStyleBackColor = true;
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKatil);
            this.Controls.Add(this.dgvTumEtkinlikler);
            this.Controls.Add(this.dgvKatildigimEtkinlikler);
            this.Name = "StudentForm";
            this.Text = "Öğrenci Paneli";
            ((System.ComponentModel.ISupportInitialize)(this.dgvKatildigimEtkinlikler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumEtkinlikler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvKatildigimEtkinlikler;
        private System.Windows.Forms.DataGridView dgvTumEtkinlikler;
        private System.Windows.Forms.Button btnKatil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}