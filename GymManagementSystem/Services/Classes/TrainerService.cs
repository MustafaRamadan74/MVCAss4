using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken cancellationToken = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return null;

            var trainer = await _trainerRepository.GetByIdAsync(id, cancellationToken);
            return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken cancellationToken = default)
        {
            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email, cancellationToken);
            if (emailExists)
                return (false, "A trainer with this email already exists.");

            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, cancellationToken);
            if (phoneExists)
                return (false, "A trainer with this phone number already exists.");

            var trainer = _mapper.Map<Trainer>(model);
            var rows = await _trainerRepository.AddAsync(trainer, cancellationToken);

            return rows > 0
                ? (true, null)
                : (false, "Failed to create trainer. Please try again.");
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerForUpdateAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return null;

            var trainer = await _trainerRepository.GetByIdAsync(id, cancellationToken);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, cancellationToken);
            if (trainer is null)
                return (false, "Trainer not found.");

            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, cancellationToken);
            if (emailExists)
                return (false, "Another trainer already uses this email.");

            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, cancellationToken);
            if (phoneExists)
                return (false, "Another trainer already uses this phone number.");

            // Map onto the existing tracked entity to preserve Id, Name, DateOfBirth, Gender, HireDate, CreatedAt
            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;

            var rows = await _trainerRepository.UpdateAsync(cancellationToken);
            return rows > 0
                ? (true, null)
                : (false, "Failed to update trainer.");
        }

        public async Task<(bool Success, string Message)> DeleteTrainerAsync(int id, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, cancellationToken);
            if (trainer is null)
                return (false, "Trainer not found.");

            var hasFutureSessions = await _trainerRepository.HasFutureSessionsAsync(id, cancellationToken);
            if (hasFutureSessions)
                return (false, "Cannot delete this trainer because they have upcoming scheduled sessions.");

            var rows = await _trainerRepository.DeleteAsync(trainer, cancellationToken);
            return rows > 0
                ? (true, $"Trainer '{trainer.Name}' deleted successfully.")
                : (false, "Failed to delete trainer.");
        }
    }
}
