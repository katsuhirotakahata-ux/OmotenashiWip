using System.Data;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{

    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IParkingAreaService _parkingArea = null;

        public IParkingAreaService parkingArea
        {
            get { return _parkingArea ?? (_parkingArea = new ParkingAreaService((L3ServiceContext)this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    #region 引数クラス

    #endregion

    #region 戻り値クラス

    /// <summary>
    /// 駐車場情報
    /// </summary>
    public class ParkingInfo
    {
        /// <summary>
        /// 駐車場エリアコード
        /// </summary>
        [Column("CD_PARKING_AREA")]
        public string Cd { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        [Column("MJ_PANAME")]
        public string Name { get; set; }
        /// <summary>
        /// 駐車台数
        /// </summary>
        [Column("CNT")]
        public string Count { get; set; }
        
        /// <summary>
        /// 最大駐車可能台数
        /// </summary>
        [Column("NU_CAPACITY")]
        public string MaxCount { get; set; }

        /// <summary>
        /// 最大駐車可能台数表示区分
        /// </summary>
        [Column("KB_DISPCAPA")]
        public string DispMaxCountCategory { get; set; }
        
        /// <summary>
        /// 駐車場空き区分
        /// </summary>
        [Column("KB_AKI")]
        public string VacantCategory { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ParkingInfo()
        {
        }
    }

    /// <summary>
    /// 駐車場空きエリア情報
    /// </summary>
    public class ParkingArea
    {
        /// <summary>
        /// API実行結果
        /// </summary>
        public int Result { get; set; }
        /// <summary>
        /// 駐車場情報
        /// </summary>
        public ParkingInfo[] ParkingInfo { get; set; }
    }

    #endregion

    /// <summary>
    /// エリア空き情報取得
    /// </summary>
    public class ParkingAreaService : BaseService<L3ServiceContext, L3DbAccessContext>, IParkingAreaService
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30408";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public ParkingAreaService(L3ServiceContext context) 
            : base(context)
        {
        }

        /// <summary>
        /// エリアマスタと現在の各エリアの登録実績から空き状況を返却する。
        /// </summary>
        /// <param name="cmnKey">共通キークラス</param>
        /// <returns>駐車場空き情報クラス</returns>
        public ParkingArea Get(CommonKey cmnKey)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // NULLチェック
            if (Util.IsNullOrEmpty(cmnKey.KaisyaCd, true) ||
                Util.IsNullOrEmpty(cmnKey.TenpoCd, true))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG, cmnKey.KaisyaCd, cmnKey.TenpoCd));
                return new ParkingArea() { Result = ReturnCode.ERR_ARG };
            }

            DataTable dt;
            //try
            //{
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetParkingArea"));
            dt = this.DbContext.parkingArea.GetParkingArea(cmnKey.KaisyaCd, cmnKey.TenpoCd);

            //}
            //catch (Exception ex)
            //{
            //    Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, UserId, ReturnCode.ERR_SEQUENCE, ex));
            //    return new ParkingArea() { Result = ReturnCode.ERR_SEQUENCE };
            //}

            //var list = new List<ParkingInfo>();
            //CommonUtil.SetDTOListValueFromDataTable(list, dt);
            var result = new ParkingArea();
            //result.ParkingInfo = list.Select(info =>
            //{
            //    if (info.Count == null)
            //    {
            //        info.Count = "0";
            //        return info;
            //    }
            //    else
            //        return info;
            //})
            //.ToArray();
            result.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return result;
        }
    }
}
