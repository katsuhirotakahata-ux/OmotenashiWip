using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class CustomerDetailsService : BaseService<L0ServiceContext, L0DbAccessContext>, ICustomerDetailsService
    {
        public CustomerDetailsService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        public CustomerDetailsPersonModel LoadCustomerDetailsPerson(string cdKaisya, int cdVcl, int cdCstmr, int rttCd)
        {
            var data = new CustomerDetailsPersonModel();
            return data;
        }

        public void CommitCustomerDetailsPerson(CustomerDetailsPersonModel person)
        {
        }

        public CustomerDetailsCarModel LoadCustomerDetailsCar(string cdKaisya, int cdVcl, int cdCstmr)
        {
            var data = new CustomerDetailsCarModel();
            return data;
        }

        public void CommitCustomerDetailsCar(CustomerDetailsCarModel car)
        {
        }

        public CustomerDetailsECareListModel LoadCustomerDetailsECare(string cdKaisya, int cdVcl, int cdCstmr)
        {
            var data = new CustomerDetailsECareListModel();
            return data;
        }

        public void CommitCustomerDetailsECare(CustomerDetailsECareListModel ecar)
        {
        }

        public CustomerDetailsReservationModel LoadCustomerDetailsReservation(string cdKaisya, string cdTenpo, int cdYoyaku)
        {
            var data = new CustomerDetailsReservationModel();
            return data;
        }

        public void CommitCustomerDetailsReservation(CustomerDetailsReservationModel reservation)
        {
        }

        public CustomerDetailsTodoListModel LoadCustomerDetailsTodoList(string cdKaisya, int cdTodoId)
        {
            var data = new CustomerDetailsTodoListModel();
            return data;
        }

        public void CommitCustomerDetailsTodoList(CustomerDetailsTodoListModel todoList)
        {
        }

        public CustomerDetailsCautionListModel LoadCustomerDetailsCautionList(string cdKaisya, string cdTenpo, int cdVcl, int cdCstmr)
        {
            var data = new CustomerDetailsCautionListModel();
            return data;
        }

        public void CommitCustomerDetailsCautionList(CustomerDetailsCautionListModel cautionList)
        {
        }
    }
}
