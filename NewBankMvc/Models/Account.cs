using System.ComponentModel.DataAnnotations;
namespace NewBankMvc.Models
{
    public class Account
    {
        [Required]
        public int AccNo { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public decimal Balance { get; set; }
    }
}
