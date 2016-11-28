using System;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ICustomerDetailsService
    {
        CustomerDetailsPersonModel LoadCustomerDetailsPerson(string cdKaisya, string cdTenpo, decimal? cdVcl, decimal? cdCstmr, decimal? rttCd);

        void CommitCustomerDetailsPerson(CustomerDetailsPersonModel person);

        CustomerDetailsCarModel LoadCustomerDetailsCar(decimal cdVcl, decimal cdCstmr);

        void CommitCustomerDetailsCar(CustomerDetailsCarModel car);

        CustomerDetailsECareListModel LoadCustomerDetailsECare(string cdKaisya, decimal cdVcl, decimal cdCstmr);

        void CommitCustomerDetailsECare(CustomerDetailsECareListModel ecar);

        CustomerDetailsReservationModel LoadCustomerDetailsReservation(string cdKaisya, string cdTenpo, int cdYoyaku);

        void CommitCustomerDetailsReservation(CustomerDetailsReservationModel reservation);

        CustomerDetailsTodoListModel LoadCustomerDetailsTodoList(string cdKaisya, string cdTenpo, decimal? cdTodoId);

        void CommitCustomerDetailsTodoList(CustomerDetailsTodoListModel todoList);

        CustomerDetailsCautionListModel LoadCustomerDetailsCautionList(string cdKaisya, string cdTenpo, decimal? cdVcl, decimal? cdCstmr, DateTime date);

        void CommitCustomerDetailsCautionList(CustomerDetailsCautionListModel cautionList);
    }
}
