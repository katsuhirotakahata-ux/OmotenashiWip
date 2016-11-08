using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L1Web.Controllers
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
        /// <returns>予約情報</returns>
        public object Load(string kaisyaCd, string tenpoCd, int yoyakuId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, yoyakuId:{2}", kaisyaCd, tenpoCd, yoyakuId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00209", this.Context);
            var reservation = l0Context.CustomerDetailsService.LoadCustomerDetailsReservation(kaisyaCd, tenpoCd, yoyakuId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return reservation;
        }

        /// <summary>
        /// 予約情報を保存します。
        /// </summary>
        /// <param name="ecare">予約情報</param>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit(CustomerDetailsReservationModel reservation)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, yoyakuId:{2}", reservation.CdKaisya, reservation.CdTenpo, reservation.CdYoyaku));

                L0ServiceContext l0Context = new L0ServiceContext("OC9L00209", this.Context);
                l0Context.CustomerDetailsService.CommitCustomerDetailsReservation(reservation);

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
