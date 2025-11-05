using HealthInsuranceAPI.Interface;
using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Services
{
    public class ClaimService
    {
        private readonly IClaim _repository;

        public ClaimService(IClaim repository)
        {
            _repository = repository;
        }

        public async Task<Claim> AddClaimAsync(Claim claim)
        {
            return await _repository.AddClaim(claim);
        }

        public async Task<Claim> DeleteClaimAsync(int id)
        {
            return await _repository.DeleteClaim(id);
        }

        public async Task<Claim> GetClaimByIdAsync(int id)
        {
            return await _repository.GetClaimById(id);
        }

        public async Task<IEnumerable<Claim>> GetAllClaimsAsync()
        {
            return await _repository.GetAllClaims();
        }

        public async Task<Claim> UpdateClaimAsync(int id, Claim claim)
        {
            return await _repository.UpdateClaim(id, claim);
        }
        public async Task<Hospital> GetHospitalByNameAsync(string hospitalName)
        {
            return await _repository.GetHospitalByNameAsync(hospitalName);
        }

        public async Task<CustomerPolicy?> GetCustomerPolicyWithClaims(int customerPolicyId)
        {
            return await _repository.GetCustomerPolicyWithClaims(customerPolicyId);
        }

        public async Task<IEnumerable<Claim>> GetClaimsForCustomerPolicy(int customerPolicyId)
        {
            return await _repository.GetClaimsForCustomerPolicy(customerPolicyId);
        }

        public async Task<IEnumerable<Claim>> GetClaimsByHospitalAsync(int hospitalId)
        {
            return await _repository.GetClaimsByHospital(hospitalId);
        }

        public async Task<Claim> AddClaimWithHospitalAsync(Claim claim, int hospitalId)
        {
            return await _repository.AddClaimWithHospital(claim, hospitalId);
        }

        public async Task<IEnumerable<Claim>> GetClaimsByOfficerAsync(int claimOfficerId)
        {
            return await _repository.GetClaimsByOfficer(claimOfficerId);
        }


    }
}
