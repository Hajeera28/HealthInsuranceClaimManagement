using HealthInsuranceAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Services
{
    public class PolicyExpiryService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PolicyExpiryService> _logger;

        public PolicyExpiryService(IServiceProvider serviceProvider, ILogger<PolicyExpiryService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await CheckExpiredPolicies();
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken); // Check daily
            }
        }

        private async Task CheckExpiredPolicies()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<InsuranceContext>();

            var expiredPolicies = await context.CustomerPolicies
                .Where(cp => cp.ExpiryDate <= DateTime.Now && cp.IsActive && !cp.IsDeleted)
                .ToListAsync();

            foreach (var policy in expiredPolicies)
            {
                policy.IsActive = false;
                _logger.LogInformation($"Policy {policy.CustomerPolicyId} expired and deactivated");
            }

            if (expiredPolicies.Any())
            {
                await context.SaveChangesAsync();
            }
        }
    }
}