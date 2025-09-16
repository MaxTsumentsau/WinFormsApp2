using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2.Forms
{
    public partial class AddContractForm
    {
        private System.Windows.Forms.ComboBox counterpartyComboBox;
        private System.Windows.Forms.ComboBox currencyComboBox;
        private System.Windows.Forms.TextBox contractNoTextBox;
        private System.Windows.Forms.TextBox contractNameTextBox;
        private System.Windows.Forms.DateTimePicker beginDatePicker;
        private System.Windows.Forms.DateTimePicker endDatePicker;
        private System.Windows.Forms.NumericUpDown priceNumericUpDown;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Panel pricePanel;
        private System.Windows.Forms.Panel buttonPanel;

        private void InitializeComponent()
        {
            counterpartyComboBox = new ComboBox();
            currencyComboBox = new ComboBox();
            contractNoTextBox = new TextBox();
            contractNameTextBox = new TextBox();
            beginDatePicker = new DateTimePicker();
            endDatePicker = new DateTimePicker();
            priceNumericUpDown = new NumericUpDown();
            saveButton = new Button();
            cancelButton = new Button();
            tableLayout = new TableLayoutPanel();
            pricePanel = new Panel();
            buttonPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).BeginInit();
            SuspendLayout();
            // Параметры формы
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 400);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавить договор";
            // Табличная раскладка
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.ColumnCount = 2;
            tableLayout.RowCount = 8;
            tableLayout.Padding = new Padding(20);
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            // Номер договора
            contractNoTextBox.Name = "contractNoTextBox";
            contractNoTextBox.Width = 300;
            // Наименование договора
            contractNameTextBox.Name = "contractNameTextBox";
            contractNameTextBox.Width = 300;
            // Контрагент
            counterpartyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            counterpartyComboBox.Width = 300;
            counterpartyComboBox.Name = "counterpartyComboBox";
            // Валюта
            currencyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            currencyComboBox.Width = 100;
            currencyComboBox.Name = "currencyComboBox";
            // Дата начала
            beginDatePicker.Format = DateTimePickerFormat.Short;
            beginDatePicker.Width = 120;
            beginDatePicker.Name = "beginDatePicker";
            // Дата окончания
            endDatePicker.Format = DateTimePickerFormat.Short;
            endDatePicker.Width = 120;
            endDatePicker.Name = "endDatePicker";
            // Цена
            priceNumericUpDown.DecimalPlaces = 2;
            priceNumericUpDown.Maximum = 999999999;
            priceNumericUpDown.Width = 150;
            priceNumericUpDown.Name = "priceNumericUpDown";
            // Блок цена + валюта
            pricePanel.Controls.Add(priceNumericUpDown);
            pricePanel.Controls.Add(currencyComboBox);
            currencyComboBox.Location = new Point(160, 0);
            // Кнопка Сохранить
            saveButton.Text = "Сохранить";
            saveButton.DialogResult = DialogResult.OK;
            saveButton.Width = 100;
            saveButton.Click += SaveButton_Click;
            // Кнопка Отмена
            cancelButton.Text = "Отмена";
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Width = 100;
            // Панель кнопок
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 50;
            buttonPanel.Controls.Add(saveButton);
            buttonPanel.Controls.Add(cancelButton);
            saveButton.Location = new Point(200, 15);
            cancelButton.Location = new Point(310, 15);
            // 
            // tableLayout controls
            // 
            tableLayout.Controls.Add(new Label { Text = "Номер договора:", AutoSize = true }, 0, 0);
            tableLayout.Controls.Add(contractNoTextBox, 1, 0);
            tableLayout.Controls.Add(new Label { Text = "Наименование:", AutoSize = true }, 0, 1);
            tableLayout.Controls.Add(contractNameTextBox, 1, 1);
            tableLayout.Controls.Add(new Label { Text = "Контрагент:", AutoSize = true }, 0, 2);
            tableLayout.Controls.Add(counterpartyComboBox, 1, 2);
            tableLayout.Controls.Add(new Label { Text = "Дата начала:", AutoSize = true }, 0, 3);
            tableLayout.Controls.Add(beginDatePicker, 1, 3);
            tableLayout.Controls.Add(new Label { Text = "Дата окончания:", AutoSize = true }, 0, 4);
            tableLayout.Controls.Add(endDatePicker, 1, 4);
            tableLayout.Controls.Add(new Label { Text = "Цена:", AutoSize = true }, 0, 5);
            tableLayout.Controls.Add(pricePanel, 1, 5);

            Controls.Add(tableLayout);
            Controls.Add(buttonPanel);

            ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).EndInit();
            ResumeLayout(false);
        }
    }
}


