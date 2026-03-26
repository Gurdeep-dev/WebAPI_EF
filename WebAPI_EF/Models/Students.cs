using System.ComponentModel.DataAnnotations;

namespace WebAPI_EF.Models
{
    public class Students
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Class { get; set; }
        public int Rollno { get; set; }
    }
}
