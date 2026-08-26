using Dapper;
using ExpenseApplication.Models;
using ExpenseApplication.Service;
using System.Data;

namespace ExpenseApplication.Repository
{
    public class ErrorRepository : IErrorRepository
    {
        private readonly IDapper _dapper;
        public ErrorRepository(IDapper dapper)
        {
            _dapper = dapper;
        }

        /// <summary>
        /// Used to log errors
        /// </summary>
        /// <param name="description"></param>
        /// <returns></returns>
        public async Task<ErrorViewModel> insertError(string description)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("Description", description, DbType.String);
            var result = await Task.FromResult(_dapper.Insert<ErrorViewModel>("[dbo].[InsertError]"
            , dynamicParameters,
            commandType: CommandType.StoredProcedure));
            return result;
        }

    }
}
