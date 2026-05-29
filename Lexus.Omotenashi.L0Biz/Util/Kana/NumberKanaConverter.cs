using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Util.Kana
{
    /// <summary>
    /// 数字列を1文字ずつ全角カナに変換するユーティリティ。
    /// </summary>
    /// <remarks>
    /// マスタファイル: numbers.json
    /// 入力は数値文字のみで構成された文字列を想定する（呼び出し側で制御）。
    /// 引数 Trim 後が数字以外の文字を含む場合は変換せず引数をそのまま返却する。
    /// 先頭の0は除去せず、各桁をそのままカナに変換する。
    /// 例: "0123" → "ゼロイチニサン"、"0012" → "ゼロゼロイチニ"
    /// AppDomain初回呼び出し時に一度だけ読み込みキャッシュする。
    /// JSON更新を反映するにはアプリ（IIS／バッチプロセス）の再起動が必要。
    /// </remarks>
    public static class NumberKanaConverter
    {
        /// <summary>
        /// マスタJSONファイル名
        /// </summary>
        private const string FILE_NAME = "numbers.json";

        /// <summary>
        /// マスタを表すPOCO（numbers.json のルート）
        /// </summary>
        private class NumberMaster
        {
            public string version { get; set; }
            public string description { get; set; }
            public List<NumberEntry> numbers { get; set; }
        }

        /// <summary>
        /// マスタエントリ
        /// </summary>
        private class NumberEntry
        {
            public string name { get; set; }
            public string kana { get; set; }
        }

        /// <summary>
        /// 1桁の数字 → カナ の辞書（遅延初期化＋スレッドセーフ）
        /// </summary>
        private static readonly Lazy<Dictionary<string, string>> _map =
            new Lazy<Dictionary<string, string>>(LoadMap);

        /// <summary>
        /// 数字列を1文字ずつ全角カナに変換する。
        /// </summary>
        /// <param name="value">変換対象の数字列（例: "1234", "0012"）</param>
        /// <returns>
        /// 変換後のカナ。
        /// 入力が null/空、Trim後が空、または数字以外を含む場合は引数をそのまま返却する。
        /// </returns>
        public static string Convert(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            string trimmed = value.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return value;
            }

            // 数字以外を含む場合は変換せずそのまま返却
            if (!trimmed.All(char.IsDigit))
            {
                return value;
            }

            // 1文字ずつカナに変換（先頭0も含めて全桁）
            var sb = new StringBuilder(trimmed.Length * 3);
            var map = _map.Value;
            foreach (char c in trimmed)
            {
                if (map.TryGetValue(c.ToString(), out string kana) & !string.IsNullOrEmpty(kana))
                {
                    sb.Append(kana);
                }
                else
                {
                    // マスタに該当が無い場合は文字をそのまま追加（防御的措置）
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// JSON マスタを読み込み、数字 -> カナ の辞書を構築する。
        /// 失敗時は空辞書を返却（Convert は入力素通しになる）。
        /// </summary>
        private static Dictionary<string, string> LoadMap()
        {
            var master = KanaMasterLoader.Load<NumberMaster>(FILE_NAME);
            if (master == null || master.numbers == null)
            {
                return new Dictionary<string, string>();
            }

            return master.numbers
                .Where(x => !string.IsNullOrEmpty(x.name))
                .GroupBy(x => x.name)
                .Select(g => g.First())
                .ToDictionary(x => x.name, x => x.kana ?? string.Empty);
        }
    }
}
