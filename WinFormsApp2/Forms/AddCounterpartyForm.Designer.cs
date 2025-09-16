using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2.Forms
{
    public partial class AddCounterpartyForm
    {
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox unpTextBox;
        private System.Windows.Forms.TextBox contactTextBox;
        private System.Windows.Forms.TextBox countryTextBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Panel buttonPanel;

        private void InitializeComponent()
        {
            nameTextBox = new TextBox();
            unpTextBox = new TextBox();
            contactTextBox = new TextBox();
            countryTextBox = new TextBox();
            saveButton = new Button();
            cancelButton = new Button();
            tableLayout = new TableLayoutPanel();
            buttonPanel = new Panel();
            SuspendLayout();
            // Параметры формы
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавить контрагента";
            // Табличная раскладка
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.ColumnCount = 2;
            tableLayout.RowCount = 5;
            tableLayout.Padding = new Padding(20);
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            // Поля ввода
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Width = 300;

            unpTextBox.Name = "unpTextBox";
            unpTextBox.Width = 200;

            contactTextBox.Name = "contactTextBox";
            contactTextBox.Width = 300;
            contactTextBox.Multiline = true;
            contactTextBox.Height = 60;

            countryTextBox.Name = "countryTextBox";
            countryTextBox.Width = 200;

            saveButton.Text = "Сохранить";
            saveButton.DialogResult = DialogResult.OK;
            saveButton.Width = 100;
            saveButton.Click += SaveButton_Click;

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

            tableLayout.Controls.Add(new Label { Text = "Наименование:", AutoSize = true }, 0, 0);
            tableLayout.Controls.Add(nameTextBox, 1, 0);
            tableLayout.Controls.Add(new Label { Text = "УНП:", AutoSize = true }, 0, 1);
            tableLayout.Controls.Add(unpTextBox, 1, 1);
            tableLayout.Controls.Add(new Label { Text = "Контактные данные:", AutoSize = true }, 0, 2);
            tableLayout.Controls.Add(contactTextBox, 1, 2);
            tableLayout.Controls.Add(new Label { Text = "Страна:", AutoSize = true }, 0, 3);
            tableLayout.Controls.Add(countryTextBox, 1, 3);

            Controls.Add(tableLayout);
            Controls.Add(buttonPanel);

            ResumeLayout(false);
        }
    }
}


