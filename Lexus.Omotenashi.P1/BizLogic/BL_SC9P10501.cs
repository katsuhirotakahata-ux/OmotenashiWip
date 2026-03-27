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
    public class BL_SC9P10501
    {
        private static Logger log = Logger.GetInstance(DateTime.Now.ToString("yyyyMMdd") + ".log");

        #region 初期処理
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_SC9P10501(BaseBizLogic baseBiz)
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
        /// 更新用ファイル管理情報取得
        /// </summary>
        /// <param name="CdFile">ファイルコード</param>
        /// <returns>ファイル管理情報DT</returns>
        public DataTable GetFileUploadInfo(String CdFile)
        {
            DBA_SC9P10501 dba_FileUpload = new DBA_SC9P10501();
            DataTable dt = new DataTable();

            dt = dba_FileUpload.GetUploadData(bbl.GetConnection, CdFile);

            return dt;
        }

        /// <summary>
        /// 確認画面用送付先管理情報取得
        /// </summary>
        /// <param name="SoufuCd">送付先区分</param>
        /// <returns>送付先管理情報DT</returns>
        public DataTable GetSoufuData(String SoufuCd)
        {
            DBA_SC9P10501 dba_FileUpload = new DBA_SC9P10501();
            DataTable dt = new DataTable();

            dt = dba_FileUpload.GetSoufuData(bbl.GetConnection, SoufuCd);

            return dt;
        }

        /// <summary>
        /// 登録時のファイルコード取得
        /// </summary>
        /// <returns>送付先管理情報DT</returns>
        public String GetFileCd()
        {
            DBA_SC9P10501 dba_FileUpload = new DBA_SC9P10501();
            DataTable dt = new DataTable();

            dt = dba_FileUpload.GetMaxFileCd(bbl.GetConnection);

            String strMaxFileCd = dt.Rows[0].ItemArray[BL_SC9P10501.MaxFileCdKomoku.FILE].ToString();
            int intMaxFileCd = int.Parse(strMaxFileCd) + 1;
            String SetFileCd = intMaxFileCd.ToString("000000000");

            return SetFileCd;
        }

        /// <summary>
        /// ファイル管理情報の登録
        /// </summary>
        /// <param name="pTVWL702T">登録用情報</param>
        /// <returns>ファイル管理情報の登録結果</returns>
        public Boolean InsertTVWL702T(TVWL702T pTVWL702T)
        {
            DBA_SC9P10501 dba_FileUpload = new DBA_SC9P10501();
            Boolean result;

            result = dba_FileUpload.InsertTVWL702T(bbl.GetConnection, pTVWL702T);

            return result;
        }

        /// <summary>
        /// ファイル管理情報の更新
        /// </summary>
        /// <param name="pTVWL702T">更新用情報</param>
        /// <returns>ファイル管理情報の更新結果</returns>
        public Boolean UpdateTVWL702T(TVWL702T pTVWL702T)
        {
            DBA_SC9P10501 dba_FileUpload = new DBA_SC9P10501();
            Boolean result;

            result = dba_FileUpload.UpdateTVWL702T(bbl.GetConnection, pTVWL702T);

            return result;
        }

        /// <summary>
        /// ファイルコピー
        /// </summary>
        /// <param name="pTVWL702T">更新用情報</param>
        /// <param name="strFolder">コピー先情報</param>
        /// <returns>ファイルコピー結果</returns>
        public Boolean FileCopy(TVWL702T pTVWL702T, String strFolder)
        {
            try
            {
                String FileName = Path.GetFileName(pTVWL702T.MJ_TENPFILE);

                //サーバー上のコピー先フォルダをフロント画面に変更
                if (strFolder.Contains(CommonConstants.ConvTempFile.MASMEN) == true)
                {
                    //コピー先ディレクトリパスに「masterMaintenance」が存在した時は「website」に変換する
                    strFolder = strFolder.Replace(CommonConstants.ConvTempFile.MASMEN, CommonConstants.ConvTempFile.FRONT);
                }

                String strCopySaki = strFolder + FileName;
                String strCopyMoto = strFolder + "Temp/" + FileName;

                System.IO.File.Copy(@strCopyMoto, @strCopySaki, true);

                return true;
            }
            catch (Exception ex)
            {
                //添付ファイルコピー失敗
                log.Error(ex);
                return false;
            }
            
        }

        /// <summary>
        /// ファイル管理項目
        /// </summary>
        public static class FileKanriKomoku
        {
            /// <summary>ファイル区分</summary>
            public static readonly int KB_FILE = 0;

            /// <summary>ファイルタイトル</summary>
            public static readonly int MJ_FILETITLE = 1;

            /// <summary>添付ファイル名</summary>
            public static readonly int MJ_TENPFILE = 2;

            /// <summary>ファイル用途</summary>
            public static readonly int MJ_YOUTO = 3;

            /// <summary>送付先区分</summary>
            public static readonly int KB_SOUHU = 4;

            /// <summary>削除フラグ</summary>
            public static readonly int MJ_DELFLG = 5;

            /// <summary>受付端末フラグ</summary>
            public static readonly int UKTK_FLG = 6;

            /// <summary>AppleWatchフラグ</summary>
            public static readonly int WATCH_FLG = 7;

            /// <summary>洗車端末フラグ</summary>
            public static readonly int SENSYA_FLG = 8;
        }

        /// <summary>
        /// 送付先管理項目
        /// </summary>
        public static class SoufuKanriKomoku
        {
            /// <summary>送付先区分</summary>
            public static readonly int KB_SOUHU = 0;

            /// <summary>送付先名</summary>
            public static readonly int MJ_SOUHUNAME = 1;

            /// <summary>送付先メールアドレス</summary>
            public static readonly int MJ_SOUHUMAIL = 2;
        }

        /// <summary>
        /// ファイルコードの最大値項目
        /// </summary>
        public static class MaxFileCdKomoku
        {
            /// <summary>ファイルコード</summary>
            public static readonly int FILE = 0;

        }

        /// <summary>
        /// 新規登録時のダミー用ファイルコード
        /// </summary>
        public static class DummyFileCD
        {
            /// <summary>ファイルコード</summary>
            public static readonly String FileCd = "999999999";

        }

        #endregion
    }
}