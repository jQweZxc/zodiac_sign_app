using System;
using System.Windows.Forms;

namespace ZodiacSignApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnShowFact;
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
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtZodiacSign = new System.Windows.Forms.TextBox();
            this.btnFindByZodiac = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.btnFindByLastName = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMonth = new System.Windows.Forms.TextBox();
            this.btnFindByMonth = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnSortByLastName = new System.Windows.Forms.Button();
            this.btnSortByBirthDate = new System.Windows.Forms.Button();
            this.btnSortByZodiac = new System.Windows.Forms.Button();
            this.btnLoadFromFile = new System.Windows.Forms.Button();
            this.btnSaveToFile = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // btnShowFact
            // 
            this.btnShowFact = new System.Windows.Forms.Button();
            this.btnShowFact.Location = new System.Drawing.Point(12, 420);
            this.btnShowFact.Name = "btnShowFact";
            this.btnShowFact.Size = new System.Drawing.Size(180, 23);
            this.btnShowFact.TabIndex = 20;
            this.btnShowFact.Text = "Показать факт о знаке";
            this.btnShowFact.UseVisualStyleBackColor = true;
            this.btnShowFact.Click += new System.EventHandler(this.btnShowFact_Click);
            // 
            // dataGridView
            // 
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Location = new System.Drawing.Point(12, 12);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.Size = new System.Drawing.Size(600, 250);
            this.dataGridView.TabIndex = 0;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(12, 275);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(110, 13);
            this.lblCount.TabIndex = 1;
            this.lblCount.Text = "Количество записей: 0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 300);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Знак зодиака:";
            // 
            // txtZodiacSign
            // 
            this.txtZodiacSign.Location = new System.Drawing.Point(97, 297);
            this.txtZodiacSign.Name = "txtZodiacSign";
            this.txtZodiacSign.Size = new System.Drawing.Size(100, 20);
            this.txtZodiacSign.TabIndex = 3;
            // 
            // btnFindByZodiac
            // 
            this.btnFindByZodiac.Location = new System.Drawing.Point(203, 295);
            this.btnFindByZodiac.Name = "btnFindByZodiac";
            this.btnFindByZodiac.Size = new System.Drawing.Size(120, 23);
            this.btnFindByZodiac.TabIndex = 4;
            this.btnFindByZodiac.Text = "Найти по знаку";
            this.btnFindByZodiac.UseVisualStyleBackColor = true;
            this.btnFindByZodiac.Click += new System.EventHandler(this.btnFindByZodiac_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 330);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Фамилия:";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(97, 327);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(100, 20);
            this.txtLastName.TabIndex = 6;
            // 
            // btnFindByLastName
            // 
            this.btnFindByLastName.Location = new System.Drawing.Point(203, 325);
            this.btnFindByLastName.Name = "btnFindByLastName";
            this.btnFindByLastName.Size = new System.Drawing.Size(120, 23);
            this.btnFindByLastName.TabIndex = 7;
            this.btnFindByLastName.Text = "Найти по фамилии";
            this.btnFindByLastName.UseVisualStyleBackColor = true;
            this.btnFindByLastName.Click += new System.EventHandler(this.btnFindByLastName_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 360);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Месяц (1-12):";
            // 
            // txtMonth
            // 
            this.txtMonth.Location = new System.Drawing.Point(97, 357);
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.Size = new System.Drawing.Size(100, 20);
            this.txtMonth.TabIndex = 9;
            // 
            // btnFindByMonth
            // 
            this.btnFindByMonth.Location = new System.Drawing.Point(203, 355);
            this.btnFindByMonth.Name = "btnFindByMonth";
            this.btnFindByMonth.Size = new System.Drawing.Size(120, 23);
            this.btnFindByMonth.TabIndex = 10;
            this.btnFindByMonth.Text = "Найти по месяцу";
            this.btnFindByMonth.UseVisualStyleBackColor = true;
            this.btnFindByMonth.Click += new System.EventHandler(this.btnFindByMonth_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(350, 295);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 23);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(436, 295);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(80, 23);
            this.btnEdit.TabIndex = 12;
            this.btnEdit.Text = "Редактировать";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(522, 295);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 23);
            this.btnDelete.TabIndex = 13;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.Location = new System.Drawing.Point(350, 325);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(80, 23);
            this.btnShowAll.TabIndex = 14;
            this.btnShowAll.Text = "Показать все";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnSortByLastName
            // 
            this.btnSortByLastName.Location = new System.Drawing.Point(350, 355);
            this.btnSortByLastName.Name = "btnSortByLastName";
            this.btnSortByLastName.Size = new System.Drawing.Size(120, 23);
            this.btnSortByLastName.TabIndex = 15;
            this.btnSortByLastName.Text = "Сорт. по фамилии";
            this.btnSortByLastName.UseVisualStyleBackColor = true;
            this.btnSortByLastName.Click += new System.EventHandler(this.btnSortByLastName_Click);
            // 
            // btnSortByBirthDate
            // 
            this.btnSortByBirthDate.Location = new System.Drawing.Point(476, 355);
            this.btnSortByBirthDate.Name = "btnSortByBirthDate";
            this.btnSortByBirthDate.Size = new System.Drawing.Size(120, 23);
            this.btnSortByBirthDate.TabIndex = 16;
            this.btnSortByBirthDate.Text = "Сорт. по дате";
            this.btnSortByBirthDate.UseVisualStyleBackColor = true;
            this.btnSortByBirthDate.Click += new System.EventHandler(this.btnSortByBirthDate_Click);
            // 
            // btnSortByZodiac
            // 
            this.btnSortByZodiac.Location = new System.Drawing.Point(350, 385);
            this.btnSortByZodiac.Name = "btnSortByZodiac";
            this.btnSortByZodiac.Size = new System.Drawing.Size(120, 23);
            this.btnSortByZodiac.TabIndex = 17;
            this.btnSortByZodiac.Text = "Сорт. по знаку";
            this.btnSortByZodiac.UseVisualStyleBackColor = true;
            this.btnSortByZodiac.Click += new System.EventHandler(this.btnSortByZodiac_Click);
            // 
            // btnLoadFromFile
            // 
            this.btnLoadFromFile.Location = new System.Drawing.Point(12, 390);
            this.btnLoadFromFile.Name = "btnLoadFromFile";
            this.btnLoadFromFile.Size = new System.Drawing.Size(150, 23);
            this.btnLoadFromFile.TabIndex = 18;
            this.btnLoadFromFile.Text = "Загрузить из файла";
            this.btnLoadFromFile.UseVisualStyleBackColor = true;
            this.btnLoadFromFile.Click += new System.EventHandler(this.btnLoadFromFile_Click);
            // 
            // btnSaveToFile
            // 
            this.btnSaveToFile.Location = new System.Drawing.Point(168, 390);
            this.btnSaveToFile.Name = "btnSaveToFile";
            this.btnSaveToFile.Size = new System.Drawing.Size(150, 23);
            this.btnSaveToFile.TabIndex = 19;
            this.btnSaveToFile.Text = "Сохранить в файл";
            this.btnSaveToFile.UseVisualStyleBackColor = true;
            this.btnSaveToFile.Click += new System.EventHandler(this.btnSaveToFile_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 450);
            this.Controls.Add(this.btnSaveToFile);
            this.Controls.Add(this.btnLoadFromFile);
            this.Controls.Add(this.btnSortByZodiac);
            this.Controls.Add(this.btnSortByBirthDate);
            this.Controls.Add(this.btnSortByLastName);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnFindByMonth);
            this.Controls.Add(this.txtMonth);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnFindByLastName);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnFindByZodiac);
            this.Controls.Add(this.txtZodiacSign);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.dataGridView);
            this.Name = "MainForm";
            this.Text = "Определение знака зодиака";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            this.Controls.Add(this.btnShowFact);
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtZodiacSign;
        private System.Windows.Forms.Button btnFindByZodiac;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Button btnFindByLastName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMonth;
        private System.Windows.Forms.Button btnFindByMonth;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnSortByLastName;
        private System.Windows.Forms.Button btnSortByBirthDate;
        private System.Windows.Forms.Button btnSortByZodiac;
        private System.Windows.Forms.Button btnLoadFromFile;
        private System.Windows.Forms.Button btnSaveToFile;

    }
}