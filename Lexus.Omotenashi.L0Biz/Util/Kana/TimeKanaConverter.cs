using System;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Util.Kana
{
    /// <summary>
    /// 月／日／時／分の単位文字列を全角カナに変換するユーティリティ。
    /// </summary>
    /// <remarks>
    /// マスタファイル: times.json
    /// 入力は "nn月" / "nn日" / "nn時" / "nn分" の単一トークン形式（nn は2桁ゼロ詰め）。
    /// 例: "01月" → "イチガツ"、"00時" → "レイジ"
    /// 複合文字列（例: "1月15日"）は呼び出し側で分解して渡すこと。
    /// AppDomain初回呼び出し時に一度だけ読み込みキャッシュする。
    /// JSON更新を反映するにはアプリ（IIS／バッチプロセス）の再起動が必要。
    /// </remarks>
    public static class TimeKanaConverter
    {
        /// <summary>
        /// マスタJSONファイル名
        /// </summary>
        private const string FILE_NAME = "times.json";

        /// <summary>
        /// マスタを表すPOCO（times.json のルート）
        /// </summary>
        private class TimeMaster
        {
            public string version { get; set; }
            public string description { get; set; }
            public List<TimeEntry> months { get; set; }
            public List<TimeEntry> days { get; set; }
            public List<TimeEntry> hours { get; set; }
            public List<TimeEntry> minutes { get; set; }
        }

        /// <summary>
        /// マスタエントリ
        /// </summary>
        private class TimeEntry
        {
            public string name { get; set; }
            public string kana { get; set; }
        }

        /// <summary>
        /// 月/日/時/分 を統合した name -> kana 辞書（遅延初期化＋スレッドセーフ）
        /// </summary>
        private static readonly Lazy<Dictionary<string, string>> _map =
            new Lazy<Dictionary<string, string>>(LoadMap);

        /// <summary>
        /// 月／日／時／分の単位文字列を全角カナに変換する。
        /// </summary>
        /// <param name="value">変換対象（例: "01月", "15日", "09時", "30分"）</param>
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

            string key = StripLeadingZero(value.Trim());
            if (string.IsNullOrEmpty(key))
            {
                return value;
            }

            return _map.Value.TryGetValue(key, out string kana) & !string.IsNullOrEmpty(kana) ? kana: value;

        }

        /// <summary>
        /// "nn" 形式入力に対する1桁目の0除去。
        /// 先頭が '0' で、かつ2文字目が数字の場合のみ先頭1文字を除去する。
        /// </summary>
        /// <example>
        ///   "01月" → "1月"
        ///   "10月" → "10月"（先頭が0でない）
        ///   "00時" → "0時"（次の桁も数字なので1桁目のみ除去）
        ///   "0時"  → "0時"（次が数字でないので除去しない）
        /// </example>
        private static string StripLeadingZero(string s)
        {
            if (s.Length >= 2 && s[0] == '0' && char.IsDigit(s[1]))
            {
                return s.Substring(1);
            }
            return s;
        }

        /// <summary>
        /// JSON マスタを読み込み、月/日/時/分 を統合した辞書を構築する。
        /// 失敗時は空辞書を返却（Convert は入力素通しになる）。
        /// </summary>
        private static Dictionary<string, string> LoadMap()
        {
            var dict = new Dictionary<string, string>();

            var master = KanaMasterLoader.Load<TimeMaster>(FILE_NAME);
            if (master == null)
            {
                return dict;
            }

            AddEntries(dict, master.months);
            AddEntries(dict, master.days);
            AddEntries(dict, master.hours);
            AddEntries(dict, master.minutes);

            return dict;
        }

        /// <summary>
        /// エントリリストを辞書に追加する（重複キーは先勝ちで無視）。
        /// </summary>
        private static void AddEntries(Dictionary<string, string> dict, List<TimeEntry> entries)
        {
            if (entries == null)
            {
                return;
            }

            foreach (var entry in entries)
            {
                if (string.IsNullOrEmpty(entry.name) || dict.ContainsKey(entry.name))
                {
                    continue;
                }
                dict[entry.name] = entry.kana ?? string.Empty;
            }
        }
    }
}
