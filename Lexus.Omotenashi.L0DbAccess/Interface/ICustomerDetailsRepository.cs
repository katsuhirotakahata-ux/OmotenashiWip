using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ICustomerDetailsRepository
    {
        TVWL010TDTO GetCustomer(decimal cdCstmr);
        FamilyBirthdayDTO GetCustomerBirthday(string cdKaisya, string cdOkyaku);
        List<FamilyBirthdayDTO> GetCustomerFamilyBirthday(string cdKaisya, string cdOkyaku, bool includeCustomer);
        decimal GetUserCstmrCd(decimal cdVcl, decimal cdCstmr);
        string GetHanbaiTenpoName(decimal cdVcl, decimal cdCstmr);
        List<StaffDTO> GetStaffPairList(string cdKaisya, string cdTenpo);

        List<StaffDTO> GetStaffList(string cdKaisya, string cdTenpo);
        List<ECareDTO> GetECareList(string cdKaisya, decimal cdVcl, decimal cdCstmr, string date);
        List<TodoDTO> GetTodoList(decimal cdTodoId);
        decimal GetTodoId();
        void DeleteTodoList(decimal cdTodoId);
        void DeleteUnnecessaryTodoList(decimal cdTdodId, string cdKotei, string cdRnban);
        void UpdateTodoList(TodoDTO todo);
        void UpdateReservationListTodoId(decimal cdYoyaku, decimal? cdTodoId);
        void UpdateRaitenTsuchiListTodoId(decimal cdRtt, decimal? cdTodoId);

        CustomerDetailsCarDTO GetCustomerDetailsCar(decimal cdVcl, decimal cdCstmr);
        void UpdateCustomerDetailsCar(CustomerDetailsCarDTO car);

        List<CautionDTO> GetCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr);
        string GetZyuyoMemo(string cdKaisya, decimal cdCstmr);
        string GetSmbMemo(string cdKaisya, decimal cdVcl, decimal cdCstmr, DateTime date);
        void DeleteCautionList(CautionDTO caution);
        void UpdateCautionList(CautionDTO caution);
    }
}
