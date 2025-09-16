using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2.Models
{
    public class Currency
    {
        [Key]
        public int Currency_Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Currency_Name { get; set; } = string.Empty;

        public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }

}
