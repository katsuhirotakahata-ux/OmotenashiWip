using System;
using System.Collections.Generic;
using System.Data;
using OmotenashiPortalSite.DataAccess;
using OmotenashiPortalSite.Common;
using System.IO;
using Oracle.ManagedDataAccess.Client;

namespace OmotenashiPortalSite.BizLogic
{
    #region DTO
    /// <summary>
    /// 入力チェック結果保持クラス(各入力項目ごとのエラーメッセージを保持する)
    /// </summary>
    public class ValidationResultEx
    {

        public string Bunrui { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string TutiKikan { get; set; }
        public string Hanbaiten { get; set; }
        public string File { get; set; }
        public bool HasError =>
            !string.IsNullOrEmpty(Bunrui) ||
            !string.IsNullOrEmpty(Title) ||
            !string.IsNullOrEmpty(Message) ||
            !string.IsNullOrEmpty(TutiKikan) ||
            !string.IsNullOrEmpty(Hanbaiten) ||
            !string.IsNullOrEmpty(File);
    }

    /// <summary>
    /// 画面入力情報DTO
    /// </summary>
    public class NoticeEditInput
    {
        public bool IsUpdate { get; set; }
        public string NoticeId { get; set; }

        public string Bunrui { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string TutiFrom { get; set; }
        public string TutiTo { get; set; }
        public bool DeleteFlag { get; set; }

        public string UpdateUser { get; set; }
        public string UpdateApp { get; set; }

        public string TargetHanbaiten { get; set; }

        public List<NoticeFileInput> Files { get; set; }

        public NoticeEditInput()
        {
            Files = new List<NoticeFileInput>();
        }
    }

    /// <summary>
    /// 添付ファイル情報DTO
    /// </summary>
    public class NoticeFileInput
    {
        public string CdLog { get; set; }

        public string FileName { get; set; }

        public byte[] Content { get; set; }

        public bool IsExistingRow { get; set; }
    }

    /// <summary>
    /// 保存処理結果DTO
    /// </summary>
    public class SaveResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string NoticeId { get; set; }

        public static SaveResult Ok(string noticeId = "")
        {
            return new SaveResult
            {
                Success = true,
                Message = "",
                NoticeId = noticeId
            };
        }

        public static SaveResult Fail(string message)
        {
            return new SaveResult
            {
                Success = false,
                Message = message,
                NoticeId = ""
            };
        }
    }
    #endregion

    public class BL_SC9P10401
    {
        private static Logger log = Logger.GetInstance(DateTime.Now.ToString("yyyyMMdd") + ".log");
        private BaseBizLogic _bbl;

        #region
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="baseBiz"></param>
        public BL_SC9P10401(BaseBizLogic baseBiz)
        {
            _bbl = baseBiz;
        }

        public BaseBizLogic bbl
        {
            get { return _bbl; }
            set { _bbl = value; }
        }

        /// <summary>
        /// 通知コード最大値取得結果の列位置
        /// </summary>
        public static class MaxTutiCdKomoku
        {
            public static readonly int TUTI = 0;
        }

        public static class TUTIKikanDate
        {
            public static readonly int HIDUKE = 0;
        }
        #endregion

        /// <summary>
        /// 通知分類を取得する
        /// </summary>
        /// <returns>通知分類</returns>
        public DataTable GetTUTIBUN()
        {
            var dba = new DBA_SC9P10401();
            return dba.GetTUTIBUN(bbl.GetConnection);
        }

        /// <summary>
        /// お知らせ情報取得
        /// </summary>
        public DataTable GetOshiraseList(string tsutiCd)
        {
            var dba = new DBA_SC9P10401();
            return dba.GetOshiraseData(bbl.GetConnection, tsutiCd);
        }

        /// <summary>
        /// 添付ファイル一覧取得
        /// </summary>
        public DataTable GetAttachedFilesList(string tsutiCd)
        {
            var dba = new DBA_SC9P10401();
            return dba.GetAttachedFile(bbl.GetConnection, tsutiCd);
        }

        /// <summary>
        /// 販売店一覧取得
        /// </summary>
        public DataTable GetRiyoMasterList(string tsutiCd)
        {
            var dba = new DBA_SC9P10401();
            return dba.GetRiyoMaster(bbl.GetConnection, tsutiCd);
        }

