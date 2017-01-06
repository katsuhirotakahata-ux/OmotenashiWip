using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;
using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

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
    /// 駐車場空き情報クラス
    /// </summary>
    public class ParkingInfo
    {
        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdArea { get; set; }

        /// <summary>
        /// 駐車場区分
        /// </summary>
        [Column("KB_PAREA")]
        public string KbArea { get; set; }

        /// <summary>
        /// 駐車場名称(PC表示名称)
        /// </summary>
        [Column("MJ_PANAMEP")]
        public string PcName { get; set; }

        /// <summary>
        /// 駐車場名称(AppkeWatch表示名称)
        /// </summary>
        [Column("MJ_PANAMEA")]
        public string AppName { get; set; }

        /// <summary>
        /// 駐車可能台数表示区分
        /// </summary>
        [Column("KB_DISPCAPA")]
        public string DispKb { get; set; }

        /// <summary>
        /// 駐車可能台数
        /// </summary>
        [Column("NU_CAPACITY")]
        public int MaxCount { get; set; }

        /// <summary>
        /// 駐車台数
        /// </summary>
        [Column("CNT")]
        public int Count { get; set; }

        /// <summary>
        /// 駐車空き台数
        /// </summary>
        [Column("NU_EMPTY")]
        public int EmptyCount { get; set; }

        /// <summary>
        /// 駐車場空き区分
        /// </summary>
        [Column("KB_EMPTY")]
        public string VacantKb { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ParkingInfo()
        {
        }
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

        #region メソッド
        /// <summary>
        /// 駐車エリアマスタと現在の各エリアの登録実績から空き状況を返却する。
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <returns>駐車場空き情報クラス</returns>
        public List<ParkingInfo> Get(CommonKey ck)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            IsParameter(ck);

            // 登録されている駐車エリアの情報と駐車エリアの使用状況を取得する
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetParkingArea"));
            List<AC9L30408_DTO> dtoList = this.DbContext.parkingArea.GetParkingArea(ck.KaisyaCd, ck.TenpoCd);

            var list = new List<ParkingInfo>();
            DbUtil.SetDTOListValueFromDTOList<ParkingInfo, AC9L30408_DTO>(list, dtoList);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return list;
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        private void IsParameter(CommonKey ck)
        {
            // CommonKey
            if (ck == null)
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set CommonKey)");
            }
            // 会社コード
            if (Util.IsNullOrEmpty(ck.KaisyaCd, true))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set KaisyaCd)");
            }
            // 店舗コード
            if (Util.IsNullOrEmpty(ck.TenpoCd, true))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set TenpoCd)");
            }
        }
        #endregion
    }
}
