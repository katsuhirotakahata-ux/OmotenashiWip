using System;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web.Hosting;
using Lexus.Omotenashi.Common.Util;
using Newtonsoft.Json;

namespace Lexus.Omotenashi.L0Biz.Util.Kana
{
    /// <summary>
    /// カナ変換マスタJSON読み込みヘルパ。
    /// 各 Converter から共通的に呼び出される内部ユーティリティ。
    /// </summary>
    /// <remarks>
    /// 配置場所は app.config と同じディレクトリを既定とする。
    ///   ・ASP.NET hosted        : Web.config が置かれているアプリルート（HostingEnvironment.MapPath("~/")）
    ///   ・非 hosted（バッチ等） : *.exe.config が置かれているディレクトリ
    /// AppSettings の "KanaMasterFolder" を指定した場合は、その値を優先する。
    /// </remarks>
    internal static class KanaMasterLoader
    {
        /// <summary>
        /// 配置先ディレクトリを切り替えるための AppSettings キー（任意）。
        /// </summary>
        private const string FOLDER_KEY = "KanaMasterFolder";

        /// <summary>
        /// 指定されたカナ変換マスタJSONファイルのフルパスを解決する。
        /// </summary>
        /// <param name="fileName">JSONファイル名（例: "plate_regions.json"）</param>
        /// <returns>JSONファイルのフルパス。解決不能時は null。</returns>
        internal static string ResolvePath(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return null;
            }

            string baseFolder = ResolveBaseFolder();
            if (string.IsNullOrEmpty(baseFolder))
            {
                return null;
            }

            return Path.Combine(baseFolder, fileName);
        }

        /// <summary>
        /// JSONファイルを読み込み、指定型にデシリアライズする。
        /// </summary>
        /// <typeparam name="T">デシリアライズ先の型</typeparam>
        /// <param name="fileName">JSONファイル名</param>
        /// <returns>
        /// デシリアライズ結果。
        /// ファイル無し／読み込み失敗／パース失敗の場合は null を返却し、ログを出力する。
        /// </returns>
        internal static T Load<T>(string fileName) where T : class
        {
            string path = ResolvePath(fileName);
            if (string.IsNullOrEmpty(path))
            {
                Log.Error("カナ変換マスタのパス解決に失敗しました。fileName=" + fileName);
                return null;
            }

            if (!File.Exists(path))
            {
                Log.Error("カナ変換マスタファイルが見つかりません。path=" + path);
                return null;
            }

            try
            {
                string content = File.ReadAllText(path, Encoding.UTF8);
                return JsonConvert.DeserializeObject<T>(content);
            }
            catch (Exception ex)
            {
                Log.Error("カナ変換マスタの読み込みに失敗しました。path=" + path + ", ex=" + ex.Message);
                Log.Error(ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// 配置先ディレクトリ（app.config と同じ場所）を解決する。
        /// </summary>
        /// <returns>ディレクトリパス。解決不能時は null。</returns>
        private static string ResolveBaseFolder()
        {
            // 1. AppSettings 指定があれば優先
            string configured = ConfigurationManager.AppSettings[FOLDER_KEY];
            if (!string.IsNullOrEmpty(configured))
            {
                return ResolveConfiguredFolder(configured);
            }

            // 2. ASP.NET hosted 環境では Web.config 隣（アプリルート）
            if (HostingEnvironment.IsHosted)
            {
                string mapped = HostingEnvironment.MapPath("~/");
                if (!string.IsNullOrEmpty(mapped))
                {
                    return mapped;
                }
            }

            // 3. 非 hosted 環境では *.exe.config の置かれたディレクトリ
            string configFile = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            if (!string.IsNullOrEmpty(configFile))
            {
                string dir = Path.GetDirectoryName(configFile);
                if (!string.IsNullOrEmpty(dir))
                {
                    return dir;
                }
            }

            // 4. 最終フォールバック
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        /// <summary>
        /// AppSettings で指定されたフォルダパスを解決する。
        /// "~/" 始まりは仮想パスとして MapPath で解決、それ以外は絶対/相対パスとしてそのまま使用。
        /// </summary>
        private static string ResolveConfiguredFolder(string configured)
        {
            if (configured.StartsWith("~", StringComparison.Ordinal))
            {
                if (HostingEnvironment.IsHosted)
                {
                    return HostingEnvironment.MapPath(configured);
                }
                // hosted でない場合は ~ を BaseDirectory に置換
                string trimmed = configured.TrimStart('~').TrimStart('/', '\\');
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, trimmed);
            }

            // 絶対パス／相対パスはそのまま
            if (Path.IsPathRooted(configured))
            {
                return configured;
            }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configured);
        }
    }
}
