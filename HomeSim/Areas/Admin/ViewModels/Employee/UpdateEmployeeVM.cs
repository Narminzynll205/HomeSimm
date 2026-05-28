using System.ComponentModel.DataAnnotations;

namespace HomeSim.Areas.Admin.ViewModels.Employee
{
    public class UpdateEmployeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Surname must be between 1 and 100 characters")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Position is required")]
        public int PositionId { get; set; }

        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "ImageFile is required")]
        public IFormFile? ImageFile { get; set; }
    }
}
