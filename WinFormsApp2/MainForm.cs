using System.Data;
using System.ComponentModel;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Repositories;
using WinFormsApp2.Services;
using WinFormsApp2.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace WinFormsApp2
{
    public partial class MainForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReportService _reportService;
        private readonly IServiceProvider _serviceProvider;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(IUnitOfWork unitOfWork, IReportService reportService, IServiceProvider serviceProvider) : this()
        {
            _unitOfWork = unitOfWork;
            _reportService = reportService;
            _serviceProvider = serviceProvider;
            if (!IsInDesignMode())
            {
                LoadData();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        private async void LoadData()
        {
            try
            {
                statusLabel.Text = "Загрузка данных...";
                Application.DoEvents();

                // Load contracts
                var contracts = await _unitOfWork.Contracts.GetContractsWithDetailsAsync();
                BindDataGrid(contracts);

                // Load counterparties for filter (show names)
                var counterparties = await _unitOfWork.Counterparties.GetAllAsync();
                counterpartyComboBox.DisplayMember = nameof(Counterparty.Counterparty_Name);
                counterpartyComboBox.ValueMember = nameof(Counterparty.Id_Counterparty);
                var cpList = new List<object>();
                cpList.Add("Все");
                cpList.AddRange(counterparties);
                counterpartyComboBox.DataSource = cpList;
                counterpartyComboBox.SelectedIndex = 0;

                // Load countries for filter
                var countries = counterparties.Select(c => c.Counterparty_Country).Distinct().Where(c => !string.IsNullOrEmpty(c)).ToList();
                countryComboBox.Items.Clear();
                countryComboBox.Items.Add("Все");
                countryComboBox.Items.AddRange(countries.ToArray());
                countryComboBox.SelectedIndex = 0;

                statusLabel.Text = $"Загружено {contracts.Count()} договоров";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Ошибка загрузки данных";
            }
        }

        private void BindDataGrid(IEnumerable<Contract> contracts)
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add("Номер договора", typeof(string));
            dataTable.Columns.Add("Наименование договора", typeof(string));
            dataTable.Columns.Add("Дата договора", typeof(DateTime));
            dataTable.Columns.Add("Дата окончания договора", typeof(DateTime));
            dataTable.Columns.Add("Цена по договору", typeof(decimal));
            dataTable.Columns.Add("Название валюты", typeof(string));
            dataTable.Columns.Add("Статус договора", typeof(string));
            dataTable.Columns.Add("Наименование контрагента", typeof(string));
            dataTable.Columns.Add("УНП", typeof(string));
            dataTable.Columns.Add("Id", typeof(int));

            foreach (var contract in contracts)
            {
                dataTable.Rows.Add(
                    contract.Contract_No,
                    contract.Contract_Name,
                    contract.Contract_Begin_Date,
                    contract.Contract_End_Date,
                    contract.Contract_Price,
                    contract.Currency.Currency_Name,
                    contract.Contract_Status ? "Закрыт" : "Открыт",
                    contract.Counterparty.Counterparty_Name,
                    contract.Counterparty.Counterparty_Unp,
                    contract.Id
                );
            }

            dataGridView.DataSource = dataTable;
            dataGridView.Columns["Id"].Visible = false;
        }

        private async void SearchButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                await LoadAllContracts();
                return;
            }

            try
            {
                statusLabel.Text = "Поиск...";
                var contracts = await _unitOfWork.Contracts.SearchContractsAsync(searchTextBox.Text);
                BindDataGrid(contracts);
                statusLabel.Text = $"Найдено {contracts.Count()} договоров";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Ошибка поиска";
            }
        }

        private async void FilterButton_Click(object? sender, EventArgs e)
        {
            try
            {
                statusLabel.Text = "Фильтрация...";
                
                int? counterpartyId = null;
                if (counterpartyComboBox.SelectedItem is Counterparty selectedCounterparty)
                {
                    counterpartyId = selectedCounterparty.Id_Counterparty;
                }

                bool? status = null;
                if (statusComboBox.SelectedIndex == 1) status = false; // Открытые
                else if (statusComboBox.SelectedIndex == 2) status = true; // Закрытые

                DateTime? beginDate = beginDatePicker.Checked ? beginDatePicker.Value.Date : null;
                DateTime? endDate = endDatePicker.Checked ? endDatePicker.Value.Date : null;
                string? country = countryComboBox.SelectedIndex > 0 ? countryComboBox.SelectedItem.ToString() : null;

                var contracts = await _unitOfWork.Contracts.FilterContractsAsync(counterpartyId, status, beginDate, endDate, country);
                BindDataGrid(contracts);
                statusLabel.Text = $"Отфильтровано {contracts.Count()} договоров";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Ошибка фильтрации";
            }
        }

        private async void ClearFilterButton_Click(object? sender, EventArgs e)
        {
            counterpartyComboBox.SelectedIndex = 0;
            statusComboBox.SelectedIndex = 0;
            countryComboBox.SelectedIndex = 0;
            beginDatePicker.Checked = false;
            endDatePicker.Checked = false;
            searchTextBox.Clear();
            
            await LoadAllContracts();
        }

        private async void CloseContractButton_Click(object? sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите договор для закрытия", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dataGridView.SelectedRows[0];
            var contractId = (int)selectedRow.Cells["Id"].Value;
            var contractNo = selectedRow.Cells["Номер договора"].Value.ToString();

            if (MessageBox.Show($"Закрыть договор {contractNo}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    await _unitOfWork.Contracts.CloseContractAsync(contractId);
                    await LoadAllContracts();
                    statusLabel.Text = $"Договор {contractNo} закрыт";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка закрытия договора: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void AddContractButton_Click(object? sender, EventArgs e)
        {
            using var form = _serviceProvider.GetRequiredService<AddContractForm>();
            if (form.ShowDialog() == DialogResult.OK)
            {
                await LoadAllContracts();
            }
        }

        private async void AddCounterpartyButton_Click(object? sender, EventArgs e)
        {
            using var form = _serviceProvider.GetRequiredService<AddCounterpartyForm>();
            if (form.ShowDialog() == DialogResult.OK)
            {
                await Task.Run(LoadData); 
            }
        }

        private async void GenerateReportButton_Click(object? sender, EventArgs e)
        {
            try
            {
                statusLabel.Text = "Генерация отчета...";
                
                var unclosedContracts = await _unitOfWork.Contracts.GetUnclosedContractsAsync();
                var reportDate = DateTime.Now;

                using var saveDialog = new SaveFileDialog
                {
                    Filter = "PDF файлы (*.pdf)|*.pdf|Word файлы (*.docx)|*.docx",
                    FileName = $"Незакрытые_договоры_{reportDate:yyyyMMdd}"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    byte[] reportData;
                    if (saveDialog.FilterIndex == 1) // PDF
                    {
                        reportData = await _reportService.GeneratePdfReportAsync(unclosedContracts, reportDate);
                    }
                    else // Word
                    {
                        reportData = await _reportService.GenerateWordReportAsync(unclosedContracts, reportDate);
                    }

                    await File.WriteAllBytesAsync(saveDialog.FileName, reportData);
                    MessageBox.Show("Отчет успешно создан", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                statusLabel.Text = "Готово";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Ошибка генерации отчета";
            }
        }

        private async Task LoadAllContracts()
        {
            try
            {
                statusLabel.Text = "Загрузка всех договоров...";
                var contracts = await _unitOfWork.Contracts.GetContractsWithDetailsAsync();
                BindDataGrid(contracts);
                statusLabel.Text = $"Загружено {contracts.Count()} договоров";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Ошибка загрузки";
            }
        }
    }
}
