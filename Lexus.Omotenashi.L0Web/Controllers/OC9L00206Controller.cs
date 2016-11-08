using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class OC9L00206Controller : BaseController<CustomerDetailsPersonModel>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00206Controller()
            : base(new CustomerDetailsPersonModel())
        {
        }

        /// <summary>
        /// テスト用ページの表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// お客様情報を読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>顧客情報</returns>
        [HttpPost]
        public object Load(string kaisyaCd, int vclCd, int cstmrCd, int rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}, rttCd{3}", kaisyaCd, vclCd, cstmrCd, rttCd));

            var person = this.Context.CustomerDetailsService.LoadCustomerDetailsPerson(kaisyaCd, vclCd, cstmrCd, rttCd);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return person;
        }

        /// <summary>
        /// お客様情報を保存します。
        /// </summary>
        /// <param name="person">お客様情報</param>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit(CustomerDetailsPersonModel person)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}, rttCd{3}", person.CdKaisya, person.CdVcl, person.CdCstmr, person.CdRtt));

                this.Context.CustomerDetailsService.CommitCustomerDetailsPerson(person);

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
