using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class OC9L00210Controller : BaseController<CustomerDetailsTodoListModel>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00210Controller()
            : base(new CustomerDetailsTodoListModel())
        {
        }

        /// <summary>
        /// ToDoリストを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="todoId">ToDoリストID</param>
        /// <returns>ToDoリスト</returns>
        public object Load(string kaisyaCd, int todoId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, todoId:{1}", kaisyaCd, todoId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00210", this.Context);
            var todoList = l0Context.CustomerDetailsService.LoadCustomerDetailsTodoList(kaisyaCd, todoId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return todoList;
        }

        /// <summary>
        /// ToDoリストを保存します。
        /// </summary>
        /// <param name="ecare">ToDoリスト</param>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit(CustomerDetailsTodoListModel todoList)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, todoId:{1}", todoList.CdKaisya, todoList.CdTodoId));

                L0ServiceContext l0Context = new L0ServiceContext("OC9L00210", this.Context);
                l0Context.CustomerDetailsService.CommitCustomerDetailsTodoList(todoList);

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK";
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return ex.Message;
            }
        }
    }
}
