using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.Memberships
{
    public class CreateMembershipViewModel
    {
        [Display(Name = "Member")]
        [Range(1 , int.MaxValue , ErrorMessage = "Please choose a Member")]
        public int MemberId { get; set; }

        [Display(Name = "Plan")]
        [Range(1 , int.MaxValue , ErrorMessage = "Please choose a Plan")]
        public int PlanId { get; set; }
        
        
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
    }
}
