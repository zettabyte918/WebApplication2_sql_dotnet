using System.ComponentModel.DataAnnotations;

namespace WebApplication2_sql.ViewModels
{
    public class CreateRoleViewModel
    {
        [Required]
        [Display(Name = "Role")]
        public string RoleName { get; set; }
    }

}
