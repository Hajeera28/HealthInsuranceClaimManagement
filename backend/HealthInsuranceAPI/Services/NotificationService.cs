using HealthInsuranceAPI.Data;
using HealthInsuranceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthInsuranceAPI.Services
{
    public class NotificationService
    {
        private readonly InsuranceContext _context;

        public NotificationService(InsuranceContext context)
        {
            _context = context;
        }

        public async Task CreateClaimStatusNotification(int claimId, string status)
        {
            var claim = await _context.Claims
                .Include(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Customer)
                .FirstOrDefaultAsync(c => c.ClaimId == claimId);

            if (claim?.CustomerPolicy?.Customer != null)
            {
                var notification = new Notification
                {
                    Title = $"Claim Status Update",
                    Message = $"Your claim #{claimId} status has been updated to: {status}",
                    CustomerId = claim.CustomerPolicy.Customer.CustomerId,
                    ClaimId = claimId
                };

                await _context.Notifications.AddAsync(notification);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Notification>> GetCustomerNotifications(int customerId)
        {
            return await _context.Notifications
                .Where(n => n.CustomerId == customerId)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        public async Task MarkAsRead(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}