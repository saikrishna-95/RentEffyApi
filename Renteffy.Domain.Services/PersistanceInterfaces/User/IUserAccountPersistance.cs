using Renteffy.Domain.DTOs.UserTrans.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Renteffy.Domain.Services.PersistanceInterfaces.User
{
    public interface IUserAccountPersistance
    {
        Task<DeleteAccountUserDto?> GetUserForAccountDeletionAsync(int userId);
        Task<DeleteAccountResponseDto> DeleteAccountAsync(int userId,string username,string reason);
    }
}
