using System.ComponentModel.DataAnnotations;

namespace Prueba_Tecnica___Agustin_Benito.Models
{
    public class Users
    {
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; }
        public string UserNameSensitive { get; set; }
        public decimal Amount { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
