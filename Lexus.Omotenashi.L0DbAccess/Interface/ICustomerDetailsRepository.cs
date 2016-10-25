using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ICustomerDetailsRepository
    {
        List<StaffDTO> GetStaffList(string cdKaisya, string cdTenpo);
        List<TodoDTO> GetTodoList(decimal cdTodoId);
        decimal GetTodoId();
        void DeleteTodoList(decimal cdTodoId);
        void DeleteUnnecessaryTodoList(decimal cdTdodId, string cdKotei, string cdRnban);
        void UpdateTodoList(TodoDTO todo);
        void UpdateReservationListTodoId(decimal cdYoyaku, decimal? cdTodoId);
        void UpdateRaitenTsuchiListTodoId(decimal cdRtt, decimal? cdTodoId);
    }
}
