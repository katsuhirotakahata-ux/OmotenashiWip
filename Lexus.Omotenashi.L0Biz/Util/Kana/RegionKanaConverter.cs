using System;
using System.Collections.Generic;
using System.Linq;

namespace Lexus.Omotenashi.L0Biz.Util.Kana
{
    /// <summary>
    /// 陸支名（地名）を全角カナに変換するユーティリティ。
    /// </summary>
    /// <remarks>
    /// マスタファイル: plate_regions.json
    /// AppDomain初回呼び出し時に一度だけ読み込みキャッシュする。
    /// JSON更新を反映するにはアプリ（IIS／バッチプロセス）の再起動が必要。
    /// </remarks>
    public static class RegionKanaConverter
    {
        /// <summary>
        /// マスタJSONファイル名
        /// </summary>
        private const string FILE_NAME = "plate_regions.json";

        /// <summary>
        /// マスタを表すPOCO（plate_regions.json のルート）
        /// </summary>
        private class RegionMaster
        {
            public string version { get; set; }
            public List<RegionEntry> regions { get; set; }
        }

        /// <summary>
        /// マスタエントリ
        /// </summary>
        private class RegionEntry
        {
            public string name { get; set; }
            public string kana { get; set; }
        }

        /// <summary>
        /// 陸支名 → カナ の辞書（遅延初期化＋スレッドセーフ）
        /// </summary>
        private static readonly Lazy<Dictionary<string, string>> _map =
            new Lazy<Dictionary<string, string>>(LoadMap);

        /// <summary>
        /// 陸支名（地名）を全角カナに変換する。
        /// </summary>
        /// <param name="value">変換対象の地名（例: "札幌"）</param>
        /// <returns>
        /// 変換後のカナ。
        /// マスタに該当が無い場合や入力が null/空の場合は引数をそのまま返却する。
        /// </returns>
        public static string Convert(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            string key = value.Trim();
            if (string.IsNullOrEmpty(key))
            {
                return value;
            }

            return _map.Value.TryGetValue(key, out string kana) & !string.IsNullOrEmpty(kana) ? kana : value;
        }

        /// <summary>
        /// JSON マスタを読み込み、name -> kana の辞書を構築する。
        /// 失敗時は空辞書を返却（Convert は入力素通しになる）。
        /// </summary>
        private static Dictionary<string, string> LoadMap()
        {
            var master = KanaMasterLoader.Load<RegionMaster>(FILE_NAME);
            if (master == null || master.regions == null)
            {
                return new Dictionary<string, string>();
            }

            return master.regions
                .Where(x => !string.IsNullOrEmpty(x.name))
                .GroupBy(x => x.name)
                .Select(g => g.First())
                .ToDictionary(x => x.name, x => x.kana ?? string.Empty);
        }
    }
}
