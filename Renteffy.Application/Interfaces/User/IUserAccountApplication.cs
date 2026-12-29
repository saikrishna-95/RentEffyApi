using Renteffy.Domain.DTOs.UserTrans.Request;
using Renteffy.Domain.DTOs.UserTrans.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Renteffy.Application.Interfaces.User
{
    public interface IUserAccountApplication
    {
        Task<DeleteAccountUserDto?> GetUserForAccountDeletionAsync(int userId);
        Task<DeleteAccountResponseDto> DeleteAccountAsync(int userId, DeleteAccountRequestDto request);
    }
}
