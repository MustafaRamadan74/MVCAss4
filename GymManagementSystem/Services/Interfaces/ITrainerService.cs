using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken cancellationToken = default);
        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken cancellationToken = default);
        Task<(bool Success, string? ErrorMessage)> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken cancellationToken = default);
        Task<UpdateTrainerViewModel?> GetTrainerForUpdateAsync(int id, CancellationToken cancellationToken = default);
        Task<(bool Success, string? ErrorMessage)> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken cancellationToken = default);
        Task<(bool Success, string Message)> DeleteTrainerAsync(int id, CancellationToken cancellationToken = default);
    }
}
