using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 洗車待ち時間取得
    /// </summary>
    public class VehicleWashWaitTimeService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashWaitTimeService
    {
        #region 変数
        #endregion

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30503";

        /// <summary>
        /// SQL開始終了定数
        /// </summary>
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        /// <summary>
        /// 受付時戻り予定時間:不明
        /// </summary>
        private const string NO_TIME = "未定";

        /// <summary>
        /// 作業状況
        /// </summary>
        public class WORKSTATUS
        {
            public const string NOT_YET = "未着手";
            public const string WAITING = "洗車待ち";
            public const string WASHING = "洗車中";
            public const string WIPING = "拭上中";
        }

        #endregion

        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VehicleWashWaitTimeService(L0ServiceContext context)
            : base(context)
        {
        }

        #endregion

        #region メソッド

        #region 洗車待ち時間取得

        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public VehicleWashWaitTimeModel.VehicleWashWaitTimeInfo GetVehicleWashWaitTime(string kaisyaCd, string tenpoCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("GetVehicleWashWaitTime Begin. kaisyaCd:{0}, tenpoCd:{1}", kaisyaCd, tenpoCd));

            // 入力チェック
            IsParameter(kaisyaCd, tenpoCd);

            // 洗車待ち車両の台数を取得
            SqlTraceLog(LogDiv.SQL_START, "-GetOutTenpoList");
            VehicleWashWaitTimeDTO.VehicleWashWaitTimeInfoDTO dto = DbContext.VehicleWashWaitTime.GetVehicleWashWaitTime(kaisyaCd, tenpoCd);


            // 設定値マスタの設定値を取得
            SqlTraceLog(LogDiv.SQL_START, "-GetSettingMaster-WashInfo");
            List<SettingMasterModel> settingMasterList = ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03);

            int carWashCount = 0;   // 洗車機台数
            double washingTime = 0; // 洗車時間(分)
            double wipingTime = 0;  // 拭上時間(分)
            // 各設定値を変数に格納
            foreach (SettingMasterModel settingMaster in settingMasterList)
            {
                switch (settingMaster.SettingCode)
                {
                    case L3Constant.CD_SETTING.CAR_WASH_COUNT: // 洗車機台数
                        carWashCount = int.Parse(settingMaster.SettingValue);
                        break;
                    case L3Constant.CD_SETTING.CAR_WASH_TIME:  // 洗車時間(分)
                        washingTime = double.Parse(settingMaster.SettingValue);
                        break;
                    case L3Constant.CD_SETTING.CAR_WIPE_TIME:  // 拭上時間(分)
                        wipingTime = double.Parse(settingMaster.SettingValue);
                        break;
                    default:
                        break;
                }
            }

            // 洗車待ち時間
            int carWashWaitTime = 0;

            // 洗車待ち状態の待ち時間の計算
            carWashWaitTime += (int)Math.Ceiling(washingTime * (dto.notYet + dto.waiting) / carWashCount);

            // 洗車中状態の待ち時間の計算
            if (dto.washing > 0)
            {
                carWashWaitTime += (int)Math.Ceiling(wipingTime * dto.washing);
            }

            // 拭上中状態の待ち時間の計算
            if (dto.wiping > 0)
            {
                carWashWaitTime += (int)Math.Ceiling(wipingTime * dto.wiping);
            }

            // 各作業状況ごとにデータを格納
            var list = new List<VehicleWashWaitTimeModel.WorkStatusList>();

            // 未着手
            var notYet = new VehicleWashWaitTimeModel.WorkStatusList();
            notYet.WorkStatus = WORKSTATUS.NOT_YET;
            notYet.VehicleCount = dto.notYet;
            list.Add(notYet);

            // 洗車待ち
            var waiting = new VehicleWashWaitTimeModel.WorkStatusList();
            waiting.WorkStatus = WORKSTATUS.WAITING;
            waiting.VehicleCount = dto.waiting;
            list.Add(waiting);

            // 洗車中
            var washing = new VehicleWashWaitTimeModel.WorkStatusList();
            washing.WorkStatus = WORKSTATUS.WASHING;
            washing.VehicleCount = dto.washing;
            list.Add(washing);

            // 拭上中
            var wiping = new VehicleWashWaitTimeModel.WorkStatusList();
            wiping.WorkStatus = WORKSTATUS.WIPING;
            wiping.VehicleCount = dto.wiping;
            list.Add(wiping);

            // 洗車待ち時間情報クラス
            var info = new VehicleWashWaitTimeModel.VehicleWashWaitTimeInfo();

            // 戻り値に洗車待ち時間と作業状況リストを格納
            info.WaitTime = carWashWaitTime;
            info.WorkStatusList = list;

            Log.Trace(string.Format("GetVehicleWashWaitTime End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return info;
        }

        #endregion

        #region 外出中リスト取得

        /// <summary>
        /// 外出中リスト取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<VehicleWashWaitTimeModel.OutTenpoList> GetOutTenpoList(string kaisyaCd, string tenpoCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("GetOutTenpoList Begin. kaisyaCd:{0}, tenpoCd:{1}", kaisyaCd, tenpoCd));

            // 入力チェック
            IsParameter(kaisyaCd, tenpoCd);

            // 外出中リスト取得
            SqlTraceLog(LogDiv.SQL_START, "-GetOutTenpoList");
            List<VehicleWashWaitTimeDTO.OutTenpoDTO> dtoList = DbContext.VehicleWashWaitTime.GetOutTenpoList(kaisyaCd, tenpoCd);

            // 取得DTOリストの情報をモデルへ格納
            var list = new List<VehicleWashWaitTimeModel.OutTenpoList>();
            foreach (VehicleWashWaitTimeDTO.OutTenpoDTO dto in dtoList)
            {
                var modoriTime = NO_TIME;
                if (dto.tmUmodori != null)
                {
                    // 時刻の形式をHH:mmに加工する
                    modoriTime = dto.tmUmodori.Insert(2, ":");
                }
                var info = new VehicleWashWaitTimeModel.OutTenpoList()
                {
                    UModoriDate = modoriTime,
                    VehicleCount = dto.cnt
                };
                list.Add(info);
            }

            Log.Trace(string.Format("GetOutTenpoList End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return list;
        }

        #endregion

        #region プライベートメソッド
        
        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        private void IsParameter(string kaisyaCd, string tenpoCd)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":IsParameter KaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (" + FUNC_ID + ":IsParameter TenpoCd)");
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

        #endregion
    }
}