        /// <summary>
        /// 登録共通処理
        /// ・新規時は通知ID採番
        /// ・TVWL701(通知情報)
        /// ・TVWL706(添付ファイル詳細)
        /// </summary>
        public SaveResult SaveNotice(NoticeEditInput input, string noticeBaseFolder)
        {
            var isUpdate = input.IsUpdate;
            var now = DateTime.Now;
            string noticeId = isUpdate ? input.NoticeId : GetNextNoticeId();

            string tempDir = Path.Combine(noticeBaseFolder, Guid.NewGuid().ToString("N"));
            string mainDir = Path.Combine(noticeBaseFolder, noticeId);

            var tempSavedFiles = new List<string>();
            var movedFiles = new List<string>();

            OracleConnection con = null;
            OracleTransaction tran = null;

            try
            {
                // 一時フォルダ作成
                if (!Directory.Exists(tempDir))
                {
                    Directory.CreateDirectory(tempDir);
                }

                // 一時フォルダへファイル保存
                foreach (var file in input.Files ?? new List<NoticeFileInput>())
                {
                    var tempPath = Path.Combine(tempDir, file.FileName);
                    File.WriteAllBytes(tempPath, file.Content);
                    tempSavedFiles.Add(tempPath);
                }

                // DBトランザクション開始
                con = bbl.GetConnection;
                con.Open();
                tran = con.BeginTransaction();

                // 通知情報保存(TVWL701T)
                var headerResult = SaveNoticeHeader(input, noticeId, isUpdate, now, con, tran);
                if (!headerResult.Success)
                {
                    tran.Rollback();
                    return headerResult;
                }

                // 添付ファイル保存(TVWL706T)
                var fileResult = SaveAttachedFiles(input, noticeId, now, con, tran);
                if (!fileResult.Success)
                {
                    tran.Rollback();
                    return fileResult;
                }

                // 本番フォルダへ移動
                if (!Directory.Exists(mainDir))
                {
                    Directory.CreateDirectory(mainDir);
                }
                foreach (var tempPath in tempSavedFiles)
                {
                    var fileName = Path.GetFileName(tempPath);
                    var destPath = Path.Combine(mainDir, fileName);

                        if (File.Exists(destPath))
                    {
                        File.Delete(destPath);
                    }

                    File.Move(tempPath, destPath);
                    movedFiles.Add(destPath);
                }

                // 全ての登録が成功した後にDBコミット
                tran.Commit();
                return SaveResult.Ok(noticeId); 
            }
            catch (Exception ex)
            {
                log.Error(ex);
                // DBロールバック
                if (tran != null) tran.Rollback();
                
                // 本番ファイル本体削除
                DeleteFiles(movedFiles);

                return SaveResult.Fail(CommonConstants.Message.MSG_010);
            }
            finally
            {
                // 一時フォルダ本体削除
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
                // トランザクション終了
                if (tran != null) tran.Dispose();
                if (con != null) con.Close();
            }
        }

        /// <summary>
        /// TVWL701(通知情報)の保存処理
        /// ・エンティティ作成
        /// ・新規登録/更新
        /// </summary>
        private SaveResult SaveNoticeHeader(NoticeEditInput input, string noticeId, bool isUpdate, DateTime now,  OracleConnection con, OracleTransaction tran)
        {
            var dba = new DBA_SC9P10401();

            var entity = new TVWL701T();
            entity.CD_TUTI = noticeId;
            entity.KB_TUTIBUN = input.Bunrui;
            entity.MJ_TUTITLE = input.Title;
            entity.MJ_TAISHOHANBAITEN = input.TargetHanbaiten;
            entity.MJ_TUTIMESSAGE = input.Message;
            entity.DD_TUTIFROM = input.TutiFrom;
            entity.DD_TUTITO = input.TutiTo;
            entity.MJ_DELFLG = input.DeleteFlag ? CommonConstants.FLG.ON : CommonConstants.FLG.OFF;
            entity.CD_KSNSYA = input.UpdateUser;
            entity.CD_KSNAPP = input.UpdateApp;
            entity.DT_KOSIN = now.ToString("yyyy/MM/dd HH:mm:ss");

            if (!isUpdate)
            {
                entity.CD_SKSISYA = input.UpdateUser;
                entity.CD_SKSIAPP = input.UpdateApp;
            }

            bool ok = isUpdate
                ? dba.UpdateTVWL701T(con, tran, entity)
                : dba.InsertTVWL701T(con, tran, entity);

            return ok
                ? SaveResult.Ok(noticeId)
                : SaveResult.Fail(CommonConstants.Message.MSG_005);
        }

        /// <summary>
        /// 添付ファイル保存処理
        /// ・TVWL706登録/更新
        /// </summary>
        private SaveResult SaveAttachedFiles(NoticeEditInput input, string noticeId, DateTime now, OracleConnection con, OracleTransaction tran)
        {
            if (input.Files == null || input.Files.Count == 0)
            {
                return SaveResult.Ok(noticeId);
            }

            var dba = new DBA_SC9P10401();

            foreach (var file in input.Files)
            {
                var entity = new TVWL706T();
                entity.CD_TUTI = noticeId;
                entity.CD_LOG = file.CdLog;
                entity.MJ_TENPFILE = "./Documents/Notice/" + noticeId + "/" + file.FileName;
                entity.CD_SKSISYA = input.UpdateUser;
                entity.CD_KSNSYA = input.UpdateUser;
                entity.CD_SKSIAPP = input.UpdateApp;
                entity.CD_KSNAPP = input.UpdateApp;
                entity.DT_KOSIN = now.ToString("yyyy/MM/dd HH:mm:ss");

                bool ok = dba.RegistrationTVWL706T(
                    con,
                    tran,
                    entity,
                    string.IsNullOrEmpty(file.CdLog));

                if (!ok)
                {
                    return SaveResult.Fail(CommonConstants.Message.MSG_010);
                }
            }

            return SaveResult.Ok(noticeId);
        }

        /// <summary>
        /// 通知IDを採番する
        /// </summary>
        private string GetNextNoticeId()
        {
            var dba = new DBA_SC9P10401();
            DataTable maxDt = dba.GetMaxTutiCd(bbl.GetConnection);

            int currentMax = 0;

            if (maxDt != null && maxDt.Rows.Count > 0)
            {
                int.TryParse(maxDt.Rows[0][MaxTutiCdKomoku.TUTI].ToString(), out currentMax);
            }

            return (currentMax + 1).ToString("000000000");
        }

        // ファイル削除　
        private void DeleteFiles(List<string> paths)
        {
            foreach (var path in paths)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }
                catch { }
            }
        }
    }
}
