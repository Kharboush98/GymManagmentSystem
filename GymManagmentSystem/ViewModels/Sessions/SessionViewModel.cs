namespace GymManagmentSystem.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string TrainerName { get; set; }
        
        public string Status { get; set; }
        public TimeSpan Duration { get; set; }
        public string TimeRangeDisplay {  get; set; } = string.Empty;
        //public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
    }
}
