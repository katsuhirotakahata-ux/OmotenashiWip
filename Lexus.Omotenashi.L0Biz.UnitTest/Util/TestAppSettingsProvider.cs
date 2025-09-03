using System;
using Lexus.Omotenashi.L0Biz.Util.Interface;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Util
{
    /// <summary>
    /// App.Config設定値取得
    /// </summary>
    public class TestAppSettingsProvider : IAppSettingsProvider
    {
        private readonly Dictionary<string, object> _values = new Dictionary<string, object>();

        public void Set(String key, object value) => _values[key] = value;
        public string GetString(string key) =>
            _values.ContainsKey(key) ? _values[key]?.ToString() : null;

		public int[] GetIntArray(string key)
		{
			return _values.ContainsKey(key) ? (int[])_values[key] : null;
		}
	}
}
