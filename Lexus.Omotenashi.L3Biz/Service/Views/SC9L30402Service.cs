using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.Views;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30402Service _SC9L30402 = null;

        public ISC9L30402Service SC9L30402
        {
            get { return _SC9L30402 ?? (_SC9L30402 = new SC9L30402Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class SC9L30402Service :  BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30402Service
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30402";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30402Service(L3ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// エリア情報取得
        /// </summary>
        /// <param name="areaCds"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402Model.AreaInfo> GetAreaInfo(CommonKey ck)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var l0Context = new L0ServiceContext(FUNC_ID, ServiceContext);
            var pi = l0Context.ParkingAreaService.Get(ck.KaisyaCd, ck.TenpoCd);
            foreach (var row in DbContext.SC9L30402.GetAreaInfo(ck.KaisyaCd, ck.TenpoCd))
            {
                var item = pi.Single(i => i.CdArea == row.PAreaCd);
                var res = new SC9L30402Model.AreaInfo(row.AreaName, row.PAreaCd, item.EmptyCount);
                res.areaKb = row.PAreaKb;
                res.dispCapa = row.DispCapa;
                res.order = row.DispOrder;
                res.vacant = item.VacantKb;
                
                yield return res;
            }
        }

        /// <summary>
        /// ステータス
        /// </summary>
        /// <param name="returnDate"></param>
        /// <param name="kbTArea"></param>
        /// <returns></returns>
        private string GetDeliveryStateString(string returnDate, string kbTArea, DateTime? ddTaiten, string mokutekiCode, string inOutCode)
        {
            var now = DateTime.Now;

            // 引渡が翌日以降
            var isFuture = new Func<bool>(() =>
            {
                if (string.IsNullOrEmpty(returnDate))
                {
                    return false;
                }
                else
                {
                    return Int32.Parse(returnDate) >= now.Year * 10000 + now.Month * 100 + now.Day;
                }
            });

            // 店外か
            var isOutside = new Func<bool>(() =>
            {
                return kbTArea == L3Constant.DB.KB_TAREA.TENPO_OUT ||
                       ddTaiten != null;
            });

            // 目的がサービスで入出庫区分が納車
            var isDelivery = new Func<bool>(() =>
            {
                return mokutekiCode == "10" &&
                    (inOutCode == "21" || inOutCode == "22");
            });

            
            if (isFuture())
            {
                return PgConst.Vehicle.StatusString.KEEP;
            }
            else
            {
                if (isDelivery())
                {
                    return PgConst.Vehicle.StatusString.DELIVERY;
                }
                else
                {
                    if (isOutside())
                    {
                        return PgConst.Vehicle.StatusString.OUTSIDE;
                    }
                    else
                    {
                        return PgConst.Vehicle.StatusString.WAIT;
                    }
                }
            }
        }

        /// <summary>
        /// エリアに紐づく車両データを取得
        /// </summary>
        /// <param name="areaCds"></param>
        /// <returns></returns>
        public IDictionary<string, IList<SC9L30402Model.CarInfo>> GetAreaData(CommonKey ck, IList<string> areaCds)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var dict = new Dictionary<string, IList<SC9L30402Model.CarInfo>>();

            var res = DbContext.SC9L30402.GetAreaData(ck.KaisyaCd, areaCds);

            foreach (var row in res)
            {
                var ci = new SC9L30402Model.CarInfo();

                ci.carId = row.VehicleId;
                ci.rttId = row.CdRtt;
                ci.isSameCustomer = row.IsSameCustomer ?? "1";
                ci.firstName = row.CustomerMei;
                ci.lastName = row.CustomerSei;
                ci.userFirstName = row.UserMei;
                ci.userLastName = row.UserSei;
                ci.carModel = Util.GetShortenVehicleModelName(row.CarModel) ?? "--";
                ci.carColor = row.CarColor ?? "--";
                ci.carNo = row.CarNumber ?? "----";
                if (!string.IsNullOrEmpty(row.Umokuteki))
                {
                    ci.purpose = row.Umokuteki;
                }
                else if (!string.IsNullOrEmpty(row.Rtmokuteki))
                {
                    ci.purpose = row.Rtmokuteki.Split('/')[0];
                }
                else
                {
                    ci.purpose = "--";
                }

                // 引渡予定日時
                DateTime dt = DateTime.MaxValue;
                if (DateTime.TryParseExact(row.ReturnDate + row.ReturnTime,
                    "yyyyMMddHHmm",
                    new CultureInfo("ja-JP"),
                    DateTimeStyles.None,
                    out dt))
                {
                    ci.returnDate = dt;
                }
                else
                {
                    ci.returnDate = null;
                }

                ci.status = GetDeliveryStateString(row.ReturnDate, row.TAreaKb, row.DdTaiten, row.MokutekiCode, row.NyusyukkoCode);

                // 作業状況
                ci.workStatusCode = row.WorkStatus;

                ci.orderDate = row.KaisoSijiDate.ToString("yyyy/MM");
                ci.orderTime = row.KaisoSijiDate.ToString("HH:mm");
                ci.staffName = row.KaisoSyain;

                if (!dict.ContainsKey(row.PAreaCd))
                    dict[row.PAreaCd] = new List<SC9L30402Model.CarInfo>();
                dict[row.PAreaCd].Add(ci);
            }

            return dict;
        }

        /// <summary>
        /// 納車済車両リスト取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="areaCds"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402Model.CarInfo> GetDeliveredData(CommonKey ck)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var dict = new Dictionary<string, IList<SC9L30402Model.CarInfo>>();

            var res = DbContext.SC9L30402.GetDeliveredData(ck.KaisyaCd);
            return res.Select(row =>
            {
                var ci = new SC9L30402Model.CarInfo();

                ci.carId = row.VehicleId;
                ci.rttId = row.CdRtt;
                ci.isSameCustomer = row.IsSameCustomer ?? "1";
                ci.firstName = row.CustomerMei;
                ci.lastName = row.CustomerSei;
                ci.userFirstName = row.UserMei;
                ci.userLastName = row.UserSei;
                ci.carModel = Util.GetShortenVehicleModelName(row.CarModel) ?? "--";
                ci.carColor = row.CarColor ?? "--";
                ci.carNo = row.CarNumber ?? "----";
                if (!string.IsNullOrEmpty(row.Umokuteki))
                {
                    ci.purpose = row.Umokuteki;
                }
                else if (!string.IsNullOrEmpty(row.Rtmokuteki))
                {
                    ci.purpose = row.Rtmokuteki.Split('/')[0];
                }
                else
                {
                    ci.purpose = "--";
                }

                // 引渡予定日時
                DateTime dt = DateTime.MaxValue;
                if (DateTime.TryParseExact(row.ReturnDate + row.ReturnTime,
                    "yyyyMMddHHmm",
                    new CultureInfo("ja-JP"),
                    DateTimeStyles.None,
                    out dt))
                {
                    ci.returnDate = dt;
                }
                else
                {
                    ci.returnDate = null;
                }

                ci.status = GetDeliveryStateString(row.ReturnDate, row.TAreaKb, null, row.MokutekiCode, row.NyusyukkoCode);

                // 作業状況
                ci.workStatusCode = row.WorkStatus;

                ci.orderDate = row.KaisoSijiDate.ToString("yyyy/MM");
                ci.orderTime = row.KaisoSijiDate.ToString("HH:mm");
                ci.staffName = row.KaisoSyain;

                return ci;
            });
        }

        /// <summary>
        /// 回送車リスト取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402Model.RedirectInfo> GetKaisoList(CommonKey ck)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var res = DbContext.SC9L30402.GetKaisoList(ck.KaisyaCd);

            return res.Select(i =>
            {
                var ci = new SC9L30402Model.RedirectInfo();

                ci.carId = i.VehicleId;
                ci.firstName = i.CustomerMei;
                ci.lastName = i.CustomerSei;
                ci.carModel = Util.GetShortenVehicleModelName(i.CarModel) ?? "--";
                ci.carColor = i.CarColor ?? "--";
                ci.carNo = i.CarNumber ?? "----";
                ci.purpose = i.Purpose ?? " ";
                ci.orderDate = i.KaisoSijiDate.ToString("yyyy/MM");
                ci.orderTime = i.KaisoSijiDate.ToString("HH:mm");
                ci.orderDateTime = i.KaisoSijiDate;
                ci.staffName = i.KaisoSyain;
                ci.status = i.KaisoStatus;

                // 引渡予定日時
                DateTime dt = DateTime.MaxValue;
                if (DateTime.TryParseExact(i.ReturnDate + i.ReturnTime,
                    "yyyyMMddHHmm",
                    new CultureInfo("ja-JP"),
                    DateTimeStyles.None,
                    out dt))
                {
                    ci.returnDate = dt;
                }
                else
                {
                    ci.returnDate = null;
                }

                return ci;
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="noSeiri"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30402Model.CarInfo> SearchVehicle(CommonKey ck, string noSeiri)
        {
            return ServiceContext.L3VehicleService.SearchVehicle(ck, noSeiri);
        }

        /// <summary>
        /// 納車
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        public int Delivery(CommonKey ck, decimal vclId)
        {
            var rd = new RegistDeliveredCar();
            rd.VclCd = vclId;
            rd.ZaitenKbn = "0";
            var res = ServiceContext.vehicleDelivery.Set(ck, rd);

            ServiceContext.L3PushNotify.SendNotifyVehicleDelivery(FUNC_ID, ck, vclId);

            return res;
        }

        /// <summary>
        /// 納車キャンセル
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        public int CancelDelivery(CommonKey ck, decimal vclId, string parea)
        {
            var rd = new RegistDeliveredCar();
            rd.VclCd = vclId;
            rd.ZaitenKbn = "1";
            rd.PAreaCd = parea;
            var res = ServiceContext.vehicleDelivery.Set(ck, rd);

            ServiceContext.L3PushNotify.SendNotifyVehicleDelivery(FUNC_ID, ck, vclId);

            return res;
        }

        /// <summary>
        /// 退店/退店キャンセル
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public int EnterExit(CommonKey ck, decimal rttId, string kbn)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var ro = new RegistOutside();
            ro.RttCd = rttId;
            ro.ChipNo = 1;
            ro.ExistKbn = kbn;
            ro.CstmrCd = DbContext.SC9L30402.GetCustomerId(ck.KaisyaCd, ck.TenpoCd, ro.RttCd, ro.ChipNo);

            var ret = ServiceContext.visitorTenpoOut.Set(ck, ro);

            if (ret == ReturnCode.SUCCESS)
            {
                ServiceContext.L3PushNotify.SendNotifyVisitorTenpoOut(FUNC_ID, ck, ro.RttCd, ro.ChipNo, ro.CstmrCd, ro.ExistKbn);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, UserId, "TenpoOut parms[rtt:" + ro.RttCd + " chipNo:" + ro.ChipNo + " cstmr:" + ro.CstmrCd + "]"));
                Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
                return ReturnCode.SUCCESS;
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public int GetVisitorPosition(CommonKey ck, decimal rttId)
        {
            return DbContext.SC9L30402.GetVisitorPosition(ck.KaisyaCd, ck.TenpoCd, rttId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public string GetOutsideAreaCode(CommonKey ck)
        {
            return DbContext.SC9L30402.GetOutsideAreaCode(ck.KaisyaCd, ck.TenpoCd);
        }
    }
}
