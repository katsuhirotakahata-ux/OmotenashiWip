using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// エリア空き情報取得
    /// </summary>
    public class ParkingAreaService : BaseService<L0ServiceContext, L0DbAccessContext>, IParkingAreaService
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public ParkingAreaService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L00408";
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        #endregion

        #region メソッド
        /// <summary>
        /// 駐車場空きエリア情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<ParkingAreaModel.ParkingInfo> Get(string kaisyaCd, string tenpoCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("SetTenpoAreaInfo Begin. kaisyaCd:{0}, tenpoCd:{1}", kaisyaCd, tenpoCd));

            // 入力チェック
            IsParameter(kaisyaCd, tenpoCd);

            // 登録されている駐車エリアの情報と駐車エリアの使用状況を取得する
            SqlTraceLog(LogDiv.SQL_START, "GetParkingArea");
            List<ParkingArea_DTO> dtoList = this.DbContext.ParkingArea.GetParkingArea(kaisyaCd, tenpoCd);

            // 取得情報の格納
            var list = new List<ParkingAreaModel.ParkingInfo>();
            foreach (ParkingArea_DTO dto in dtoList)
            {
                var info = new ParkingAreaModel.ParkingInfo
                {
                    CdArea = dto.CdPArea,
                    KbArea = dto.KbPArea,
                    PcName = dto.MjPanamep,
                    AppName = dto.MjPanamea,
                    DispKb = dto.KbDispcapa,
                    MaxCount = dto.NuCapacity,
                    Count = dto.Count,
                    EmptyCount = dto.NuEmpty,
                    VacantKb = dto.VacantKb
                };
                list.Add(info);
            }

            Log.Trace(string.Format("SetTenpoAreaInfo End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return list;
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        private void IsParameter(string kaisyaCd, string tenpoCd)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set KaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":Set TenpoCd)");
            }
        }

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string SqlName)
        {
            // 共通メッセージ
            string msg = (this.ProgramId == null ? "機能ID:<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + SqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + SqlName + "]");
                    break;
            }
        }
        #endregion
        #endregion
    }
}
