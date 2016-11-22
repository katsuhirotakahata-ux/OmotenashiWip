using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Service
{

    #region 引数

    /// <summary>
    /// 呈茶指示データクラス
    /// </summary>
    public class ServingInstructInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int rttCd { get; set; }

        /// <summary>
        /// チップNo(1～99)
        /// </summary>
        public int chipNo { get; set; }

        /// <summary>
        /// 呈茶指示区分(0:取り消し 1:登録)
        /// </summary>
        public string instructKbn { get; set; }
    }

    /// <summary>
    /// 呈茶実績データクラス
    /// </summary>
    public class ServingResultInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public int RttCd { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public int RchipNo { get; set; }

        /// <summary>
        /// お客様情報配列
        /// </summary>
        public CustomerInfoArray[] CustomerInfoArray { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string TAreaCd { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        public string TableNo { get; set; }
    }

    /// <summary>
    /// お客様情報配列
    /// </summary>
    public class CustomerInfoArray
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        public int CstmrCd { get; set; }

        /// <summary>
        /// 呈茶不要区分（1：不要、0：呈茶）
        /// </summary>
        public string HuyoKbn { get; set; }

        /// <summary>
        /// ドリンクID
        /// </summary>
        public string DrinkId { get; set; }
    }

    #endregion

    public class TeicyaService : BaseService<L0ServiceContext, L0DbAccessContext>, ITeicyaService
    {

        #region 定数
        public enum ErrCode
        {
            OK = 0                            /* Errなし                    */
        }

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }


        #endregion

        #region コンストラクタ
        public TeicyaService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {

        }
        #endregion


        #region メソッド


        #region 呈茶指示登録 メソッド
        /// <summary>
        /// 呈茶指示
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <returns></returns>
        public int SetSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo)
        {
            int err = (int)ErrCode.OK;
            var watch = Stopwatch.StartNew();

            Log.Info(string.Format("Set TeicyaSijiService Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            // 必須項目チェック
            IsParameter(kaisyaCd, tenpoCd, sevInfo);

            // 現時刻取得
            DateTime now = DateTime.Now;

            //更新件数取得
            int count = sevInfo.Count<ServingInstructInfo>();

            // 更新+登録ループ開始
            for (int i = 0; i < count;i++ )
            {
                // 呈茶ステータス更新
                if (UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo[i], now) == 0)
                    //更新0件の場合はError
                    throw new ApplicationException("DB  Update Err (SC9L30310 UpdateTeicyaSiji " 
                                                        + " kaisyaCd:"            + kaisyaCd 
                                                        + " tenpoCd:"             + tenpoCd
                                                        + " sevinfo.rttCd:"       + sevInfo[i].rttCd.ToString()
                                                        + " sevinfo.chipNo:"      + sevInfo[i].chipNo.ToString()
                                                        + " sevinfo.instructKbn:" + sevInfo[i].instructKbn);

                // 呈茶指示履歴登録
                if (InsertTeicyaSiji(kaisyaCd, tenpoCd, sevInfo[i], now) == 0)
                    //登録0件の場合はError
                    throw new ApplicationException("DB  Insert Err (SC9L30310 InsertTeicyaSiji "
                                                        + " kaisyaCd:"            + kaisyaCd
                                                        + " tenpoCd:"             + tenpoCd
                                                        + " sevinfo.rttCd:"       + sevInfo[i].rttCd.ToString()
                                                        + " sevinfo.chipNo:"      + sevInfo[i].chipNo.ToString()
                                                        + " sevinfo.instructKbn:" + sevInfo[i].instructKbn);
            }

            Log.Info(string.Format("Set TeicyaSijiService End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return err;
        }


        /// <summary>
        /// 呈茶指示情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        private int UpdateTeicyaSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo sevInfo, DateTime now)
        {
            // 呈茶指示区分
            string KbTeicyaSiji = (sevInfo.instructKbn == L3Constant.DB.KB_TSIJIOPR.REGIST) ? L3Constant.DB.KB_TSIJI.DOING : L3Constant.DB.KB_TSIJI.NONE;

            string dbaccess = "UpdateTeicyaSiji";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int ret = this.DbContext.TeicyaRepository.UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, KbTeicyaSiji, now);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            return ret;
        }


        /// <summary>
        /// 呈茶指示履歴テーブルを追加する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        private int InsertTeicyaSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo sevInfo, DateTime now)
        {
            string dbaccess = "InsertTeicyaSiji";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int ret = this.DbContext.TeicyaRepository.InsertTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, sevInfo.instructKbn, now);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            return ret;
        }

        #endregion

        #region 呈茶実績登録　メソッド
        /// <summary>
        /// 呈茶実績登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        public int SetJisseki(string kaisyaCd, string tenpoCd, ServingResultInfo arg)
        {
            int err = (int)ErrCode.OK;
            var watch = Stopwatch.StartNew();

            Log.Info(string.Format("Set TeicyaJisekiService Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            // 入力チェック
            IsServingResultInfo(kaisyaCd, tenpoCd, arg);

            // 設定値マスタの情報を取得
            string dbaccess = "GetSettingMaster";
            string L03Block = "L03";  // TODO:
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            var settingMaster = this.DbContext.GetSettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L03Block);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            // 設定値マスタの情報を変数へ格納
            var nextTeicyaTime = ""; // 設定値マスタ: 次回呈茶予定までの間隔
            var isTeicyaTime = "";   // 設定値マスタ: 時間経過による呈茶必要
            for (int i = 0; i < settingMaster.Count; i++)
            {
                if (settingMaster[i].SettingCode == L3Constant.CD_SETTING.NEXT_TEICYA_TIME)
                {
                    nextTeicyaTime = settingMaster[i].SettingValue;
                }
                if (settingMaster[i].SettingCode == L3Constant.CD_SETTING.IS_TEICYA_TIME)
                {
                    isTeicyaTime = settingMaster[i].SettingValue;
                }
            }

            // 来店者_店内情報を更新する
            int count = UpdateVisitorTenpoInfo(kaisyaCd, tenpoCd, arg, nextTeicyaTime, isTeicyaTime);
            // 更新チェック
            if (count == 0)
            {
                throw new ApplicationException("DB  Update Err (AC9L30316 UpdateVisitorTenpoInfo "
                                                        + " kaisyaCd:"       + kaisyaCd
                                                        + " tenpoCd:"        + tenpoCd
                                                        + " rttCd:"          + arg.RttCd
                                                        + " tableNo:"        + arg.TableNo
                                                        + " teicyaSijiKb:"   + L3Constant.DB.KB_TSIJI.NONE
                                                        + " nextTeicyaTime:" + nextTeicyaTime
                                                        + " isTeicyaTime:"   + isTeicyaTime);
            }

            // お客様情報配列の配列長だけ実行
            for (int i = 0; i < arg.CustomerInfoArray.Length; i++)
            {
                // 来店者/同伴者ステータスを更新する
                count = UpdateVisitorStatus(kaisyaCd, tenpoCd, arg, arg.CustomerInfoArray[i]);
                // 更新チェック
                if (count == 0)
                {
                    throw new ApplicationException("DB  Update Err (AC9L30316 UpdateVisitorStatus "
                                                        + " kaisyaCd:" + kaisyaCd
                                                        + " tenpoCd:"  + tenpoCd
                                                        + " rttCd:"    + arg.RttCd
                                                        + " cstmrCd:"  + arg.CustomerInfoArray[i].CstmrCd
                                                        + " drinkCd:"  + arg.CustomerInfoArray[i].DrinkId
                                                        + " tareaCd:"  + arg.TAreaCd
                                                        + " tableNo:"  + arg.TableNo);
                }
                // 呈茶実績履歴を追加する
                InsertTeicyaActualHistory(kaisyaCd, tenpoCd, arg, arg.CustomerInfoArray[i]);
            }

            Log.Info(string.Format("Set TeicyaJisekiService End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return err;
        }

        /// <summary>
        /// 呈茶実績登録APIの入力チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="resultInfo">呈茶実績データクラス</param>
        private void IsServingResultInfo(string kaisyaCd, string tenpoCd, ServingResultInfo resultInfo)
        {
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (AC9L30316 kaisyaCd)");
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (AC9L30316 tenpoCd)");
            }
            if (resultInfo == null)
            {
                throw new ArgumentException("Argment Err (AC9L30316 ServingResultInfo)");
            }
            for (int i = 0; i < resultInfo.CustomerInfoArray.Length; i++)
            {
                if (String.IsNullOrEmpty(resultInfo.CustomerInfoArray[i].DrinkId))
                {
                    throw new ArgumentException("Argment Err (AC9L30316 DrinkId)");
                }
                if (String.IsNullOrEmpty(resultInfo.CustomerInfoArray[i].HuyoKbn))
                {
                    throw new ArgumentException("Argment Err (AC9L30316 HuyoKbn)");
                }
            }
        }

        /// <summary>
        /// 来店者_店内情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sr"></param>
        /// <param name="nextTeicyaTime"></param>
        /// <param name="isTeicyaTime"></param>
        /// <returns></returns>
        private int UpdateVisitorTenpoInfo(string kaisyaCd, string tenpoCd, 
            ServingResultInfo sr, string nextTeicyaTime, string isTeicyaTime)
        {
            string dbaccess = "UpdateVisitorTenpoInfo";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int ret = this.DbContext.TeicyaRepository.UpdateVisitorTenpoInfo(kaisyaCd, tenpoCd,
                sr.RttCd, sr.TableNo, L3Constant.DB.KB_TSIJI.NONE, nextTeicyaTime, isTeicyaTime);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            return ret;
        }

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sr"></param>
        /// <param name="ci"></param>
        /// <returns></returns>
        private int UpdateVisitorStatus(string kaisyaCd, string tenpoCd, 
            ServingResultInfo sr, CustomerInfoArray ci)
        {
            string dbaccess = "UpdateVisitorStatus";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int ret = this.DbContext.TeicyaRepository.UpdateVisitorStatus(kaisyaCd, tenpoCd,
                sr.RttCd, ci.CstmrCd, ci.HuyoKbn, ci.DrinkId);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            return ret;
        }

        /// <summary>
        /// 呈茶実績履歴テーブルを追加する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sr"></param>
        /// <param name="ci"></param>
        private void InsertTeicyaActualHistory(string kaisyaCd, string tenpoCd, ServingResultInfo sr, CustomerInfoArray ci)
        {
            string dbaccess = "InsertTeicyaActualHistory";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int ret = this.DbContext.TeicyaRepository.InsertTeicyaActualHistory(kaisyaCd, tenpoCd,
                sr.RttCd, ci.CstmrCd, ci.DrinkId, sr.TAreaCd, sr.TableNo);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);
        }

        #endregion

        /// <summary>
        /// 必須項目のチェック
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="oparationKb"></param>
        private void IsParameter(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo)
        {
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30310 kaisyaCd)");
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30310 tenpoCd)");
            }

            if (sevInfo == null || checkSev(sevInfo))
            {
                throw new ArgumentException("Argment Err (SC9L30310 sevInfo)");
            }
        }

        /// <summary>
        /// 呈茶指示データクラスNULLチェック
        /// </summary>
        /// <param name="sevInfo"></param>
        /// <returns></returns>
        private bool checkSev(ServingInstructInfo[] sevInfo)
        {
            // チェックフラグ
            bool flag = false;
            try
            {
                // ループ開始
                for (int i = 0; i < sevInfo.Count<ServingInstructInfo>(); i++)
                {
                    if (UtilIsNullOrEmpty(sevInfo[i].instructKbn))
                    {
                        flag = true;
                        break;
                    }
                }
                return flag;
            }
            catch (Exception)
            {
                return false;
            }
        }


        /// <summary>
        /// Null、空文字チェック
        /// </summary>
        /// <param name="str">対象文字列</param>
        /// <param name="isTrim">対象文字列をトリムしてからチェックするかどうか</param>
        /// <returns>Null、空文字の場合：true／それ以外：false</returns>
        public static bool UtilIsNullOrEmpty(string str, bool isTrim = false)
        {
            var target = str;
            if (target == null)
            {
                return true;
            }

            if (isTrim)
            {
                target = target.Trim();
            }
            return (target == string.Empty);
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

        /// <summary>
        /// 例外ログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="errCode"></param>
        /// <param name="sqlName"></param>
        /// <param name="ex"></param>
        private void ExceptionErrLog(int errCode, string sqlName, Exception ex)
        {
            // 例外発生時のログ
            string msg = String.Format("{0},ErrCode={1}:シーケンスチェックエラー,例外=[{2},{3},{4}]",
                                       (this.ProgramId == null ? "機能ID:<null>" : this.ProgramId) + ", ユーザID:" + UserId,
                                        errCode.ToString("D4"),
                                        ex.GetType().ToString(),
                                        ex.Message,
                                        ex.StackTrace);
            Log.Trace(msg);
        }
        #endregion
    }
}
