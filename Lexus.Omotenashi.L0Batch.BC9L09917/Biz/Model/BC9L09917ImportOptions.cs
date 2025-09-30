using System;
using System.Collections.Generic;
using System.Linq;

namespace Lexus.Omotenashi.BC9L09917Biz.Models
{
	/// <summary>
	/// 並列実行バッチの引数オプション
	/// </summary>
	public sealed class BC9L09917ImportOptions
	{
		/// <summary>
		/// 販売店 (--dlr)
		/// </summary>
		public string[] Dlr { get; private set; } = new string[0];

		/// <summary>
		/// 機能ID (--funcid)
		/// </summary>
		public string[] FuncId { get; private set; } = new string[0];

		/// <summary>
		/// 販売店グループコード (--dlrg)
		/// </summary>
		public string[] Dlrg { get; private set; } = new string[0];

		/// <summary>
		/// 機能IDグループコード (--funcidg)
		/// </summary>
		public string[] FuncIdg { get; private set; } = new string[0];

		/// <summary>
		/// コマンドライン引数から生成
		/// </summary>
		public static BC9L09917ImportOptions FromArgs(string[] args)
		{
			var optionMap = ParseArgs(args);

			return new BC9L09917ImportOptions
			{
				Dlr = GetList(optionMap, "dlr"),
				FuncId = GetList(optionMap, "funcid"),
				Dlrg = GetList(optionMap, "dlrg"),
				FuncIdg = GetList(optionMap, "funcidg"),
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
		/// 指定オプションの値を配列に整形して取得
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
	}
}
