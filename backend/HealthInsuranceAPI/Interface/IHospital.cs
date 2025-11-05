using HealthInsuranceAPI.Models;

namespace HealthInsuranceAPI.Interface
{
    public interface IHospital
    {
        Task<IEnumerable<Hospital>> GetAllHospitals();
        Task<Hospital> GetHospitalById(int id);
        Task<Hospital> AddHospital(Hospital hospital);
        Task<Hospital> UpdateHospital(int id, Hospital hospital);
        Task<Hospital> DeleteHospital(int id);
    }
}
