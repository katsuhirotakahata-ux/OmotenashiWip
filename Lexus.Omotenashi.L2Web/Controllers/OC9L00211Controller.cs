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

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class OC9L00211Controller : BaseController<CustomerDetailsCautionListModel>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00211Controller()
            : base(new CustomerDetailsCautionListModel())
        {
        }

        /// <summary>
        /// 留意事項を読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="date">対象日</param>
        /// <returns>留意事項</returns>
        public ActionResult Load(string kaisyaCd, string tenpoCd, decimal? vclCd, decimal? cstmrCd, DateTime date)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}", kaisyaCd, vclCd, cstmrCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00211", this.Context);
            var cautionList = l0Context.CustomerDetailsService.LoadCustomerDetailsCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, date);
            var content = Content(JsonConvert.SerializeObject(cautionList), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 留意事項を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="date">対象日</param>
        /// <returns>留意事項</returns>
        public CustomerDetailsCautionListModel GetModel(string kaisyaCd, string tenpoCd, decimal? vclCd, decimal? cstmrCd, DateTime date)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}", kaisyaCd, vclCd, cstmrCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00211", this.Context);
            var cautionList = l0Context.CustomerDetailsService.LoadCustomerDetailsCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, date);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return cautionList;
        }

        /// <summary>
        /// 留意事項を保存します。
        /// </summary>
        /// <param name="ecare">留意事項</param>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var cautionList = JsonConvert.DeserializeObject<CustomerDetailsCautionListModel>(str);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}", cautionList.CdKaisya, cautionList.CdVcl, cautionList.CdCstmr));

                this.Context.Start();
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00211", this.Context);
                l0Context.CustomerDetailsService.CommitCustomerDetailsCautionList(cautionList);
                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK";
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
