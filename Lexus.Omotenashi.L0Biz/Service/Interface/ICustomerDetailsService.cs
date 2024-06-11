using System;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ICustomerDetailsService
    {
        CustomerDetailsPersonModel LoadCustomerDetailsPerson(string cdKaisya, string cdTenpo, decimal? cdVcl, decimal? cdCstmr, decimal? rttCd, DateTime? date = null);

        CustomerDetailsPersonModel LoadCustomerDetailsPersonOtherTab(string cdKaisya, string cdTenpo, decimal? cdVcl, decimal? cdCstmr);

        void CommitCustomerDetailsPerson(CustomerDetailsPersonModel person);

        CustomerDetailsCarModel LoadCustomerDetailsCar(decimal cdVcl, decimal cdCstmr);

        void CommitCustomerDetailsCar(CustomerDetailsCarModel car);

        CustomerDetailsECareListModel LoadCustomerDetailsECare(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr);

        void CommitCustomerDetailsECare(CustomerDetailsECareListModel ecar);

        CustomerDetailsReservationListModel LoadCustomerDetailsReservation(string cdKaisya, string cdTenpo, decimal? cdYoyaku, decimal? cdRtt);

        void CommitCustomerDetailsReservation(CustomerDetailsReservationListModel reservation);

        string ReserveCarWash(string kaisyaCd, string tenpoCd, decimal yoyakuId, decimal vclCd, string yoyakuDate, string yoyakuTime);

        void CancelCarWash(string kaisyaCd, string tenpoCd, decimal yoyakuId, decimal vclCd);

        CustomerDetailsTodoListModel LoadCustomerDetailsTodoList(string cdKaisya, string cdTenpo, decimal? cdTodoId);

        void CommitCustomerDetailsTodoList(CustomerDetailsTodoListModel todoList);

        CustomerDetailsCautionListModel LoadCustomerDetailsCautionList(string cdKaisya, string cdTenpo, decimal? cdVcl, decimal? cdCstmr, DateTime date);

        void CommitCustomerDetailsCautionList(CustomerDetailsCautionListModel cautionList);

        int UpdateLtcFlag(decimal cdCstmr, string ltcFlag);
    }
}
