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
        string GetServiceName(decimal cdVcl, decimal cdCstmr, DateTime date);
        List<StaffDTO> GetStaffPairList(string cdKaisya, string cdTenpo);
        StaffDTO GetStaffPair(string cdKaisya, string cdSyain);

        CustomerDetailsCarDTO GetCustomerDetailsCar(decimal cdVcl, decimal cdCstmr);

        DateTime GetLastEnterTheShedDate(decimal cdVcl, decimal cdCstmr);
        List<ECareDTO> GetECareList(string cdKaisya, decimal cdVcl, decimal cdCstmr, DateTime date);

        List<MokutekiDTO> GetMokutekiList(string cdKaisya, string cdTenpo);
        Dictionary<string, string> GetNyusyukkoMaster(string cdKaisya, string cdTenpo);
        ReservationDTO GetReservation(decimal cdYoyaku);
        List<ReservationDTO> GetReservationList(decimal cdRtt);
        string GetRaitenUkestCd(decimal cdRtt);
        ReservationDTO GetRaitenMokuteki(decimal cdRtt);
        decimal GetYoyakuId();
        void CreateReservation(ReservationDTO reserve, decimal cdUserCstmr);
        void UpdateReservation(ReservationDTO reserve);
        void UpdateReservationPerson(decimal cdVcl, decimal cdCstmr, DateTime date);
        void UpdateReservationCar(decimal cdVcl, decimal cdCstmr, DateTime date);
        void UpdateReservationWorkEnd(decimal cdYoyaku, string date, string time);

        List<StaffDTO> GetStaffList(string cdKaisya, string cdTenpo);
        List<TodoDTO> GetTodoList(decimal cdTodoId);
        decimal GetTodoId();
        bool IsConnected(decimal cdYoyaku, decimal cdRtt);
        void DeleteTodoList(decimal cdTodoId);
        void DeleteUnnecessaryTodoList(decimal cdTdodId, string cdKotei, string cdRnban);
        void UpdateTodoList(TodoDTO todo);
        void UpdateReservationListTodoId(decimal cdYoyaku, decimal? cdTodoId);
        void UpdateRaitenTsuchiListTodoId(decimal cdRtt, decimal? cdTodoId);

        List<CautionDTO> GetCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr);
        string GetZyuyoMemo(string cdKaisya, decimal cdCstmr);
        string GetSmbMemo(string cdKaisya, decimal cdVcl, decimal cdCstmr, DateTime date);
        void DeleteCautionList(CautionDTO caution);
        void UpdateCautionList(CautionDTO caution);
        /// <summary>
        /// LTCフラグをONにする
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="ltcFlag">来店者メモ</param>
        /// <returns>更新件数</returns>
        int UpdateLtcFlag(decimal cdCstmr, string ltcFlag);
        /// <summary>
        /// LTCフラグ取得
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns>更新件数</returns>
        string GetLtcFlag(decimal cdCstmr, string kaisyaCd);
        /// <summary>
        /// LTCフラグ取得
        /// </summary>
        /// <param name="tutiCd">通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns>更新件数</returns>
        string GetLtcFlgByTui(string tutiCd, string kaisyaCd);
    }
}
