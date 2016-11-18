using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VisitorChipService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorChipService
    {

        #region コンストラクタ
        public VisitorChipService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        /// <summary>
        /// 登録可能なチップの最大数
        /// </summary>
        public const int MAX_CHIP_NO = 99;
        /// <summary>
        /// チップ区分：複製
        /// </summary>
        public const string OPERATION_COPY = "0";
        /// <summary>
        /// チップ区分：統合
        /// </summary>
        public const string OPERATION_MARGE = "1";

        /// <summary>
        /// お客様チップ 操作区分クラス
        /// </summary>
        public class OPERATION
        {
            /// <summary>
            /// チップ区分：登録
            /// </summary>
            public const string CREATE = "0";
            /// <summary>
            /// チップ区分：削除
            /// </summary>
            public const string DELETE = "1";
            /// <summary>
            /// チップ区分：復元
            /// </summary>
            public const string RESTORE = "2";
        }
        
        #endregion

        #region メソッド

        /// <summary>
        /// お客様チップを複製、統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="oparationKb"></param>
        /// <returns></returns>
        public void SetCopyChip(string kaisyaCd, string tenpoCd, int rttCd, int CstmrCd, int ChipNo, string operationKb)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("SetCopyChip Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}, ChipNo:{4}, operationKb:{5}"
                                    , kaisyaCd, tenpoCd, rttCd, CstmrCd, ChipNo, operationKb));

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            if (String.IsNullOrEmpty(operationKb))
                throw new ArgumentException("Argment Err (oparationKb)");

            // 各処理へ
            switch (operationKb) 
            {
                case OPERATION_COPY:      // 複製
                    SetChipDataCopy(kaisyaCd, tenpoCd, rttCd, CstmrCd, ChipNo);
                    break;
                case OPERATION_MARGE:     // 統合
                    SetChipDataMarge(kaisyaCd, tenpoCd, rttCd, CstmrCd, ChipNo);
                    break;
                default:
                    // 設定エラー
                    throw new ArgumentException("Argment Err (oparationKb:" + operationKb + ")");
            }

            Log.Info(string.Format("SetCopyChip End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        }

        /// <summary>
        /// コピーチップを作成する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <param name="ChipNo"></param>
        /// <returns></returns>
        private void SetChipDataCopy(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd, int chipNo)
        {
            int ChipMaxNo = 2;         /* No1はメインチップで使用のため、2から採番 */

            // チップの最大数を取得
            SqlTraceLog(LogDiv.SQL_START, "GetVisitorMaxChipNo");
            int ret = this.DbContext.VisitorChipRepository.GetVisitorMaxChipNo(kaisyaCd, tenpoCd, rttCd);
            SqlTraceLog(LogDiv.SQL_END, "GetVisitorMaxChipNo");
            if (ret != 0) {
                // チップNoが99か確認
                ChipMaxNo = ret;
                if (ChipMaxNo >= MAX_CHIP_NO)
                    throw new ApplicationException("Copy Chip Create Err (AC9L30322 GetVisitorMaxChipNo " + "パラメータ:" + "ChipMaxNo:" + ChipMaxNo);

                // チップNoを採番
                ChipMaxNo++;
            }

            // コピーチップを作成
            SqlTraceLog(LogDiv.SQL_START, "SetCopyChip");
            int cnt = this.DbContext.VisitorChipRepository.SetChipDataCopy(kaisyaCd, tenpoCd, cstmrCd, rttCd, chipNo, ChipMaxNo);
            SqlTraceLog(LogDiv.SQL_END, "SetCopyChip");
            if (cnt <= 0)
                throw new ApplicationException("DB Insert Err (AC9L30322 SetChipDataCopy " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " rttCd:" + rttCd.ToString() +
                                                               " chipNo:" + chipNo.ToString() +
                                                               " ChipMaxNo:" + ChipMaxNo.ToString());
        }

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <param name="ChipNo"></param>
        /// <returns></returns>
        private void SetChipDataMarge(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd, int chipNo)
        {
            // チップデータに削除フラグを立てる
            SqlTraceLog(LogDiv.SQL_START, "DelMargeChip");
            int cnt = this.DbContext.VisitorChipRepository.SetChipDataMerge(kaisyaCd, tenpoCd, rttCd, chipNo);
            SqlTraceLog(LogDiv.SQL_END, "DelMargeChip");
            if (cnt <= 0)
                throw new ApplicationException("DB Update Err (AC9L30322 SetChipDataMarge " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd + 
                                                               " tenpoCd:" + tenpoCd + 
                                                               " rttCd:" + rttCd.ToString() + 
                                                               " chipNo:" + chipNo.ToString());
        }

        /// <summary>
        /// お客様チップを作成、削除、復元する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="operationKb"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        public void SetVisitorChip(string kaisyaCd, string tenpoCd, string operationKb, int RttCd, int CstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("SetVisitorChip Begin. kaisyaCd:{0}, tenpoCd:{1}, operationKb:{2}, RttCd:{3}, CstmrCd:{4}"
                                    , kaisyaCd, tenpoCd, operationKb, RttCd, CstmrCd));

            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            if (String.IsNullOrEmpty(operationKb))
                throw new ArgumentException("Argment Err (operationKb)");

            switch(operationKb){
                case OPERATION.CREATE:  //作成
                    SetChipCre_L310T(kaisyaCd, tenpoCd, RttCd, CstmrCd);
                    SetChipCre_L301T(kaisyaCd, tenpoCd, RttCd, CstmrCd);
                    break;
                case OPERATION.DELETE:  //削除
                    SetChipDel_L310T(kaisyaCd, tenpoCd, RttCd);
                    SetChipDel_L301T(kaisyaCd, tenpoCd, RttCd);
                    break;
                case OPERATION.RESTORE: //復元
                    SetChipRes_L310T(kaisyaCd, tenpoCd, RttCd);
                    SetChipRes_L301T(kaisyaCd, tenpoCd, RttCd);
                    break;
                default:
                    // 設定エラー
                    throw new ArgumentException("Argment Err (oparationKb:" + operationKb + ")");
            }
            Log.Info(string.Format("SetVisitorChip End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        }

        /// <summary>
        /// お客様チップ作成 来店者_店内情報テーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        private void SetChipCre_L310T(string kaisyaCd, string tenpoCd, int RttCd, int CstmrCd)
        {
            // チップデータを作成する
            SqlTraceLog(LogDiv.SQL_START, "SetChipCre_L310T");
            var cnt = this.DbContext.VisitorChipRepository.SetCreateChip_L310T(kaisyaCd, tenpoCd, RttCd, CstmrCd);
            SqlTraceLog(LogDiv.SQL_END, "SetChipCre_L310T");
            if (cnt <= 0)
                throw new ApplicationException("DB Insert Err (AC9L30323 SetChipCre_L310T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString() + 
                                                               " CstmrCd:" + CstmrCd.ToString());
        }

        /// <summary>
        /// お客様チップの作成 来店者_同伴者ステータステーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        private void SetChipCre_L301T(string kaisyaCd, string tenpoCd, int RttCd, int CstmrCd)
        {
            // チップデータの作成を行う
            SqlTraceLog(LogDiv.SQL_START, "SetChipCre_L301T");
            var cnt = this.DbContext.VisitorChipRepository.SetCreateChip_L301T(kaisyaCd, tenpoCd, RttCd, CstmrCd);
            SqlTraceLog(LogDiv.SQL_END, "SetChipCre_L301T");
            if (cnt <= 0)
                throw new ApplicationException("DB Insert Err (AC9L30323 SetChipCre_L301T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString() + 
                                                               " CstmrCd:" + CstmrCd.ToString());
        }

        /// <summary>
        /// お客様チップの削除 来店者_店内情報テーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        private void SetChipDel_L310T(string kaisyaCd, string tenpoCd, int RttCd)
        {
            // チップデータに削除フラグを立てる
            SqlTraceLog(LogDiv.SQL_START, "SetChipDel_L310T");
            var cnt = this.DbContext.VisitorChipRepository.SetUpdateChipDel_L310T(kaisyaCd, tenpoCd, RttCd);
            SqlTraceLog(LogDiv.SQL_END, "SetChipDel_L310T");
            if (cnt <= 0)
                throw new ApplicationException("DB Update Err (AC9L30323 SetChipDel_L310T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString());
        }

        /// <summary>
        /// お客様チップの削除 来店者_同伴者ステータステーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        private void SetChipDel_L301T(string kaisyaCd, string tenpoCd, int RttCd)
        {
            // チップデータに削除フラグを立てる
            SqlTraceLog(LogDiv.SQL_START, "DelMargeChip");
            var cnt = this.DbContext.VisitorChipRepository.SetUpdateChipDel_L301T(kaisyaCd, tenpoCd, RttCd);
            SqlTraceLog(LogDiv.SQL_END, "DelMargeChip");
            if (cnt <= 0)
                throw new ApplicationException("DB Update Err (AC9L30323 SetChipDel_L301T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString());
        }

        /// <summary>
        /// お客様チップの復元 来店者_店内情報テーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        private void SetChipRes_L310T(string kaisyaCd, string tenpoCd, int RttCd)
        {
            // チップデータの削除フラグを削除
            SqlTraceLog(LogDiv.SQL_START, "SetChipRes_L310T");
            var cnt = this.DbContext.VisitorChipRepository.SetUpdateChipRes_L310T(kaisyaCd, tenpoCd, RttCd);
            SqlTraceLog(LogDiv.SQL_END, "SetChipRes_L310T");
            if (cnt <= 0)
                throw new ApplicationException("DB Update Err (AC9L30323 SetChipRes_L310T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString());
        }

        /// <summary>
        /// お客様チップの復元 来店者_同伴者ステータステーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        private void SetChipRes_L301T(string kaisyaCd, string tenpoCd, int RttCd)
        {
            // チップデータの削除フラグを削除
            SqlTraceLog(LogDiv.SQL_START, "SetChipRes_L301T");
            var cnt = this.DbContext.VisitorChipRepository.SetUpdateChipRes_L301T(kaisyaCd, tenpoCd, RttCd);
            SqlTraceLog(LogDiv.SQL_END, "SetChipRes_L301T");
            if (cnt <= 0)
                throw new ApplicationException("DB Update Err (AC9L30323 SetChipRes_L301T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString());
        }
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
            switch (logdiv) {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
                    break;
            }
        }

        #endregion

        #endregion
    }
}
