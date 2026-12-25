namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string Gender { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string HireDate { get; set; } = string.Empty;
    }
}
