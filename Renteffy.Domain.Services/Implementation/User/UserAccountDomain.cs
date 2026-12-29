using Renteffy.Domain.DTOs.UserTrans.Request;
using Renteffy.Domain.DTOs.UserTrans.Response;
using Renteffy.Domain.Entities.Registration;
using Renteffy.Domain.Services.Interfaces.User;
using Renteffy.Domain.Services.PersistanceInterfaces;
using Renteffy.Domain.Services.PersistanceInterfaces.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Renteffy.Domain.Services.Implementation.User
{
    public class UserAccountDomain : IUserAccountDomain
    {
        private readonly IUserAccountPersistance _persistence;
        public UserAccountDomain(IUserAccountPersistance persistence)
        {
            _persistence = persistence;
        }

        public async Task<DeleteAccountUserDto?> GetUserForAccountDeletionAsync(int userId)
            => await _persistence.GetUserForAccountDeletionAsync(userId);

        public async Task<DeleteAccountResponseDto> DeleteAccountAsync(int userId, DeleteAccountRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
                throw new ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Password is required.");

            if (string.IsNullOrWhiteSpace(request.Reason))
                throw new ArgumentException("Deletion reason is required.");

            var user = await _persistence.GetUserForAccountDeletionAsync(userId);

            if (user == null || user.IsDeleted)
                throw new UnauthorizedAccessException("Invalid account.");

            if (!string.Equals(
                user.Username.Trim(),
                request.Username.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Invalid username.");
            }

            if (!BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid password.");
            }

            return await _persistence.DeleteAccountAsync(userId,request.Username,request.Reason.Trim());
        }           
    }
}
