using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using RepoDemo.Api.Data;
namespace RepoDemo.Api.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required , StringLength(100)]
        public string Name { get; set; }
        [Range(0, 1000),]
        public decimal Price{ get; set; }
        public int Stock{ get; set; }
    }
}