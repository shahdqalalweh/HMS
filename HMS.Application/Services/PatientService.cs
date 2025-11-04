
using HMS.Application.Interfaces;
using HMS.Domain.Entities;

namespace HMS.Application.Services
{
    public class PatientService
    {
        private readonly IPatientRepository _repository;

        public PatientService(IPatientRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<Patient?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task AddAsync(Patient patient)
        {
            await _repository.AddAsync(patient);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Patient patient)
        {
            await _repository.UpdateAsync(patient);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var patient = await _repository.GetByIdAsync(id);
            if (patient != null)
            {
                await _repository.DeleteAsync(patient);
                await _repository.SaveChangesAsync();
            }
        }
    }
}
