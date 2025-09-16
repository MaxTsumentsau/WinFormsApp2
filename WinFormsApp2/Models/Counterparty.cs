using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Models
{
    public class Counterparty
    {
        [Key]
        public int Id_Counterparty { get; set; }

        [Required]
        [StringLength(200)]
        public string Counterparty_Name { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Counterparty_Unp { get; set; }

        [StringLength(500)]
        public string? Counterparty_Contact { get; set; }

        [StringLength(100)]
        public string? Counterparty_Country { get; set; }

        public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
