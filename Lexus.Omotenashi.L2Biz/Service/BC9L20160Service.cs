using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace Lexus.Omotenashi.L2Biz.Service
{
    internal class BC9L20160Service : BaseService<L2ServiceContext, L2DbAccessContext>, IBC9L20160Service
    {
        #region 非公開定数
        /// <summary>
        /// 未使用画像削除バッチ動作モード 0 : 確認モード
        /// </summary>
        private const string MODE_CHECK = "0";
        /// <summary>
        /// 未使用画像削除バッチ動作モード 1 : 通常モード
        /// </summary>
        private const string MODE_NORMAL = "1";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public BC9L20160Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// TVWL010Tに登録されている顔画像パスを取得する。
        /// TVWL010Tは店舗コードを保持していないため、
        /// 会社コード単位で一括取得して再利用する。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="imageRoot">画像ルートパス</param>
        /// <returns>TVWL010T登録ファイル</returns>
        public HashSet<string> GetFilesFromTVWL010T(string kaisyaCd, string imageRoot)
        {
            // TVWL010T登録ファイル取得
            HashSet<string> registeredFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            DataTable dt = DbContext.BC9L20160Repository.GetFilesFromTVWL010T(kaisyaCd);

            foreach (DataRow row in dt.Rows)
            {
                if (row[0] != DBNull.Value)
                {
                    string path = row[0].ToString().TrimStart('\\');
                    registeredFiles.Add(Path.Combine(imageRoot, path));
                }
            }

            return registeredFiles;
        }

        /// <summary>
        /// 未使用画像削除（販売店・店舗単位）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="imageRoot">画像ルートパス</param>
        /// <param name="registeredFiles">TVWL010T登録ファイル</param>
        /// <param name="processMode">動作モード</param>
        public void CleanUnusedImages(string kaisyaCd, string tenpoCd, string imageRoot, HashSet<string> registeredFiles, string processMode)
        {
            // 顔画像パス 統合サーバー（店舗まで）
            string tenpoDir = Path.Combine(imageRoot, this.ServiceContext.HanbaitenCd, kaisyaCd, tenpoCd.Trim());

            if (!Directory.Exists(tenpoDir))
            {
                Log.Info($"Not Found Directory:{tenpoDir}");
                return;
            }

            // ファイル一覧
            var filesOnDisk = GetFilesOnDisk(tenpoDir);
            if (!filesOnDisk.Any())
            {
                Log.Info($"No files: {tenpoDir}");
                return;
            }

            // 比較用の登録済み画像一覧
            // TVWL010T登録ファイル(会社単位取得)をコピー
            var allRegisteredFiles =
                new HashSet<string>(
                    registeredFiles,
                    StringComparer.OrdinalIgnoreCase);

            // TVWL226Tは店舗単位で保持されるため
            // 対象店舗分のみ取得する
            DataTable dt = DbContext.BC9L20160Repository.GetFilesFromTVWL226T(kaisyaCd, tenpoCd);

            foreach (DataRow row in dt.Rows)
            {
                if (row[0] != DBNull.Value)
                {
                    string path = row[0].ToString().TrimStart('\\');

                    // TVWL226T登録ファイル(店舗単位取得)を加え
                    allRegisteredFiles.Add(Path.Combine(imageRoot, path));
                }
            }

            // 差分抽出
            // ディスク上に存在するが
            // DBに一切登録されていない画像のみ削除対象
            var deleteTargets = filesOnDisk
                .Except(allRegisteredFiles, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!deleteTargets.Any())
            {
                Log.Info($"No delete targets: {this.ServiceContext.HanbaitenCd}/{kaisyaCd}/{tenpoCd}");
                return;
            }

            // 確認モード
            if (processMode == MODE_CHECK)
            {
                Log.Info($"CHECK MODE : delete target count={deleteTargets.Count}");

                string outputPath = ConfigurationManager.AppSettings["CheckModeOutputPath"];

                string outputFile = Path.Combine(outputPath, $"DeleteTargets_{DateTime.Now:yyyyMMddHHmmss}.txt");

                File.WriteAllLines(outputFile, deleteTargets, Encoding.UTF8);

                return;
            }

            // 通常モード
            // 画像ファイル削除
            DeleteFile(deleteTargets);

            Log.Info($"Done: hanbaitenCd={this.ServiceContext.HanbaitenCd}, kaisyaCd={kaisyaCd}, tenpoCd={tenpoCd}, deleteCount={deleteTargets.Count}");
        }

        /// <summary>
        /// ファイル一覧取得
        /// </summary>
        /// <param name="tenpoDir">顔画像パス(店舗まで)</param>
        private HashSet<string> GetFilesOnDisk(string tenpoDir)
        {
            // 統合版フォルダ構成：[Pic\Face\販売店\会社\店舗\カメラ\画像]
            // カメラフォルダ配下の画像も対象とするため
            // AllDirectoriesで再帰探索する
            return Directory
                .EnumerateFiles(tenpoDir, "*.*", SearchOption.AllDirectories)
                .Select(Path.GetFullPath)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 対象ファイル削除
        /// </summary>
        /// <param name="deleteTargets">削除対象ファイル</param>
        private void DeleteFile(List<string> deleteTargets)
        {
            foreach (var file in deleteTargets)
            {
                try
                {
                    if (File.Exists(file))
                    {
                        File.Delete(file);

                        Log.Info(
                            $"Deleted:{file}");
                    }
                    else
                    {
                        Log.Info($"File not found:{file}");
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(
                        $"Delete Failed:{file} {ex}");
                }
            }
        }
        #endregion
    }
}
