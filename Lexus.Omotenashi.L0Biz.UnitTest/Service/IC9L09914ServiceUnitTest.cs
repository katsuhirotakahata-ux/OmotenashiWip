using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.UnitTest.Util;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Services
{
    /// <summary>
    /// ふりわけくんデータ取得API
    /// </summary>
    [TestClass]
    public class IC9L09914ServiceUnitTest
    {
        private TestAppSettingsProvider _settings;

        [TestInitialize]
        public void Setup()
        {
            _settings = new TestAppSettingsProvider();
            _settings.Set("Lexus_Omotenashi_L0Biz_FURIWAKEKUN_USER_IC9L09914", "u");
            _settings.Set("Lexus_Omotenashi_L0Biz_FURIWAKEKUN_PW_IC9L09914", "p");
            _settings.Set("Lexus_Omotenashi_L0Biz_FURIWAKEKUN_API_URL_IC9L09914", "http://stub/");
            _settings.Set("Lexus_Omotenashi_L0Biz_RETRY_MAX_COUNT_IC9L09914", "2");
            _settings.Set("Lexus_Omotenashi_L0Biz_RETRY_INTERVAL_MILLISECONDS_IC9L09914", "0");
            _settings.Set("Lexus_Omotenashi_L0Biz_RETRY_TARGET_ERROR_CODES_IC9L09914", new[] { 503, 504 });
        }

        [TestMethod]
        public async Task Status200なら本文を返す()
        {
            var handler = 
        }
}
       
}
