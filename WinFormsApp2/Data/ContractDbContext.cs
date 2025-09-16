using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp2.Models;
using Microsoft.EntityFrameworkCore;


namespace WinFormsApp2.Data
{
    public class ContractDbContext : DbContext
    {
        public ContractDbContext(DbContextOptions<ContractDbContext> options) : base(options)
        {
        }

        public DbSet<Counterparty> Counterparties { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Contract> Contracts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Counterparty)
                .WithMany(cp => cp.Contracts)
                .HasForeignKey(c => c.Id_Counterparty)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Currency)
                .WithMany(cu => cu.Contracts)
                .HasForeignKey(c => c.Currency_Id)
                .OnDelete(DeleteBehavior.Restrict);

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Currencies
            modelBuilder.Entity<Currency>().HasData(
                new Currency { Currency_Id = 1, Currency_Name = "USD" },
                new Currency { Currency_Id = 2, Currency_Name = "EUR" },
                new Currency { Currency_Id = 3, Currency_Name = "BYN" },
                new Currency { Currency_Id = 4, Currency_Name = "RUB" }
            );

            // Seed Counterparties
            modelBuilder.Entity<Counterparty>().HasData(
                new Counterparty { Id_Counterparty = 1, Counterparty_Name = "ООО Альфа", Counterparty_Unp = "123456789", Counterparty_Contact = "тел: +375 29 123-45-67", Counterparty_Country = "Беларусь" },
                new Counterparty { Id_Counterparty = 2, Counterparty_Name = "ИП Бета", Counterparty_Unp = "987654321", Counterparty_Contact = "email: beta@example.com", Counterparty_Country = "Россия" },
                new Counterparty { Id_Counterparty = 3, Counterparty_Name = "ЗАО Гамма", Counterparty_Unp = "456789123", Counterparty_Contact = "тел: +7 495 123-45-67", Counterparty_Country = "Россия" },
                new Counterparty { Id_Counterparty = 4, Counterparty_Name = "ООО Дельта", Counterparty_Unp = "789123456", Counterparty_Contact = "тел: +375 17 234-56-78", Counterparty_Country = "Беларусь" },
                new Counterparty { Id_Counterparty = 5, Counterparty_Name = "ИП Эпсилон", Counterparty_Unp = "321654987", Counterparty_Contact = "email: epsilon@example.com", Counterparty_Country = "Украина" },
                new Counterparty { Id_Counterparty = 6, Counterparty_Name = "ООО Зета", Counterparty_Unp = "654987321", Counterparty_Contact = "тел: +380 44 345-67-89", Counterparty_Country = "Украина" },
                new Counterparty { Id_Counterparty = 7, Counterparty_Name = "ЗАО Эта", Counterparty_Unp = "147258369", Counterparty_Contact = "тел: +375 25 456-78-90", Counterparty_Country = "Беларусь" },
                new Counterparty { Id_Counterparty = 8, Counterparty_Name = "ООО Тета", Counterparty_Unp = "369258147", Counterparty_Contact = "email: theta@example.com", Counterparty_Country = "Польша" },
                new Counterparty { Id_Counterparty = 9, Counterparty_Name = "ИП Йота", Counterparty_Unp = "258147369", Counterparty_Contact = "тел: +48 22 567-89-01", Counterparty_Country = "Польша" },
                new Counterparty { Id_Counterparty = 10, Counterparty_Name = "ООО Каппа", Counterparty_Unp = "741852963", Counterparty_Contact = "тел: +375 33 678-90-12", Counterparty_Country = "Беларусь" }
            );

            // Seed Contracts
            var random = new Random(42); 
            var contracts = new List<Contract>();
            var contractNumbers = new HashSet<string>();

            for (int i = 1; i <= 20; i++)
            {
                string contractNo;
                do
                {
                    contractNo = $"ДОГ-{i:D3}-{DateTime.Now.Year}";
                } while (contractNumbers.Contains(contractNo));
                contractNumbers.Add(contractNo);

                var beginDate = DateTime.Now.AddDays(-random.Next(365, 1095)); 
                var endDate = beginDate.AddDays(random.Next(30, 730)); 
                var isClosed = random.NextDouble() < 0.3; 

                contracts.Add(new Contract
                {
                    Id = i,
                    Contract_No = contractNo,
                    Contract_Name = $"Договор поставки товаров №{i}",
                    Contract_Begin_Date = beginDate,
                    Contract_End_Date = endDate,
                    Contract_Price = (decimal)(random.NextDouble() * 100000 + 10000), 
                    Currency_Id = random.Next(1, 5),
                    Contract_Status = isClosed,
                    Id_Counterparty = random.Next(1, 11)
                });
            }

            modelBuilder.Entity<Contract>().HasData(contracts.ToArray());
        }
    }

}
