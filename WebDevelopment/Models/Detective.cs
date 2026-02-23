using System.ComponentModel.DataAnnotations;
using WebDevelopment.Models;
namespace WebDevelopment.Models;

public class DetectiveModel
{
    [Required]
    public string? Name { get; set; }
    [Required]
    [EmailAddress]
    public string? Email { get; set; }
    [Required]
    public int? Code { get; set; }

}