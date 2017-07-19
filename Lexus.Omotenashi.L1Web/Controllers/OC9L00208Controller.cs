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
    public class OC9L00208Controller : BaseController<CustomerDetailsECareListModel>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00208Controller()
            : base(new CustomerDetailsECareListModel())
        {
        }

        /// <summary>
        /// eケア情報を読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>eケア情報</returns>
        public ActionResult Load(string kaisyaCd, string tenpoCd, decimal vclCd, decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}", kaisyaCd, vclCd, cstmrCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00208", this.Context);
            var ecare = l0Context.CustomerDetailsService.LoadCustomerDetailsECare(kaisyaCd, tenpoCd, vclCd, cstmrCd);
            var content = Content(JsonConvert.SerializeObject(ecare), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// eケア情報を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>eケア情報</returns>
        public CustomerDetailsECareListModel GetModel(string kaisyaCd, string tenpoCd, decimal vclCd, decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}", kaisyaCd, vclCd, cstmrCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00208", this.Context);
            var ecare = l0Context.CustomerDetailsService.LoadCustomerDetailsECare(kaisyaCd, tenpoCd, vclCd, cstmrCd);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ecare;
        }

        /// <summary>
        /// eケア情報を保存します。
        /// </summary>
        /// <param name="ecare">eケア情報</param>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit(CustomerDetailsECareListModel ecare)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}", ecare.CdKaisya, ecare.CdVcl, ecare.CdCstmr));

                L0ServiceContext l0Context = new L0ServiceContext("OC9L00208", this.Context);
                l0Context.CustomerDetailsService.CommitCustomerDetailsECare(ecare);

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
