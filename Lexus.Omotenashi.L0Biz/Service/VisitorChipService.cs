using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VisitorChip;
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

        public enum ErrCode
        {
            OK = 0,                           /* Errなし                    */
            NG = 1                            /* Errあり                    */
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
        public const string OPERATION_MERGE = "1";

        /// <summary>
        /// お客様チップ 操作区分クラス
        /// </summary>
        public static class OPERATION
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
        /// <param name="cstmrCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="operationKb"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public CopyChipResult SetCopyChip(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, decimal? chipNo, string operationKb, string areaCd = null)
        {
            // コピー及び統合結果登録クラス
            CopyChipResult res = new CopyChipResult(){};
            res.Result = (int)ErrCode.NG;

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("SetCopyChip Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}, ChipNo:{4}, operationKb:{5}"
                                    , kaisyaCd, tenpoCd, rttCd, cstmrCd, chipNo, operationKb));
            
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
                    // メインチップのチップ番号を取得
                    decimal orgChip = 1;
                    if (chipNo.HasValue)
                    {
                        orgChip = (decimal)chipNo;
                    }
                    else 
                    {
                        orgChip = DbContext.VisitorChipRepository.GetMainChipNo(kaisyaCd, tenpoCd, rttCd);
                    }

                    // コピーチップ作成
                    res = SetChipDataCopy(res, kaisyaCd, tenpoCd, rttCd, cstmrCd, orgChip);
                    res.Result = (int)ErrCode.OK;

                    break;
                case OPERATION_MERGE:     // 統合
                    // 統合する際に、エリアコードはnull許可しない
                    if (!chipNo.HasValue && string.IsNullOrEmpty(areaCd))
                        throw new ArgumentException("Argment Err (ChipNo)");

                    SetChipDataMerge(kaisyaCd, tenpoCd, areaCd, rttCd, chipNo.Value);

                    res.Result = (int)ErrCode.OK;
                    break;
                default:
                    // 設定エラー
                    throw new ArgumentException("Argment Err (oparationKb:" + operationKb + ")");
            }

            Log.Trace(string.Format("SetCopyChip End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return res;
        }

        /// <summary>
        /// コピーチップを作成する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        private CopyChipResult SetChipDataCopy(CopyChipResult res, string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, decimal chipNo)
        {
            // param String
            string param = string.Format("param: kaisyaCd:{0} tenpoCd:{1} rttCd:{2} chipNo:{3}", kaisyaCd, tenpoCd, rttCd.ToString(), chipNo.ToString());

            int chipMaxNo = 2;         /* No1はメインチップで使用のため、2から採番 */

            // チップの最大数を取得
            SqlTraceLog(LogDiv.SQL_START, "GetVisitorMaxChipNo");
            int ret = DbContext.VisitorChipRepository.GetVisitorMaxChipNo(kaisyaCd, tenpoCd, rttCd);

            if (ret != 0) {
                // チップNoが99か確認
                chipMaxNo = ret;
                if (chipMaxNo >= MAX_CHIP_NO)
                    throw new ApplicationException("Copy Chip Create Err (AC9L30322 GetVisitorMaxChipNo " + param);

                // チップNoを採番
                chipMaxNo++;
            }

            // コピーチップを作成
            SqlTraceLog(LogDiv.SQL_START, "SetChipDataCopy");
            int cnt = DbContext.VisitorChipRepository.SetChipDataCopy(kaisyaCd, tenpoCd, cstmrCd, rttCd, chipNo, chipMaxNo);
            if (cnt <= 0)
                throw new ApplicationException("DB Insert Err (AC9L30322 SetChipDataCopy " + param + " ChipMaxNo:" + chipMaxNo.ToString());

            // コピーチップNoを結果に登録
            res.CopyChipNo = chipMaxNo;

            return res;
        }

        /// <summary>
        /// コピーチップを統合する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        private void SetChipDataMerge(string kaisyaCd, string tenpoCd, string areaCd, decimal rttCd, decimal chipNo)
        {
            // チップデータに削除フラグを立てる
            SqlTraceLog(LogDiv.SQL_START, "DelMargeChip");
            if (DbContext.VisitorChipRepository.ContainsMainChip(kaisyaCd, tenpoCd, rttCd, areaCd))
            {
                // メインチップが合流してきたら、移送先にテーブルを占有しているチップのテーブル情報を引き継ぐ
                // メインチップの番号をを取得する
                decimal mainChipNo = this.DbContext.VisitorChipRepository.GetMainChipNo(kaisyaCd, tenpoCd, rttCd);
                if (mainChipNo == chipNo)
                {
                    // テーブル番号を取得する
                    string noTable = this.DbContext.VisitorChipRepository.GetVistorSameTAreaTableInfo(kaisyaCd, tenpoCd, rttCd, areaCd);
                    if (noTable != null)
                    {
                        this.ServiceContext.TenpoAreaService.SetTenpoAreaInfo(kaisyaCd, tenpoCd, rttCd, chipNo, areaCd, noTable);
                    }
                }

                // ドラッグ先にメインチップが存在する場合、ドラッグ先の子チップはすべて削除する
                int cnt = DbContext.VisitorChipRepository.SetChipDataMerge(kaisyaCd, tenpoCd, areaCd, rttCd, null);
            }
            else
            {
                // ドラッグ先にメインチップが無かったらドラッグしたチップのみ削除する
                int cnt = DbContext.VisitorChipRepository.SetChipDataMerge(kaisyaCd, tenpoCd, areaCd, rttCd, chipNo);
            }
            SqlTraceLog(LogDiv.SQL_END, "DelMargeChip");
        }

        /// <summary>
        /// お客様チップを作成、削除、復元する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="operationKb"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        public int SetVisitorChip(string kaisyaCd, string tenpoCd, string operationKb, decimal RttCd, decimal CstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("SetVisitorChip Begin. kaisyaCd:{0}, tenpoCd:{1}, operationKb:{2}, RttCd:{3}, CstmrCd:{4}"
                                    , kaisyaCd, tenpoCd, operationKb, RttCd, CstmrCd));

            var ret = (int)ErrCode.OK;
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            if (String.IsNullOrEmpty(operationKb))
                throw new ArgumentException("Argment Err (operationKb)");

            switch(operationKb){
                case OPERATION.CREATE:  //作成
                    if(!GetCountChip_L310T(kaisyaCd, tenpoCd, RttCd)){ //存在確認
                        SetChipCre_L310T(kaisyaCd, tenpoCd, RttCd, CstmrCd);
                    }
                    if (!GetCountChip_L301T(kaisyaCd, tenpoCd, CstmrCd)){ //存在確認
                        SetChipCre_L301T(kaisyaCd, tenpoCd, RttCd, CstmrCd);
                    }
                    break;
                case OPERATION.DELETE:  //削除
                    var KbDelete = "2";
                    SetUpdateChip(kaisyaCd, tenpoCd, RttCd, KbDelete);
                    break;
                case OPERATION.RESTORE: //復元
                    var KbRestore = "0";
                    SetUpdateChip(kaisyaCd, tenpoCd, RttCd, KbRestore);
                    break;
                default:
                    // 設定エラー
                    throw new ArgumentException("Argment Err (oparationKb:" + operationKb + ")");
            }

            Log.Trace(string.Format("SetVisitorChip End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }

        /// <summary>
        /// お客様チップを作成、削除、復元する（作成時の行先指定）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="operationKb"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        public int SetVisitorChip(string kaisyaCd, string tenpoCd, string operationKb, decimal RttCd, decimal CstmrCd, string tAreaCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("SetVisitorChip Begin. kaisyaCd:{0}, tenpoCd:{1}, operationKb:{2}, RttCd:{3}, CstmrCd:{4}, tAreaCd:{5}"
                                    , kaisyaCd, tenpoCd, operationKb, RttCd, CstmrCd, tAreaCd));

            var ret = (int)ErrCode.OK;
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            if (String.IsNullOrEmpty(operationKb))
                throw new ArgumentException("Argment Err (operationKb)");

            switch (operationKb)
            {
                case OPERATION.CREATE:  //作成
                    if (!GetCountChip_L310T(kaisyaCd, tenpoCd, RttCd))
                    { //存在確認
                        SetChipCre_L310T(kaisyaCd, tenpoCd, RttCd, CstmrCd, tAreaCd);
                    }
                    if (!GetCountChip_L301T(kaisyaCd, tenpoCd, CstmrCd))
                    { //存在確認
                        SetChipCre_L301T(kaisyaCd, tenpoCd, RttCd, CstmrCd);
                    }
                    break;
                case OPERATION.DELETE:  //削除
                    var KbDelete = "2";
                    SetUpdateChip(kaisyaCd, tenpoCd, RttCd, KbDelete);
                    break;
                case OPERATION.RESTORE: //復元
                    var KbRestore = "0";
                    SetUpdateChip(kaisyaCd, tenpoCd, RttCd, KbRestore);
                    break;
                default:
                    // 設定エラー
                    throw new ArgumentException("Argment Err (oparationKb:" + operationKb + ")");
            }

            Log.Trace(string.Format("SetVisitorChip End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }


        /// <summary>
        /// お客様チップ作成 来店者_店内情報テーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        private void SetChipCre_L310T(string kaisyaCd, string tenpoCd, decimal RttCd, decimal CstmrCd)
        {
            // チップデータを作成する
            var cnt = this.DbContext.VisitorChipRepository.SetCreateChip_L310T(kaisyaCd, tenpoCd, RttCd, CstmrCd);
            if (cnt <= 0)
                throw new ApplicationException("DB Insert Err (AC9L30323 SetChipCre_L310T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString() + 
                                                               " CstmrCd:" + CstmrCd.ToString());
        }

        /// <summary>
        /// お客様チップ作成 来店者_店内情報テーブル(行先指定）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        /// <param name="tAreaCd"></param>
        private void SetChipCre_L310T(string kaisyaCd, string tenpoCd, decimal RttCd, decimal CstmrCd, string tAreaCd)
        {
            // チップデータを作成する
            var cnt = this.DbContext.VisitorChipRepository.SetCreateChip_L310T(kaisyaCd, tenpoCd, RttCd, CstmrCd, tAreaCd);
            if (cnt <= 0)
                throw new ApplicationException("DB Insert Err (AC9L30323 SetChipCre_L310T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString() +
                                                               " tAreaCd:" + tAreaCd +
                                                               " CstmrCd:" + CstmrCd.ToString());
        }

        /// <summary>
        /// お客様チップの作成 来店者_同伴者ステータステーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="CstmrCd"></param>
        private void SetChipCre_L301T(string kaisyaCd, string tenpoCd, decimal RttCd, decimal CstmrCd)
        {
            // チップデータの作成を行う
            var cnt = this.DbContext.VisitorChipRepository.SetCreateChip_L301T(kaisyaCd, tenpoCd, CstmrCd);
            if (cnt <= 0)
                throw new ApplicationException("DB Insert Err (AC9L30323 SetChipCre_L301T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString() + 
                                                               " CstmrCd:" + CstmrCd.ToString());
        }

        /// <summary>
        /// お客様チップの削除/復元
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        private void SetUpdateChip(string kaisyaCd, string tenpoCd, decimal RttCd, string deleteKb)
        {
            // チップデータに削除フラグを立てる
            var cnt = this.DbContext.VisitorChipRepository.SetUpdateChip(kaisyaCd, tenpoCd, RttCd, deleteKb);
            if (cnt <= 0)
                throw new ApplicationException("DB Update Err (AC9L30323 SetChipDel_L310T " +
                                                               "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                               " tenpoCd:" + tenpoCd +
                                                               " RttCd:" + RttCd.ToString());
        }

        /// <summary>
        /// 新規確認 来店者_店内情報テーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <returns></returns>
        private bool GetCountChip_L310T(string kaisyaCd, string tenpoCd, decimal RttCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetCountChip_L310T");
            bool ret = this.DbContext.VisitorChipRepository.GetCountChip_L310T(kaisyaCd, tenpoCd, RttCd);
            return ret;
        }

        /// <summary>
        /// 新規確認 来店者_同伴者ステータステーブル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CstmrCd"></param>
        /// <returns></returns>
        private bool GetCountChip_L301T(string kaisyaCd, string tenpoCd, decimal CstmrCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetCountChip_L310T");
            bool ret = this.DbContext.VisitorChipRepository.GetCountChip_L301T(kaisyaCd, tenpoCd, CstmrCd);
            return ret;
        }


        /// <summary>
        /// コピーチップを削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipno"></param>
        /// <returns></returns>
        public int DelVisitorCopyChip(CommonParameter cp, decimal rttCd, decimal chipno) 
        { 
            Log.Trace(cp.TraceProgress("SetChipDataMerge"));
            int cnt = DbContext.VisitorChipRepository.DeleteChildChip(cp.cdKaisya, cp.cdTenpo, rttCd, chipno);
            if (cnt == 0) 
            {
                throw new ApplicationException(string.Format("CopyChip Delete Err pram=[rtt:{0}, chipno:{1}]", rttCd, chipno));
            }
            return 0;
        }

        // おもてなし-1278 add start
        /// <summary>
        /// 戻り時間変更判定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="returnDate"></param>
        /// <param name="returnTime"></param>
        /// <returns>判定結果(true:変更あり false:変更なし)</returns>
        public bool JudgeChangeReturnDate(string cdKaisya, string cdTenpo, decimal? RttCd, string returnDate, string returnTime)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");

            if (String.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            if (RttCd == null)
                throw new ArgumentException("Argument Err (RttCd)");


            VisitorReturnDateDTO dto = DbContext.VisitorChipRepository.JudgeChangeReturnDate(cdKaisya, cdTenpo, RttCd);

            if (dto.ddUmodori == returnDate && dto.tmUmodori == returnTime)
            {
                return false;
            }
            else
            {
                return true;
            }

        }
        // おもてなし-1278 add end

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
