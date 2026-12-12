using System.ComponentModel.DataAnnotations;
namespace CampusConnect.ViewModels;
public class RegisterViewModel
{
    [Required(ErrorMessage="username is required.")]
    [StringLength (50,MinimumLength=3,ErrorMessage="username must be 3–50 characters")]
    [Display(Name="Username")]

    public string UserName
    {get;set; }="";

    [Required(ErrorMessage="password is required")]

    [StringLength(100,MinimumLength=6,ErrorMessage="Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    [Display(Name="Password")]


    public string Password{get;set;}="";
    [Required(ErrorMessage="confirm password is required")]
    [DataType(DataType.Password)]

    [Compare("Password",ErrorMessage="Passwords do not match")]
    [Display(Name="Confirm Password")]  public string ConfirmPassword{get;set;}="";


   [Required(ErrorMessage="Full name is required.")]
   [StringLength(100)]
   [Display(Name="Full Name")]
    public string FullName{get;set;}= "";


   [Required(ErrorMessage="University email is required")]
   [EmailAddress(ErrorMessage="Enter a valid email address")]
   [StringLength(100)]
    [Display(Name="University Email")]
     public string UniversityEmail{get;set;}="";


    [Required(ErrorMessage="Department is required.")]
    [RegularExpression("^(SE|CS|EE|BBA)$",ErrorMessage="Department must be SE, CS, EE, or BBA")]
    public string Department{ get; set; }="";


    [Required] 
    [Range(1, 8,ErrorMessage="Semester must be between 1 and 8")]  
     public int Semester{get;set;}


    [Required]
    [Range(typeof(decimal),"0.0", "4.0", ErrorMessage= "cgpa must be between 0.0 and 4.0")]
    [Display(Name="CGPA")]
    public decimal Cgpa{get;set;}


    [StringLength(500)]
    [Display(Name="Skills:")]
    public string? Skills{get;set;}
}