using Dapper;
using ExpenseApplication.Models;
using ExpenseApplication.Service;
using System.Data;

namespace ExpenseApplication.Repository
{
    public class SharedRepository : ISharedRepository
    {
        private readonly IDapper _dapper;

        public SharedRepository(IDapper dapper)
        {
            _dapper = dapper;
        }

        /// <summary>
        /// Used to insert data for history
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<HistoryViewModel> insertHistoryData(HistoryViewModel model)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("EmployeeId",model.EmployeeId,DbType.Int32);
            dynamicParameters.Add("ExpenseId", model.ExpenseId, DbType.Int32);
            dynamicParameters.Add("HistoryDescription", model.HistoryDescription, DbType.String);

            HistoryViewModel result = await Task.FromResult(_dapper.Insert<HistoryViewModel>("[dbo].[InsertHistory]"
          , dynamicParameters, commandType: CommandType.StoredProcedure));

            return result;
        }
    }
}
