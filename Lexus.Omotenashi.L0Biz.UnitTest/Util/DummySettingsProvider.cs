using Lexus.Omotenashi.L0Biz.Util.Interface;

namespace UnitTest.Util
{
    internal sealed class DummySettingsProvider : IAppSettingsProvider
    {
        public string GetString(string key) { return null; }
        public int[] GetIntArray(string key) { return null; }
    }
}
