using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using OmotenashiPortalSite.DataAccess;
using OmotenashiPortalSite.Common;
using System.Web.UI;
using System.IO;

namespace OmotenashiPortalSite.BizLogic
{
    public class BL_SC9P10401
    {
        private static Logger log = Logger.GetInstance(DateTime.Now.ToString("yyyyMMdd") + ".log");

        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_SC9P10401(BaseBizLogic baseBiz)
        {
            _bbl = baseBiz;
        }

        private BaseBizLogic _bbl;

        public BaseBizLogic bbl
        {
            set { this._bbl = value; }
            get { return this._bbl; }
        }
        #endregion

        #region 画面処理
        /// <summary>
        /// お知らせ一覧を取得
        /// </summary>
        /// <returns>お知らせ一覧DT</returns>
        public DataTable GetOshiraseList(String TsutiCd)
        {
            DBA_SC9P10401 dba_SC9P10401 = new DBA_SC9P10401();
            DataTable dt = new DataTable();

            dt = dba_SC9P10401.GetOshiraseData(bbl.GetConnection, TsutiCd);

            return dt;
        }

        /// <summary>
        /// 添付ファイル名を取得
        /// </summary>
        /// <returns>お知らせ一覧DT</returns>
        public DataTable GetAttachedFilesList(String TsutiCd)
        {
            DBA_SC9P10401 dba_SC9P10401 = new DBA_SC9P10401();
            DataTable dt = new DataTable();

            dt = dba_SC9P10401.GetAttachedFile(bbl.GetConnection, TsutiCd);

            return dt;
        }

        /// <summary>
        /// 販売店一覧を取得
        /// </summary>
        /// <returns>お知らせ一覧DT</returns>
        public DataTable GetRiyoMasterList(String TsutiCd)
        {
            DBA_SC9P10401 dba_SC9P10401 = new DBA_SC9P10401();
            DataTable dt = new DataTable();

            dt = dba_SC9P10401.GetRiyoMaster(bbl.GetConnection, TsutiCd);

            return dt;
        }

        /// <summary>
        /// 通知コードの最大値を取得
        /// </summary>
        /// <returns>通知コードの最大値</returns>
        public DataTable GetMaxTutiCd()
        {
            DBA_SC9P10401 dba_SC9P10401 = new DBA_SC9P10401();
            DataTable dt = new DataTable();

            dt = dba_SC9P10401.GetMaxTutiCd(bbl.GetConnection);

            return dt;
        }

        /// <summary>
        /// 通知情報の登録
        /// </summary>
        /// <returns>通知情報の登録結果</returns>
        public Boolean InsertTVWL701T(TVWL701T pTVWL701T)
        {
            DBA_SC9P10401 dba_SC9P10401 = new DBA_SC9P10401();
            Boolean result;

            result = dba_SC9P10401.InsertTVWL701T(bbl.GetConnection, pTVWL701T);

            return result;
        }

        /// <summary>
        /// 通知情報の更新
        /// </summary>
        /// <returns>通知情報の更新結果</returns>
        public Boolean UpdateTVWL701T(TVWL701T pTVWL701T)
        {
            DBA_SC9P10401 dba_SC9P10401 = new DBA_SC9P10401();
            Boolean result;

            result = dba_SC9P10401.UpdateTVWL701T(bbl.GetConnection, pTVWL701T);

            return result;
        }

        /// <summary>
        /// 通知情報の登録
        /// </summary>
        /// <returns>通知情報の登録結果</returns>
        public Boolean InsertTVWL706T(TVWL706T pTVWL706T)
        {
            DBA_SC9P10401 dba_SC9P10401 = new DBA_SC9P10401();
            Boolean result;

            result = dba_SC9P10401.InsertTVWL706T(bbl.GetConnection, pTVWL706T);

            return result;
        }

        /// <summary>
        /// 通知情報の更新
        /// </summary>
        /// <returns>通知情報の更新結果</returns>
        public Boolean UpdateTVWL706T(TVWL706T pTVWL706T)
        {
            DBA_SC9P10401 dba_SC9P10401 = new DBA_SC9P10401();
            Boolean result;

            result = dba_SC9P10401.UpdateTVWL706T(bbl.GetConnection, pTVWL706T);

            return result;
        }

        /// <summary>
        /// 通知コードの最大値項目
        /// </summary>
        public static class MaxTutiCdKomoku
        {
            /// <summary>通知コード</summary>
            public static readonly int TUTI = 0;

        }

        /// <summary>
        /// 通知期間日時
        /// </summary>
        public static class TUTIKikanDate
        {
            /// <summary>日付</summary>
            public static readonly int HIDUKE = 0;

        }
        #endregion



    }
}