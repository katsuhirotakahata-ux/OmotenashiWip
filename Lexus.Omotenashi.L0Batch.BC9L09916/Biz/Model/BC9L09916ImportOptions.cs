using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Lexus.Omotenashi.BC9L09916Common.BatchException;
using Lexus.Omotenashi.BC9L09916Common.Constant;

namespace Lexus.Omotenashi.BC9L09916Biz.Models
{
	/// <summary>
	/// 定期取込バッチの引数オプション
	/// </summary>
	public sealed class BC9L09916ImportOptions
	{
		/// <summary>
		/// 販売店 (--dlr)
		/// </summary>
		public string[] Dlr { get; private set; } = new string[0];

		/// <summary>
		/// テーブルID (--tbl)
		/// </summary>
		public string[] Tbl { get; private set; } = new string[0];

		/// <summary>
		/// 絶対時間 (--abs)
		/// </summary>
		public DateTime? Abs { get; private set; }

		/// <summary>
		/// 相対時間フラグ (--rel)
		/// </summary>
		public string Rel { get; private set; }

		/// <summary>
		/// 販売店グループコード (--dlrg)。
		/// </summary>
		public string[] Dlrg { get; private set; } = new string[0];

		/// <summary>
		/// テーブルグループコード (--tblg)
		/// </summary>
		public string[] Tblg { get; private set; } = new string[0];

		/// <summary>
		/// コマンドライン引数から生成
		/// </summary>
		public static BC9L09916ImportOptions FromArgs(string[] args)
		{
			var optionMap = ParseArgs(args);

			return new BC9L09916ImportOptions
			{
				Dlr = GetList(optionMap, "dlr"),
				Tbl = GetList(optionMap, "tbl"),
				Dlrg = GetList(optionMap, "dlrg"),
				Tblg = GetList(optionMap, "tblg"),
				Rel = GetRaw(optionMap, "rel"),
				Abs = ParseAbsOrThrow(optionMap)
			};
		}

		/// <summary>
		/// パラメータ値取得
		/// </summary>
		private static Dictionary<string, List<string>> ParseArgs(string[] args)
		{
			var optionMap = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < args.Length; i++)
			{
				var argumentToken = args[i];
				if (!argumentToken.StartsWith("-")) continue;

				argumentToken = argumentToken.TrimStart('-');
				string optionName;
				string optionValue = null;

				int equalIndex = argumentToken.IndexOf('=');
				if (equalIndex >= 0)
				{
					optionName = argumentToken.Substring(0, equalIndex);
					optionValue = argumentToken.Substring(equalIndex + 1);
				}
				else
				{
					optionName = argumentToken;
					if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
						optionValue = args[++i];
				}

				List<string> values;
				if (!optionMap.TryGetValue(optionName, out values))
					optionMap[optionName] = values = new List<string>();
				values.Add(optionValue);
			}
			return optionMap;
		}

		/// <summary>
		/// 指定オプションの値を配列に整形して取得。
		/// 販売店やグループなどの複数指定に対応
		/// </summary>
		private static string[] GetList(Dictionary<string, List<string>> optionMap, string optionName)
		{
			List<string> rawValues;
			if (!optionMap.TryGetValue(optionName, out rawValues)) return new string[0];

			var orderedDistinctValues = new List<string>();
			var seenValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			foreach (var raw in rawValues)
			{
				if (string.IsNullOrEmpty(raw)) continue;
				var splitValues = raw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
									 .Select(s => s.Trim())
									 .Where(s => s.Length > 0);
				foreach (var value in splitValues)
					if (seenValues.Add(value)) orderedDistinctValues.Add(value);
			}
			return orderedDistinctValues.ToArray();
		}

		/// <summary>
		/// 指定オプションの値を取得
		/// </summary>
		private static string GetRaw(Dictionary<string, List<string>> optionMap, string optionName)
		{
			List<string> values;
			if (!optionMap.TryGetValue(optionName, out values) || values.Count == 0) return null;
			var lastValue = values[values.Count - 1];
			return string.IsNullOrWhiteSpace(lastValue) ? null : lastValue;
		}

		/// <summary>
		/// 絶対時間フォーマットチェック
		/// </summary>
		private static DateTime? ParseAbsOrThrow(Dictionary<string, List<string>> optionMap)
		{
			const string UnifiedErrorMessage = "絶対時間フォーマット不正";

			List<string> absValues;
			if (!optionMap.TryGetValue("abs", out absValues) || absValues.Count == 0)
				return null;

			var rawAbsValue = absValues[absValues.Count - 1];

			if (string.IsNullOrWhiteSpace(rawAbsValue))
				throw new Exception(UnifiedErrorMessage);

			const string AcceptedFormat = "yyyy-MM-ddTHH:mm:ss";

			DateTime parsedDateTime;
			var parseResult = DateTime.TryParseExact(
				rawAbsValue,
				AcceptedFormat,
				CultureInfo.InvariantCulture,
				DateTimeStyles.AssumeLocal,
				out parsedDateTime
			);

			if (parseResult) return parsedDateTime;

			throw new BC9L09916Exception(Constant.EXIT_CODE.PARAM_FORMAT_ERR, "絶対時間フォーマット不正");
		}

	}
}
