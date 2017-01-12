using Lexus.Omotenashi.L3Biz.Models;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30406Controller : BaseController<SC9L30406Model>
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L30406";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30406Controller()
            : base(new SC9L30406Model())
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 共通キークラスの生成
        /// </summary>
        /// <returns></returns>
        private CommonKey CreateCommonKey()
        {
            // 共通キー
            CommonKey cmnkey = new CommonKey()
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };
            return cmnkey;
        }

        //
        // GET: /SC9L30406/

        /// <summary>
        /// 動作選択表示
        /// </summary>
        /// <param name="vclCd"></param>
        /// <param name="prevPArea"></param>
        /// <param name="nextPArea"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Index(decimal vclCd, string prevPArea, string nextPArea)
        {
            //顧客・車両Noの取得
            CommonKey ck = CreateCommonKey();

            Model = this.Context.SC9L30406.GetViewInfo(ck.KaisyaCd, ck.TenpoCd, vclCd, prevPArea, nextPArea);
            return View(Model);
        }


        /// <summary>
        /// 車両移動選択
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <param name="idoumoto"></param>
        /// <param name="idousaki"></param>
        /// <param name="tanmatuID"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RegistParkingAreaService(string cdKaisya, string cdTenpo, string cdRtt, string prevParkingArea, string nextParkingArea, string tanmatuID)
        {
            //CommonKey ck = new CommonKey();
            //ck.KaisyaCd = cdKaisya;
            //ck.TenpoCd = cdTenpo;

            //ParkingAreaInfo arg = new ParkingAreaInfo();
            //arg.RttCd = int.Parse(cdRtt);
            //arg.ReadTime = DateTime.Now;
            //arg.PrevParkingArea = prevParkingArea;
            //arg.NextParkingArea = nextParkingArea;

            //API呼び出し
            var ret = 0;// _serviceContext.vehicleAreaSetPosi.Set(ck, arg);

            //return Json(new { Result = ret }, JsonRequestBehavior.AllowGet);
            return Json(ret);
        }


        /// <summary>
        /// 回送指示選択
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="terminalID"></param>
        /// <param name="rttCd"></param>
        /// <param name="operationKb"></param>
        /// <param name="prevParkingArea"></param>
        /// <param name="nextParkingArea"></param>
        /// <returns></returns>
        public ActionResult UpdateKaisoInfo(string kaisyaCd, string tenpoCd, string terminalID, string rttCd, string operationKb, string prevParkingArea, string nextParkingArea)
        {
            //var func = new Func<string, int>(s =>
            //{
            //    int result = 0;
            //    Int32.TryParse(s, out result);
            //    return result;
            //});
            //var kaisoCar = new DeliveredInstructCar();
            //kaisoCar.RttCd = func(rttCd);
            //kaisoCar.OperationKb = operationKb;
            //kaisoCar.PrevParkingArea = prevParkingArea;
            //kaisoCar.NextParkingArea = nextParkingArea;

            //var commonKey = new CommonKey();
            //commonKey.KaisyaCd = kaisyaCd;
            //commonKey.TenpoCd = tenpoCd;
            //var ret = _serviceContext.kaisoSiji.Set(commonKey, kaisoCar);
            ////return Json(ret);
            //return Content(ret.ToString(), "text/plain");
            return null;
        }
        #endregion
    }
}
