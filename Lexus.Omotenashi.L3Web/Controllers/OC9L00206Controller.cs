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

namespace Lexus.Omotenashi.L3Web.Controllers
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
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>顧客情報</returns>
        [HttpPost]
        public ActionResult Load(string kaisyaCd, string tenpoCd, decimal? vclCd, decimal? cstmrCd, decimal? rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}, rttCd{3}", kaisyaCd, vclCd, cstmrCd, rttCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00206", this.Context);
            var person = l0Context.CustomerDetailsService.LoadCustomerDetailsPerson(kaisyaCd, tenpoCd, vclCd, cstmrCd, rttCd);
            if (!string.IsNullOrEmpty(person.KaoImgPath))
            {
                person.KaoImgPath = Url.Content(person.KaoImgPath);
            }
            var content = Content(JsonConvert.SerializeObject(person), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// お客様情報を保存します。
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var person = JsonConvert.DeserializeObject<CustomerDetailsPersonModel>(str);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}, rttCd{3}", person.CdKaisya, person.CdVcl, person.Holder.CdCstmr, person.CdRtt));

                this.Context.Start();
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00206", this.Context);
                l0Context.CustomerDetailsService.CommitCustomerDetailsPerson(person);
                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return string.Format("OK:{0},{1}", person.Holder.CdCstmr, person.User.CdCstmr);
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
