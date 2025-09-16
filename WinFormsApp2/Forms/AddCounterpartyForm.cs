using WinFormsApp2.Models;
using WinFormsApp2.Repositories;
using System.ComponentModel;

namespace WinFormsApp2.Forms
{
    public partial class AddCounterpartyForm : Form
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddCounterpartyForm()
        {
            InitializeComponent();
        }

        public AddCounterpartyForm(IUnitOfWork unitOfWork) : this()
        {
            _unitOfWork = unitOfWork;
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        // UI is defined in AddCounterpartyForm.Designer.cs

        private async void SaveButton_Click(object? sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    var counterparty = new Counterparty
                    {
                        Counterparty_Name = nameTextBox.Text.Trim(),
                        Counterparty_Unp = string.IsNullOrWhiteSpace(unpTextBox.Text) ? null : unpTextBox.Text.Trim(),
                        Counterparty_Contact = string.IsNullOrWhiteSpace(contactTextBox.Text) ? null : contactTextBox.Text.Trim(),
                        Counterparty_Country = string.IsNullOrWhiteSpace(countryTextBox.Text) ? null : countryTextBox.Text.Trim()
                    };

                    await _unitOfWork.Counterparties.AddAsync(counterparty);
                    MessageBox.Show("Контрагент успешно добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения контрагента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Введите наименование контрагента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                return false;
            }

            return true;
        }
    }
}
