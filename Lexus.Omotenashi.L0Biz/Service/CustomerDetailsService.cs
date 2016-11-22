using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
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

        /// <summary>
        /// ToDoリストを読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdTodoId">ToDoリストID</param>
        /// <returns></returns>
        public CustomerDetailsTodoListModel LoadCustomerDetailsTodoList(string cdKaisya, string cdTenpo, decimal? cdTodoId)
        {
            var data = new CustomerDetailsTodoListModel();

            var staffList = DbContext.CustomerDetails.GetStaffList(cdKaisya, cdTenpo);
            foreach (var staffDto in staffList)
            {
                data.StaffList.Add(new CustomerDetailsTodoStaffModel(staffDto));
            }

            if (cdTodoId.HasValue)
            {
                var todoList = DbContext.CustomerDetails.GetTodoList(cdTodoId.Value);
                foreach (var todoDto in todoList)
                {
                    data.TodoList.Add(new CustomerDetailsTodoModel(todoDto));
                }
            }

            return data;
        }

        /// <summary>
        /// ToDoリストを保存します。
        /// </summary>
        /// <param name="todoList">ToDoリスト</param>
        public void CommitCustomerDetailsTodoList(CustomerDetailsTodoListModel todoList)
        {
            if (todoList.TodoList.Count == 0)
            {
                if (todoList.CdTodoId.HasValue && todoList.CdTodoId != 0)
                {
                    this.DbContext.CustomerDetails.DeleteTodoList(todoList.CdTodoId.Value);
                }
                if (todoList.CdYoyaku.HasValue && todoList.CdYoyaku != 0)
                {
                    this.DbContext.CustomerDetails.UpdateReservationListTodoId(todoList.CdYoyaku.Value, null);
                }
                if (todoList.CdRtt.HasValue && todoList.CdRtt != 0)
                {
                    this.DbContext.CustomerDetails.UpdateRaitenTsuchiListTodoId(todoList.CdRtt.Value, null);
                }
            }
            else
            {
                if (!todoList.CdTodoId.HasValue || todoList.CdTodoId == 0)
                {
                    todoList.CdTodoId = this.DbContext.CustomerDetails.GetTodoId();
                }
                else
                {
                    foreach (string kotei in CustomerDetailsTodoProc.All)
                    {
                        int count = todoList.TodoList.Count(todo => todo.CdKotei == kotei);
                        this.DbContext.CustomerDetails.DeleteUnnecessaryTodoList(
                            todoList.CdTodoId.Value, kotei, string.Format("{0:00}", count));
                    }
                }
                foreach (string kotei in CustomerDetailsTodoProc.All)
                {
                    foreach (var item in todoList.TodoList
                        .Where(todo => todo.CdKotei == kotei)
                        .Select((todo, index) => new {Todo = todo, Rnban = index+1})) 
                    {
                        if (item.Rnban > 99)
                        {
                            throw new OverflowException(
                                string.Format("工程{0}のToDo項目数が99を超えている{1}", kotei, item.Rnban));
                        }
                        var dto = new TodoDTO();
                        dto.CdTodoid = todoList.CdTodoId.Value;
                        dto.CdKotei = item.Todo.CdKotei;
                        dto.CdRnban = string.Format("{0:00}", item.Rnban);
                        dto.MjNaiyo = item.Todo.MjNaiyo;
                        dto.MjTuti = item.Todo.MjTuti;
                        dto.CdSyain = item.Todo.CdSyain;
                        dto.CdSksisya = this.UserId;
                        dto.CdSksikino = this.ProgramId;
                        this.DbContext.CustomerDetails.UpdateTodoList(dto);
                    }
                }
                if (todoList.CdYoyaku.HasValue && todoList.CdYoyaku != 0)
                {
                    this.DbContext.CustomerDetails.UpdateReservationListTodoId(todoList.CdYoyaku.Value, todoList.CdTodoId.Value);
                }
                if (todoList.CdRtt.HasValue && todoList.CdRtt != 0)
                {
                    this.DbContext.CustomerDetails.UpdateRaitenTsuchiListTodoId(todoList.CdRtt.Value, todoList.CdTodoId.Value);
                }
            }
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
