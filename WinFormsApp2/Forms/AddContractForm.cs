using WinFormsApp2.Models;
using WinFormsApp2.Repositories;
using System.ComponentModel;

namespace WinFormsApp2.Forms
{
    public partial class AddContractForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddContractForm()
        {
            InitializeComponent();
        }

        public AddContractForm(IUnitOfWork unitOfWork) : this()
        {
            _unitOfWork = unitOfWork;
            if (!IsInDesignMode())
            {
                LoadData();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        // UI is defined in AddContractForm.Designer.cs

        private async void LoadData()
        {
            try
            {
                var counterparties = await _unitOfWork.Counterparties.GetAllAsync();
                counterpartyComboBox.DataSource = counterparties;
                counterpartyComboBox.DisplayMember = "Counterparty_Name";
                counterpartyComboBox.ValueMember = "Id_Counterparty";

                var currencies = await _unitOfWork.Currencies.GetAllAsync();
                currencyComboBox.DataSource = currencies;
                currencyComboBox.DisplayMember = "Currency_Name";
                currencyComboBox.ValueMember = "Currency_Id";

                beginDatePicker.Value = DateTime.Now;
                endDatePicker.Value = DateTime.Now.AddDays(365);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void SaveButton_Click(object? sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    var contract = new Contract
                    {
                        Contract_No = contractNoTextBox.Text.Trim(),
                        Contract_Name = contractNameTextBox.Text.Trim(),
                        Id_Counterparty = (int)counterpartyComboBox.SelectedValue,
                        Currency_Id = (int)currencyComboBox.SelectedValue,
                        Contract_Begin_Date = beginDatePicker.Value.Date,
                        Contract_End_Date = endDatePicker.Value.Date,
                        Contract_Price = priceNumericUpDown.Value,
                        Contract_Status = false
                    };

                    await _unitOfWork.Contracts.AddAsync(contract);
                    MessageBox.Show("Договор успешно добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения договора: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(contractNoTextBox.Text))
            {
                MessageBox.Show("Введите номер договора", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                contractNoTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(contractNameTextBox.Text))
            {
                MessageBox.Show("Введите наименование договора", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                contractNameTextBox.Focus();
                return false;
            }

            if (counterpartyComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите контрагента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                counterpartyComboBox.Focus();
                return false;
            }

            if (currencyComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите валюту", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                currencyComboBox.Focus();
                return false;
            }

            if (beginDatePicker.Value >= endDatePicker.Value)
            {
                MessageBox.Show("Дата окончания должна быть больше даты начала", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                endDatePicker.Focus();
                return false;
            }

            if (priceNumericUpDown.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше нуля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                priceNumericUpDown.Focus();
                return false;
            }

            return true;
        }
    }
}
