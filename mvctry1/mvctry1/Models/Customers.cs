using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace mvctry1.Models
{

    [Table("Customers")]
    public class Customers
    {

        [Column("Id")]
        [Key]
       public int Id { get; set; }
        [Column("Name")]
       public String  Name { get; set; }

        [Column("Number")]
        public String Number { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("Password")]
        public string Password { get; set; }


    }
}
