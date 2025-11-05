using HealthInsuranceAPI.DTO;
using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Services
{
    public class HospitalService
    {
        private readonly IHospital _repository;

        public HospitalService(IHospital repository)
        {
            _repository = repository;
        }

        public async Task<Hospital> AddHospitalAsync(Hospital hospital)
        {
            return await _repository.AddHospital(hospital);
        }

        public async Task<Hospital> DeleteHospitalAsync(int id)
        {
            return await _repository.DeleteHospital(id);
        }

        public async Task<Hospital> GetHospitalByIdAsync(int id)
        {
            return await _repository.GetHospitalById(id);
        }

        public async Task<IEnumerable<Hospital>> GetAllHospitalsAsync()
        {
            return await _repository.GetAllHospitals();
        }

        public async Task<Hospital> UpdateHospitalAsync(int id, Hospital hospital)
        {
            return await _repository.UpdateHospital(id, hospital);
        }

        internal async Task UpdateHospitalAsync(int id, HospitalDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
