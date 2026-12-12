using System.ComponentModel.DataAnnotations;

namespace CampusConnect.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage= "username is required.")]
    [Display(Name = "Username")]
    public string UserName{ get; set;}="";

    [Required(ErrorMessage ="Password is required.")]
    [DataType(DataType.Password)]
    [Display(Name ="Password")]
    public string Password{ get;set; }="";

    public string? ReturnUrl{get;set; }
}