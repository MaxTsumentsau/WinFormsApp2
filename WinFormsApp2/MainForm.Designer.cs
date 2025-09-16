using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class MainForm
    {
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.ComboBox counterpartyComboBox;
        private System.Windows.Forms.ComboBox statusComboBox;
        private System.Windows.Forms.ComboBox countryComboBox;
        private System.Windows.Forms.DateTimePicker beginDatePicker;
        private System.Windows.Forms.DateTimePicker endDatePicker;
        private System.Windows.Forms.TextBox searchTextBox;
        private System.Windows.Forms.Button searchButton;
        private System.Windows.Forms.Button filterButton;
        private System.Windows.Forms.Button clearFilterButton;
        private System.Windows.Forms.Button addContractButton;
        private System.Windows.Forms.Button addCounterpartyButton;
        private System.Windows.Forms.Button closeContractButton;
        private System.Windows.Forms.Button generateReportButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.TableLayoutPanel mainPanel;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.Label lblCounterparty;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Label lblBeginDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Panel actionPanel;
        private System.Windows.Forms.Panel dataPanel;

        private void InitializeComponent()
        {
            dataGridView = new DataGridView();
            counterpartyComboBox = new ComboBox();
            statusComboBox = new ComboBox();
            countryComboBox = new ComboBox();
            beginDatePicker = new DateTimePicker();
            endDatePicker = new DateTimePicker();
            searchTextBox = new TextBox();
            searchButton = new Button();
            filterButton = new Button();
            clearFilterButton = new Button();
            addContractButton = new Button();
            addCounterpartyButton = new Button();
            closeContractButton = new Button();
            generateReportButton = new Button();
            statusLabel = new Label();
            mainPanel = new TableLayoutPanel();
            searchPanel = new Panel();
            filterPanel = new Panel();
            lblCounterparty = new Label();
            lblStatus = new Label();
            lblCountry = new Label();
            lblBeginDate = new Label();
            lblEndDate = new Label();
            actionPanel = new Panel();
            dataPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            mainPanel.SuspendLayout();
            searchPanel.SuspendLayout();
            filterPanel.SuspendLayout();
            actionPanel.SuspendLayout();
            dataPanel.SuspendLayout();
            SuspendLayout();
            // Таблица с договорами
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Margin = new Padding(3, 4, 3, 4);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(1347, 640);
            dataGridView.TabIndex = 0;
            // Список контрагентов
            counterpartyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            counterpartyComboBox.Location = new Point(97, 11);
            counterpartyComboBox.Margin = new Padding(3, 4, 3, 4);
            counterpartyComboBox.Name = "counterpartyComboBox";
            counterpartyComboBox.Size = new Size(180, 27);
            counterpartyComboBox.TabIndex = 1;
            // Статус договора
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.Items.AddRange(new object[] { "Все", "Открытые", "Закрытые" });
            statusComboBox.Location = new Point(334, 11);
            statusComboBox.Margin = new Padding(3, 4, 3, 4);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(171, 27);
            statusComboBox.TabIndex = 3;
            // Страна контрагента
            countryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            countryComboBox.Location = new Point(575, 11);
            countryComboBox.Margin = new Padding(3, 4, 3, 4);
            countryComboBox.Name = "countryComboBox";
            countryComboBox.Size = new Size(171, 27);
            countryComboBox.TabIndex = 5;
            // Дата начала (с)
            beginDatePicker.Format = DateTimePickerFormat.Short;
            beginDatePicker.Location = new Point(806, 11);
            beginDatePicker.Margin = new Padding(3, 4, 3, 4);
            beginDatePicker.Name = "beginDatePicker";
            beginDatePicker.ShowCheckBox = true;
            beginDatePicker.Size = new Size(137, 26);
            beginDatePicker.TabIndex = 7;
            // Дата окончания (по)
            endDatePicker.Format = DateTimePickerFormat.Short;
            endDatePicker.Location = new Point(1014, 11);
            endDatePicker.Margin = new Padding(3, 4, 3, 4);
            endDatePicker.Name = "endDatePicker";
            endDatePicker.ShowCheckBox = true;
            endDatePicker.Size = new Size(137, 26);
            endDatePicker.TabIndex = 9;
            // Поисковая строка
            searchTextBox.Location = new Point(11, 10);
            searchTextBox.Margin = new Padding(3, 4, 3, 4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Поиск по номеру или наименованию договора...";
            searchTextBox.Size = new Size(342, 26);
            searchTextBox.TabIndex = 0;
            // Кнопка поиска
            searchButton.Location = new Point(366, 8);
            searchButton.Margin = new Padding(3, 4, 3, 4);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(91, 29);
            searchButton.TabIndex = 1;
            searchButton.Text = "Поиск";
            searchButton.Click += SearchButton_Click;
            // Применить фильтр
            filterButton.Location = new Point(1165, 11);
            filterButton.Margin = new Padding(3, 4, 3, 4);
            filterButton.Name = "filterButton";
            filterButton.Size = new Size(91, 29);
            filterButton.TabIndex = 10;
            filterButton.Text = "Фильтр";
            filterButton.Click += FilterButton_Click;
            // Очистить фильтр
            clearFilterButton.Location = new Point(1262, 11);
            clearFilterButton.Margin = new Padding(3, 4, 3, 4);
            clearFilterButton.Name = "clearFilterButton";
            clearFilterButton.Size = new Size(91, 29);
            clearFilterButton.TabIndex = 11;
            clearFilterButton.Text = "Очистить";
            clearFilterButton.Click += ClearFilterButton_Click;
            // 
            // addContractButton
            // 
            addContractButton.Location = new Point(11, 10);
            addContractButton.Margin = new Padding(3, 4, 3, 4);
            addContractButton.Name = "addContractButton";
            addContractButton.Size = new Size(137, 29);
            addContractButton.TabIndex = 0;
            addContractButton.Text = "Добавить договор";
            addContractButton.Click += AddContractButton_Click;
            // 
            // addCounterpartyButton
            // 
            addCounterpartyButton.Location = new Point(160, 10);
            addCounterpartyButton.Margin = new Padding(3, 4, 3, 4);
            addCounterpartyButton.Name = "addCounterpartyButton";
            addCounterpartyButton.Size = new Size(160, 29);
            addCounterpartyButton.TabIndex = 1;
            addCounterpartyButton.Text = "Добавить контрагента";
            addCounterpartyButton.Click += AddCounterpartyButton_Click;
            // 
            // closeContractButton
            // 
            closeContractButton.Location = new Point(331, 10);
            closeContractButton.Margin = new Padding(3, 4, 3, 4);
            closeContractButton.Name = "closeContractButton";
            closeContractButton.Size = new Size(137, 29);
            closeContractButton.TabIndex = 2;
            closeContractButton.Text = "Закрыть договор";
            closeContractButton.Click += CloseContractButton_Click;
            // 
            // generateReportButton
            // 
            generateReportButton.Location = new Point(480, 10);
            generateReportButton.Margin = new Padding(3, 4, 3, 4);
            generateReportButton.Name = "generateReportButton";
            generateReportButton.Size = new Size(137, 29);
            generateReportButton.TabIndex = 3;
            generateReportButton.Text = "Отчет (PDF/Word)";
            generateReportButton.Click += GenerateReportButton_Click;
            // Статусная строка
            statusLabel.Dock = DockStyle.Bottom;
            statusLabel.Location = new Point(0, 801);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(1353, 25);
            statusLabel.TabIndex = 2;
            statusLabel.Text = "Готово";
            // Основная таблица раскладки
            mainPanel.ColumnCount = 1;
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainPanel.Controls.Add(searchPanel, 0, 0);
            mainPanel.Controls.Add(filterPanel, 0, 1);
            mainPanel.Controls.Add(actionPanel, 0, 2);
            mainPanel.Controls.Add(dataPanel, 0, 3);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Margin = new Padding(3, 4, 3, 4);
            mainPanel.Name = "mainPanel";
            mainPanel.RowCount = 4;
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainPanel.Size = new Size(1353, 801);
            mainPanel.TabIndex = 0;
            // Панель поиска
            searchPanel.Controls.Add(searchTextBox);
            searchPanel.Controls.Add(searchButton);
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Location = new Point(3, 4);
            searchPanel.Margin = new Padding(3, 4, 3, 4);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(1347, 43);
            searchPanel.TabIndex = 0;
            // Панель фильтров
            filterPanel.Controls.Add(lblCounterparty);
            filterPanel.Controls.Add(counterpartyComboBox);
            filterPanel.Controls.Add(lblStatus);
            filterPanel.Controls.Add(statusComboBox);
            filterPanel.Controls.Add(lblCountry);
            filterPanel.Controls.Add(countryComboBox);
            filterPanel.Controls.Add(lblBeginDate);
            filterPanel.Controls.Add(beginDatePicker);
            filterPanel.Controls.Add(lblEndDate);
            filterPanel.Controls.Add(endDatePicker);
            filterPanel.Controls.Add(filterButton);
            filterPanel.Controls.Add(clearFilterButton);
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Location = new Point(3, 55);
            filterPanel.Margin = new Padding(3, 4, 3, 4);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(1347, 43);
            filterPanel.TabIndex = 1;
            // Подпись: Контрагент
            lblCounterparty.AutoSize = true;
            lblCounterparty.Location = new Point(11, 15);
            lblCounterparty.Name = "lblCounterparty";
            lblCounterparty.Size = new Size(83, 19);
            lblCounterparty.TabIndex = 0;
            lblCounterparty.Text = "Контрагент:";
            // Подпись: Статус
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(283, 15);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(53, 19);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Статус:";
            // Подпись: Страна
            lblCountry.AutoSize = true;
            lblCountry.Location = new Point(515, 15);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(57, 19);
            lblCountry.TabIndex = 4;
            lblCountry.Text = "Страна:";
            // Подпись: Дата с
            lblBeginDate.AutoSize = true;
            lblBeginDate.Location = new Point(755, 15);
            lblBeginDate.Name = "lblBeginDate";
            lblBeginDate.Size = new Size(52, 19);
            lblBeginDate.TabIndex = 6;
            lblBeginDate.Text = "Дата с:";
            // Подпись: Дата по
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(952, 15);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(62, 19);
            lblEndDate.TabIndex = 8;
            lblEndDate.Text = "Дата по:";
            // Панель действий
            actionPanel.Controls.Add(addContractButton);
            actionPanel.Controls.Add(addCounterpartyButton);
            actionPanel.Controls.Add(closeContractButton);
            actionPanel.Controls.Add(generateReportButton);
            actionPanel.Dock = DockStyle.Top;
            actionPanel.Location = new Point(3, 106);
            actionPanel.Margin = new Padding(3, 4, 3, 4);
            actionPanel.Name = "actionPanel";
            actionPanel.Size = new Size(1347, 43);
            actionPanel.TabIndex = 2;
            // Панель данных (сетка)
            dataPanel.Controls.Add(dataGridView);
            dataPanel.Dock = DockStyle.Fill;
            dataPanel.Location = new Point(3, 157);
            dataPanel.Margin = new Padding(3, 4, 3, 4);
            dataPanel.Name = "dataPanel";
            dataPanel.Size = new Size(1347, 640);
            dataPanel.TabIndex = 3;
            // Настройки формы
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1353, 826);
            Controls.Add(mainPanel);
            Controls.Add(statusLabel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Система управления договорами";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            mainPanel.ResumeLayout(false);
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            actionPanel.ResumeLayout(false);
            dataPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}


