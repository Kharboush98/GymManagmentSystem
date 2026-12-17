using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.Sessions
{
    public class CreateSessionViewModel
    {
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Trainer")]
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a Trainer")]
        public int TrainerId { get; set; }

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Capacity")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25.")]
        public int Capacity { get; set; }

    }
}
