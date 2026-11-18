using Dapper;
using Renteffy.Domain.DTOs.UserTrans.Response;
using Renteffy.Domain.Services.PersistanceInterfaces.Payments;
using Renteffy.Domain.Services.PersistanceInterfaces.User;
using Renteffy.Shared.Database.DbConnection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Renteffy.Persistence.Implementation.User
{
    public class UserAccountPersistance : IUserAccountPersistance
    {
        private readonly IDbConnectionFactory _dbFactory;
        public UserAccountPersistance(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }
        public async Task<DeleteAccountUserDto?> GetUserForAccountDeletionAsync(int userId)
        {
            using var con = _dbFactory.CreateConnection();
            const string sql = @" SELECT UserId,
                                         Username,
                                         PasswordHash,
                                         IsDeleted
                                    FROM dbo.Users
                                   WHERE UserId = @UserId;";

            return await con.QuerySingleOrDefaultAsync<DeleteAccountUserDto>(sql,new { UserId = userId });
        }

        public async Task<DeleteAccountResponseDto> DeleteAccountAsync(int userId,string username,string reason)
        {
            using var con = _dbFactory.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@UserId", userId);
            parameters.Add("@Username", username);
            parameters.Add("@DeletionReason", reason);

            return await con.QuerySingleAsync<DeleteAccountResponseDto>("dbo.sp_DeleteUserAccount",parameters,commandType: CommandType.StoredProcedure);
        }
    }
}
