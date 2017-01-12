using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class OC9L00207Controller : BaseController<CustomerDetailsCarModel>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00207Controller()
            : base(new CustomerDetailsCarModel())
        {
        }

        /// <summary>
        /// 車両情報を読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>車両情報</returns>
        [HttpPost]
        public ActionResult Load(decimal vclCd, decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. vclCd:{0}, cstmrCd:{1}", vclCd, cstmrCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00207", this.Context);
            var car = l0Context.CustomerDetailsService.LoadCustomerDetailsCar(vclCd, cstmrCd);
            var content = Content(JsonConvert.SerializeObject(car), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 車両情報を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>車両情報</returns>
        public CustomerDetailsCarModel GetModel(decimal vclCd, decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. vclCd:{0}, cstmrCd:{1}", vclCd, cstmrCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00207", this.Context);
            var car = l0Context.CustomerDetailsService.LoadCustomerDetailsCar(vclCd, cstmrCd);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return car;
        }

        /// <summary>
        /// 車両情報を保存します。
        /// </summary>
        /// <param></param>
        /// <returns>正常終了時は"OK"</returns>
        [HttpPost]
        public object Commit()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var car = JsonConvert.DeserializeObject<CustomerDetailsCarModel>(str);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}", car.CdKaisya, car.CdVcl, car.CdCstmr));

                this.Context.Start();
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00207", this.Context);
                l0Context.CustomerDetailsService.CommitCustomerDetailsCar(car);
                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK:" + car.CdVcl;
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return ex.Message;
            }
        }
    }
}
