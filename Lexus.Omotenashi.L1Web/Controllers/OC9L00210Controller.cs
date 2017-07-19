using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L1Web.Controllers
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
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="todoId">ToDoリストID</param>
        /// <returns>ToDoリスト</returns>
        [HttpPost]
        public ActionResult Load(string kaisyaCd, string cdTenpo, decimal? todoId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd{1}, todoId:{2}", kaisyaCd, cdTenpo, todoId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00210", this.Context);
            var todoList = l0Context.CustomerDetailsService.LoadCustomerDetailsTodoList(kaisyaCd, cdTenpo, todoId);
            var content = Content(JsonConvert.SerializeObject(todoList), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// ToDoリストを取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="todoId">ToDoリストID</param>
        /// <returns>ToDoリスト</returns>
        [HttpPost]
        public CustomerDetailsTodoListModel GetModel(string kaisyaCd, string cdTenpo, decimal? todoId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd{1}, todoId:{2}", kaisyaCd, cdTenpo, todoId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00210", this.Context);
            var todoList = l0Context.CustomerDetailsService.LoadCustomerDetailsTodoList(kaisyaCd, cdTenpo, todoId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return todoList;
        }

        /// <summary>
        /// ToDoリストを保存します。
        /// </summary>
        /// <param name="ecare">ToDoリスト</param>
        /// <returns>正常終了時は"OK"</returns>
        [HttpPost]
        public object Commit()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var todoList = JsonConvert.DeserializeObject<CustomerDetailsTodoListModel>(str);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, todoId:{1}", todoList.CdKaisya, todoList.CdTodoId));

                this.Context.Start();
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00210", this.Context);
                l0Context.CustomerDetailsService.CommitCustomerDetailsTodoList(todoList);
                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return string.Format("OK:{0}", todoList.CdTodoId);
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                return ex.Message;
            }
        }
    }
}
