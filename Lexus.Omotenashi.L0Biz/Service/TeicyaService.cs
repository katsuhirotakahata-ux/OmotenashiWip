using System;
using System.Diagnostics;
using System.Linq;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;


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
        public decimal rttCd { get; set; }

        /// <summary>
        /// チップNo(1～99)
        /// </summary>
        public decimal chipNo { get; set; }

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
        public decimal RttCd { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal RchipNo { get; set; }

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
        public decimal CstmrCd { get; set; }

        /// <summary>
        /// 呈茶不要区分（1：不要、0：呈茶）
        /// </summary>
        public string HuyoKbn { get; set; }

        /// <summary>
        /// ドリンクID
        /// </summary>
        public string DrinkId { get; set; }
    }

    /// <summary>
    /// 呈茶実績クラス
    /// </summary>
    public class TeicyaActual
    {
        /// <summary>
        /// 呈茶実績日時
        /// </summary>
        public string dtTeicyaActual { get; set; }

        /// <summary>
        /// 呈茶情報
        /// </summary>
        public TeicyaInfo[] teicyaInfo { get; set; }
    }

    /// <summary>
    /// 呈茶情報クラス
    /// </summary>
    public class TeicyaInfo
    {
        /// <summary>
        /// ドリンク名称
        /// </summary>
        public string mjDrink;

        /// <summary>
        /// 続柄名称
        /// </summary>
        public string mjZokugara;

        /// <summary>
        /// 顧客ＩＤ
        /// </summary>
        public decimal cstmrId;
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
        public int SetSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo, bool TeicyaHuyoClear = false)
        {
            int err = (int)ErrCode.OK;
            var watch = Stopwatch.StartNew();

            Log.Trace(string.Format("Set TeicyaSijiService Begin. kaisyaCd:{0}, tenpoCd:{1}"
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

                // 呈茶不要解除
                if (TeicyaHuyoClear == true) 
                {
                    if (this.DbContext.TeicyaRepository.UpdateTeicyaHuyoCancel(kaisyaCd, tenpoCd, sevInfo[i].rttCd, now) == 0)
                        //登録0件の場合はError
                        throw new ApplicationException("DB Insert Err (SC9L30310 UpdateTeicyaHuyoCancel "
                                                            + " kaisyaCd:" + kaisyaCd
                                                            + " tenpoCd:" + tenpoCd
                                                            + " sevinfo.rttCd:" + sevInfo[i].rttCd.ToString());
                }

            }

            Log.Trace(string.Format("Set TeicyaSijiService End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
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

            int ret = this.DbContext.TeicyaRepository.UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, KbTeicyaSiji, now);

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
            int ret = this.DbContext.TeicyaRepository.InsertTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, sevInfo.instructKbn, now);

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

            Log.Trace(string.Format("Set TeicyaJisekiService Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            // 入力チェック
            IsServingResultInfo(kaisyaCd, tenpoCd, arg);

            // 設定値マスタの情報を取得
            string dbaccess = "GetSettingMaster";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            var settingMaster = this.DbContext.GetSettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03);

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
                                                        + " rttCd:"          + arg.RttCd.ToString()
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
                                                        + " rttCd:"    + arg.RttCd.ToString()
                                                        + " cstmrCd:"  + arg.CustomerInfoArray[i].CstmrCd.ToString()
                                                        + " drinkCd:"  + arg.CustomerInfoArray[i].DrinkId
                                                        + " tareaCd:"  + arg.TAreaCd
                                                        + " tableNo:"  + arg.TableNo);
                }

                // 呈茶空以外は実績を残す
                if (arg.CustomerInfoArray[i].DrinkId != null) 
                {
                    // 呈茶実績履歴を追加する
                    InsertTeicyaActualHistory(kaisyaCd, tenpoCd, arg, arg.CustomerInfoArray[i]);
                }
            }

            Log.Trace(string.Format("Set TeicyaJisekiService End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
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
                //if (String.IsNullOrEmpty(resultInfo.CustomerInfoArray[i].DrinkId))
                //{
                //    throw new ArgumentException("Argment Err (AC9L30316 DrinkId)");
                //}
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
            int ret = this.DbContext.TeicyaRepository.UpdateVisitorTenpoInfo(kaisyaCd, tenpoCd,
                sr.RttCd,sr.RchipNo, sr.TableNo, L3Constant.DB.KB_TSIJI.NONE, nextTeicyaTime, isTeicyaTime);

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
            int ret = this.DbContext.TeicyaRepository.UpdateVisitorStatus(kaisyaCd, tenpoCd,
                sr.RttCd, ci.CstmrCd, ci.HuyoKbn, ci.DrinkId);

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
            int ret = this.DbContext.TeicyaRepository.InsertTeicyaActualHistory(kaisyaCd, tenpoCd,
                sr.RttCd, ci.CstmrCd, ci.DrinkId, sr.TAreaCd, sr.TableNo);
        }

        #endregion

        #region 呈茶実績情報取得　メソッド
        /// <summary>
        /// 呈茶実績情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="getCnt"></param>
        /// <returns></returns>
        public TeicyaActual[] GetTeicyaActual(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo, int getCnt)
        {
            TeicyaActual[] data = new TeicyaActual[]
            {
                new TeicyaActual(), new TeicyaActual()
            };


            data[0].dtTeicyaActual = "12:00";
            TeicyaInfo a = new TeicyaInfo();
            a.cstmrId = 1;
            a.mjDrink = "コーヒー";
            a.mjZokugara = "本人";
            TeicyaInfo b = new TeicyaInfo();
            b.cstmrId = 2;
            b.mjDrink = "コーヒー1";
            b.mjZokugara = "お連れ様1";

            TeicyaInfo c = new TeicyaInfo();
            c.cstmrId = 3;
            c.mjDrink = "コーヒー2";
            c.mjZokugara = "お連れ様2";
            data[0].teicyaInfo = new TeicyaInfo[] {
                a , b , c
            };
            data[1].dtTeicyaActual = "11:00";

            TeicyaInfo d = new TeicyaInfo();
            d.cstmrId = 1;
            d.mjDrink = "-";
            d.mjZokugara = "本人";

            TeicyaInfo e = new TeicyaInfo();
            e.cstmrId = 2;
            e.mjDrink = "-";
            e.mjZokugara = "お連れ様1";

            TeicyaInfo f = new TeicyaInfo();
            f.cstmrId = 3;
            f.mjDrink = "オレンジ";
            f.mjZokugara = "お連れ様2";
            data[1].teicyaInfo = new TeicyaInfo[] {
                d, e , f
            };

            return data;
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
            string msg = "funcid:" + (this.ProgramId == null ? "<null>" : this.ProgramId) + ", userid:" + UserId;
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
            string msg = String.Format("{0},ErrCode={1}:Sequence Error Exception=[{2},{3},{4}]",
                                       (this.ProgramId == null ? "funcid:<null>" : this.ProgramId) + ",userid:" + UserId,
                                        errCode.ToString("D4"),
                                        ex.GetType().ToString(),
                                        ex.Message,
                                        ex.StackTrace);
            Log.Trace(msg);
        }
        #endregion
    }
}
