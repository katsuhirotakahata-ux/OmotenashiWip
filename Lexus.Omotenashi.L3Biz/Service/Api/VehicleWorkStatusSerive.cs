using System;
using System.Diagnostics;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IVehicleWorkStatusSerive _vehicleWorkStatus = null;
        public IVehicleWorkStatusSerive VehicleWorkStatus
        {
            get { return _vehicleWorkStatus ?? (_vehicleWorkStatus = new VehicleWorkStatusSerive(this)); }
        }
    }
    #endregion

    #region 引数クラス
    /// <summary>
    /// Hogeクラス
    /// </summary>
    public class Hoge
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal RttCd { get; set; }

        /// <summary>
        /// 退店区分
        /// （0：取消、1：登録）
        /// </summary>
        public string ExistKbn { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }   

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CstmrCd { get; set; }
    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class VehicleWorkStatusSerive : BaseService<L3ServiceContext, L3DbAccessContext>, IVehicleWorkStatusSerive
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30501";

        /// <summary>
        /// 退店区分
        /// </summary>
        public static class KB_TAITEN
        {
            /// <summary>
            /// 取消
            /// </summary>
            public const string CANCEL = "0";

            /// <summary>
            /// 登録
            /// </summary>
            public const string REGISTER = "1";
        }

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        
        
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWorkStatusSerive(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 作業状況登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int SetWorkStatus(CommonKey ck)
        {
            var watch = Stopwatch.StartNew();

            Log.Trace(string.Format("Set Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , ck.KaisyaCd, ck.TenpoCd));


            //前回処理日時を取得する

            // 引渡完了時間の変更対象を取得する
            List<MC9L30501ChangedHikiwatashiDateDTO> changedHikiwatashiDateDto = DbContext.VehicleWorkStatus.GetChangedHikiwatashi(ck.KaisyaCd, ck.TenpoCd);

            // 変更対象件数が0件の場合
            if (changedHikiwatashiDateDto == null)
            {
                // 引渡予定日時を更新する
            }


#if false
            // 作業完了予定日時の変更対象を取得する
            MC9L30501ChangedFinishDateDTO changedFinishDateDto = DbContext.VehicleWorkStatus.GetChangedFinish(ck.KaisyaCd, ck.TenpoCd);

            // 変更対象件数が0件の場合
            if (changedFinishDateDto == null)    
            {
                // 引渡予定日時を更新する
            }

#endif
            // 作業実績の変更対象を取得する
            List<MC9L30501WorkStatusDTO> workStatusDTOList = DbContext.VehicleWorkStatus.GetWorkStatusList(ck.KaisyaCd, ck.TenpoCd);
            List<string> updateList = new List<string>();

            // 変更対象件数が0件の場合
            if (workStatusDTOList != null)
            {
                // リクエストの件数だけ結果をセットする
                foreach (MC9L30501WorkStatusDTO info in workStatusDTOList)
                {
                    if (this.CheckChangedWorkStatus(info) == true) 
                    {
                        updateList.Add(info.CdRtt);
                    }
                }
            }

            if (0 < updateList.Count)   // 更新対象が存在する場合
            {
                // 
                DbContext.VehicleWorkStatus.UpdeteWorkStatus(ck.KaisyaCd, ck.TenpoCd, updateList);
            }
            
            // 更新があった場合に、前回処理日時を更新する

            Log.Trace(string.Format("Set End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ReturnCode.SUCCESS;
        }


        /// <summary>
        /// 作業実績変更ﾁｪｯｸ
        /// </summary>
        /// <param name="checkDTO"></param>
        /// <return> true：変更有 false：変更無 </return>
        public bool CheckChangedWorkStatus(MC9L30501WorkStatusDTO checkDTO)
        {
            bool checkResult = false;

            // SMB作業実績を基に
            switch(checkDTO.CdJissekiStatus)
            {
                case L3Constant.DB_SMB.CD_JISEKIST.SAGYOMACHI:  // 作業待ち
                    if (checkDTO.DtChudan != null)  // 中断中
                    {
                        if (checkDTO.CdWorkStatus == L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT)   // 整備待ちの場合
                        {

                        }
                    }
                    else    // 中断無
                    {
                        // 更新対象外の為、チェック不要
                    }
                    break;

                case L3Constant.DB_SMB.CD_JISEKIST.SAGYOCHU:    // 作業中
                case L3Constant.DB_SMB.CD_JISEKIST.CHUDAN:      // 中断中
                case L3Constant.DB_SMB.CD_JISEKIST.SENSYAMACHI: // 洗車待ち
                case L3Constant.DB_SMB.CD_JISEKIST.SENSYACHU:   // 洗車中
                case L3Constant.DB_SMB.CD_JISEKIST.SEISANMACHI: // 精算待ち
                case L3Constant.DB_SMB.CD_JISEKIST.NOUSYAMACHI: // 納車待ち
                case L3Constant.DB_SMB.CD_JISEKIST.NOUSYACHU:   // 納車中
                case L3Constant.DB_SMB.CD_JISEKIST.KANRYO:      // 完了
                    checkResult = checkDTO.CdWorkStatus == L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN ? true : false;

                    break;
                default:
                    break;
            }
            return true;
        }
        
                        
        #endregion

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string sqlName)
        {
            // 共通メッセージ
            string msg = "機能ID:" + (this.ProgramId == null ? "<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
                    break;
            }
        }
        #endregion
    }
}
