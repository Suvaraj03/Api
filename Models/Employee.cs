using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class Employee
    {
        [Key]
        public Guid id {get;set;}
        public string name {get;set;}
        public string email {get;set;}
    }
}
