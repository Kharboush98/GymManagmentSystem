using GymManagmentSystem.Entities;
using GymManagmentSystem.Enums;

namespace GymManagmentSystem.ViewModels.Trainer
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        //
        public string Specialities { get; set; }
        

        public string Email { get; set; }
        public string Phone { get; set; }
        
        //
        public string Address { get; set; }

    }
}
