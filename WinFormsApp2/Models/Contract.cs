using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Models
{
    public class Contract
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Contract_No { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Contract_Name { get; set; } = string.Empty;

        [Required]
        public DateTime Contract_Begin_Date { get; set; }

        [Required]
        public DateTime Contract_End_Date { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Contract_Price { get; set; }

        [Required]
        public int Currency_Id { get; set; }

        [Required]
        public bool Contract_Status { get; set; } = false; // false = не закрыт, true = закрыт

        [Required]
        public int Id_Counterparty { get; set; }

        // Navigation properties
        [ForeignKey("Id_Counterparty")]
        public virtual Counterparty Counterparty { get; set; } = null!;

        [ForeignKey("Currency_Id")]
        public virtual Currency Currency { get; set; } = null!;
    }

}
