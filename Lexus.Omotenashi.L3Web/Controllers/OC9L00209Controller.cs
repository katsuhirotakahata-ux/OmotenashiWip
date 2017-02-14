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
    public class OC9L00209Controller : BaseController<CustomerDetailsReservationModel>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00209Controller()
            : base(new CustomerDetailsReservationModel())
        {
        }

        /// <summary>
        /// 予約情報を読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報</returns>
        public ActionResult Load(string kaisyaCd, string tenpoCd, decimal? yoyakuId, decimal? rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, yoyakuId:{2}, rttCd:{3}", kaisyaCd, tenpoCd, yoyakuId, rttCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00209", this.Context);
            var reservation = l0Context.CustomerDetailsService.LoadCustomerDetailsReservation(kaisyaCd, tenpoCd, yoyakuId, rttCd);
            var content = Content(JsonConvert.SerializeObject(reservation), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 予約情報を読み込みます。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>予約情報</returns>
        public CustomerDetailsReservationListModel GetModel(string kaisyaCd, string tenpoCd, decimal? yoyakuId, decimal? rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, yoyakuId:{2}, rttCd:{3}", kaisyaCd, tenpoCd, yoyakuId, rttCd));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00209", this.Context);
            var reservation = l0Context.CustomerDetailsService.LoadCustomerDetailsReservation(kaisyaCd, tenpoCd, yoyakuId, rttCd);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return reservation;
        }

        /// <summary>
        /// 予約情報を保存します。
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var reservation = JsonConvert.DeserializeObject<CustomerDetailsReservationListModel>(str);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, yoyakuId:{2}", reservation.CdKaisya, reservation.CdTenpo, reservation.CdYoyaku));

                this.Context.Start();
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00209", this.Context);
                l0Context.CustomerDetailsService.CommitCustomerDetailsReservation(reservation);
                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                if (reservation.ReserveList.Count == 1)
                {
                    return string.Format("OK:{0}", reservation.ReserveList[0].CdYoyaku);
                }
                else
                {
                    return "OK";
                }
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// 洗車枠を予約します。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="yoyakuId"></param>
        /// <param name="vclCd"></param>
        /// <param name="yoyakuDate"></param>
        /// <param name="yoyakuTime"></param>
        /// <returns></returns>
        public object ReserveCarWash(string kaisyaCd, string tenpoCd, decimal yoyakuId, decimal vclCd, string yoyakuDate, string yoyakuTime)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, yoyakuId:{2}", kaisyaCd, tenpoCd, yoyakuId));

                this.Context.Start();
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00209", this.Context);
                string endTime = l0Context.CustomerDetailsService.ReserveCarWash(kaisyaCd, tenpoCd, yoyakuId, vclCd, yoyakuDate, yoyakuTime);
                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK:" + endTime;
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// 洗車予約をキャンセルします。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="yoyakuId"></param>
        /// <param name="vclCd"></param>
        /// <returns></returns>
        public object CancelCarWash(string kaisyaCd, string tenpoCd, decimal yoyakuId, decimal vclCd)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, yoyakuId:{2}", kaisyaCd, tenpoCd, yoyakuId));

                this.Context.Start();
                L0ServiceContext l0Context = new L0ServiceContext("OC9L00209", this.Context);
                l0Context.CustomerDetailsService.CancelCarWash(kaisyaCd, tenpoCd, yoyakuId, vclCd);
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
