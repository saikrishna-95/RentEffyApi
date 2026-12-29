using Renteffy.Application.Interfaces.User;
using Renteffy.Domain.DTOs.UserTrans.Request;
using Renteffy.Domain.DTOs.UserTrans.Response;
using Renteffy.Domain.Services.Interfaces.User;
using Renteffy.Domain.Services.PersistanceInterfaces.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Renteffy.Application.Implementation.User
{
    public class UserAccountApplication : IUserAccountApplication
    {
        private readonly IUserAccountDomain _domain;
        public UserAccountApplication(IUserAccountDomain domain)
        {
            _domain = domain;
        }

        public async Task<DeleteAccountUserDto?> GetUserForAccountDeletionAsync(int userId)
            => await _domain.GetUserForAccountDeletionAsync(userId);

        public async Task<DeleteAccountResponseDto> DeleteAccountAsync(int userId, DeleteAccountRequestDto request)
            => await _domain.DeleteAccountAsync(userId, request);
    }
}
