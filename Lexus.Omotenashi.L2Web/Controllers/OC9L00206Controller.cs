using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L2Web.Controllers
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
        /// <param name="date">対象日</param>
        /// <returns>顧客情報</returns>
        [HttpPost]
        public ActionResult Load(string kaisyaCd, string tenpoCd, decimal? vclCd, decimal? cstmrCd, decimal? rttCd, DateTime? date = null)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}, rttCd{3}", kaisyaCd, vclCd, cstmrCd, rttCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00206", this.Context);
            var person = l0Context.CustomerDetailsService.LoadCustomerDetailsPerson(kaisyaCd, tenpoCd, vclCd, cstmrCd, rttCd, date);
            if (!string.IsNullOrEmpty(person.KaoImgPath))
            {
                person.KaoImgPath = Url.Content(person.KaoImgPath);
            }
            var content = Content(JsonConvert.SerializeObject(person), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// お客様情報を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="url"></param>
        /// <param name="date">対象日</param>
        /// <returns>顧客情報</returns>
        public CustomerDetailsPersonModel GetModel(string kaisyaCd, string tenpoCd, decimal? vclCd, decimal? cstmrCd, decimal? rttCd, UrlHelper url, DateTime? date = null)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}, rttCd{3}", kaisyaCd, vclCd, cstmrCd, rttCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00206", this.Context);
            var person = l0Context.CustomerDetailsService.LoadCustomerDetailsPerson(kaisyaCd, tenpoCd, vclCd, cstmrCd, rttCd, date);
            if (!string.IsNullOrEmpty(person.KaoImgPath))
            {
                person.KaoImgPath = url.Content(person.KaoImgPath);
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return person;
        }

        /// <summary>
        /// お客様情報の他タブ情報を読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>顧客情報</returns>
        [HttpPost]
        public ActionResult LoadOtherTab(string kaisyaCd, string tenpoCd, decimal? vclCd, decimal? cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}", kaisyaCd, vclCd, cstmrCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00206", this.Context);
            var person = l0Context.CustomerDetailsService.LoadCustomerDetailsPersonOtherTab(kaisyaCd, tenpoCd, vclCd, cstmrCd);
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
        private OC9L00206Controller _OC9L00206;

        private OC9L00206Controller OC9L00206
        {
            get { return _OC9L00206 ?? (_OC9L00206 = new OC9L00206Controller()); }
        }

        private OC9L00207Controller _OC9L00207;

        private OC9L00207Controller OC9L00207
        {
            get { return _OC9L00207 ?? (_OC9L00207 = new OC9L00207Controller()); }
        }

        private OC9L00208Controller _OC9L00208;

        private OC9L00208Controller OC9L00208
        {
            get { return _OC9L00208 ?? (_OC9L00208 = new OC9L00208Controller()); }
        }

        private OC9L00209Controller _OC9L00209;

        private OC9L00209Controller OC9L00209
        {
            get { return _OC9L00209 ?? (_OC9L00209 = new OC9L00209Controller()); }
        }

        private OC9L00210Controller _OC9L00210;

        private OC9L00210Controller OC9L00210
        {
            get { return _OC9L00210 ?? (_OC9L00210 = new OC9L00210Controller()); }
        }

        private OC9L00211Controller _OC9L00211;

        private OC9L00211Controller OC9L00211
        {
            get { return _OC9L00211 ?? (_OC9L00211 = new OC9L00211Controller()); }
        }

        /// <summary>
        /// 全部品のデータを一括で読み込みます。（テスト用ページ）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="todoId"></param>
        /// <param name="rttCd"></param>
        /// <param name="yoyakuId"></param>
        /// <param name="yoyakuDate"></param>
        /// <returns></returns>
        public ActionResult LoadAll(string kaisyaCd, string tenpoCd, decimal vclCd, decimal cstmrCd, decimal todoId, decimal rttCd, decimal yoyakuId, DateTime yoyakuDate)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, vclCd:{2}, cstmrCd:{3}, todoId:{4}, rttCd:{5}, yoyakuId:{6}, yoyakuDate:{7}",
                kaisyaCd, tenpoCd, vclCd, cstmrCd, todoId, rttCd, yoyakuId, yoyakuDate));

            var model = new DetailPartsModel();

            // 部品毎のデータを並行に取得
            Parallel.Invoke(
                () => { model.OC9L00206 = OC9L00206.GetModel(kaisyaCd, tenpoCd, vclCd, cstmrCd, rttCd, Url); },
                () => { model.OC9L00207 = OC9L00207.GetModel(vclCd, cstmrCd); },
                () => { model.OC9L00208 = OC9L00208.GetModel(kaisyaCd, tenpoCd, vclCd, cstmrCd); },
                () => { model.OC9L00209 = OC9L00209.GetModel(kaisyaCd, tenpoCd, yoyakuId, rttCd); },
                () => { model.OC9L00210 = OC9L00210.GetModel(kaisyaCd, tenpoCd, todoId); },
                () => { model.OC9L00211 = OC9L00211.GetModel(kaisyaCd, tenpoCd, vclCd, cstmrCd, yoyakuDate); }
            );

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }
    }
}
