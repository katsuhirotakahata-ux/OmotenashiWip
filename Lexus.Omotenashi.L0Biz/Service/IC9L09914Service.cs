using System;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util.Interface;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Lexus.Omotenashi.Common.Util;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// ふりわけくんデータ取得API
    /// </summary>
    public class IC9L09914Service : IIC9L09914Service
    {
        private readonly HttpClient _http;
        private readonly IAppSettingsProvider _settings;
        private static readonly JToken nullToken = JToken.Parse("null");

        // ふりわけくんレスポンスステータスコード
        private static class StatusCodes
        {
            public const int OK = 200;
            public const int TruncateRecord = 299;
            public const int NotFound = 404;
            public const int InternalServerError = 500;
        }

        // Configの設定値
        private class ServiceConfig
        {
            public string User { get; set; }
            public string Password { get; set; }
            public string ApiUrl { get; set; }
            public int[] RetryErrorCodes { get; set; }
            public int MaxRetry { get; set; }
            public int IntervalMs { get; set; }
        }

        // インスタンスの初期化
        public IC9L09914Service(IAppSettingsProvider settings, HttpClient http = null)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            _settings = settings ?? throw new ArgumentException(nameof(settings));
            _http = http ?? new HttpClient();
        }

        // メイン処理
        public async Task<IC9L09914ResponseModel> ExecuteAsync(IC9L09914RequestModel request)
        {
            try
            {
                ValidateRequest(request);

                Log.Info(string.Format("ふりわけくんデータ取得API：Start"));
                Log.Trace(string.Format("ふりわけくんAPIで実行するSQL：" + request.Sql));
                var cfg = LoadSettings();
                var content = CreateRequestContent(request,cfg);
                var req = new HttpRequestMessage(HttpMethod.Post, cfg.ApiUrl) { Content = content };
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                for (int attempt = 0; ; attempt++)
                {
                    var res = await _http.SendAsync(req);
                    var result = await HandleResponse(res);

                    if (result.StatusCode == StatusCodes.OK)
                    {
                        Log.Info(string.Format("正常レスポンス"));
                        return result;
                    }

                    if (result.StatusCode == StatusCodes.TruncateRecord)
                    {
                        Log.Info("結果セット行数超過");
                        return result;
                    }

                    if (result.StatusCode == StatusCodes.NotFound)
                    {
                        Log.Error("無効なリクエスト先");
                        return new IC9L09914ResponseModel { StatusCode = StatusCodes.NotFound, Data = null };
                    }

                    if (cfg.RetryErrorCodes.Contains(result.StatusCode))
                    {
                        if (attempt >= cfg.MaxRetry)
                        {
                            Log.Error("ふりわけくんAPIリトライ回数到達エラー");
                            return new IC9L09914ResponseModel { StatusCode = StatusCodes.InternalServerError, Data = null };
                        }
                        await Task.Delay(cfg.IntervalMs);
                        continue;
                    }
                    Log.Error("ふりわけくんAPIサーバーエラー：" + result.Data);
                    Log.Info(string.Format("ふりわけくんデータ取得API：End."));
                    return result;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                Log.Info(string.Format("ふりわけくんデータ取得API：End."));
                return new IC9L09914ResponseModel
                {
                    StatusCode = StatusCodes.InternalServerError,
                    Data = ex.GetType().FullName + ":" + ex.Message
                };
            }
        }

        #region Private Helpers

        // 引数のバリデーションチェック
        private void ValidateRequest(IC9L09914RequestModel request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Sql) ||
                string.IsNullOrWhiteSpace(request.CdHanbaiten))
            {
                throw new Exception("API引数不正");
            }
        }

        // Configの設定値取得
        private ServiceConfig LoadSettings()
        {
            string user = ConfigurationManager.AppSettings["Lexus_Omotenashi_L0Biz_FURIWAKEKUN_USER_IC9L09914"];
            string pw = ConfigurationManager.AppSettings["Lexus_Omotenashi_L0Biz_FURIWAKEKUN_PW_IC9L09914"];
            string apiUrl = ConfigurationManager.AppSettings["Lexus_Omotenashi_L0Biz_FURIWAKEKUN_API_URL_IC9L09914"];
            int[] retryCodes = ConfigurationManager.AppSettings["Lexus_Omotenashi_L0Biz_RETRY_TARGET_ERROR_CODES_IC9L09914"]
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.Parse(s.Trim()))
                .ToArray();
            string retryMaxCount = ConfigurationManager.AppSettings["Lexus_Omotenashi_L0Biz_RETRY_MAX_COUNT_IC9L09914"];
            string retryInterval = ConfigurationManager.AppSettings["Lexus_Omotenashi_L0Biz_RETRY_INTERVAL_MILLISECONDS_IC9L09914"];

            if (string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(pw) ||
                string.IsNullOrWhiteSpace(apiUrl) ||
                string.IsNullOrWhiteSpace(retryInterval) ||
                retryCodes == null || retryCodes.Length == 0)
            {
                throw new Exception("ふりわけくんデータ取得API：Config不正");
            }

            int maxRetry = int.TryParse(retryMaxCount, out var m) && m > 0 ? m : 0;
            int intervalMs = int.TryParse(retryInterval, out var ms) && ms > 0 ? ms : 0;

            return new ServiceConfig
            {
                User = user,
                Password = pw,
                ApiUrl = apiUrl,
                RetryErrorCodes = retryCodes,
                MaxRetry = maxRetry,
                IntervalMs = intervalMs
            };
        }

        // リクエスト作成
		private HttpContent CreateRequestContent(IC9L09914RequestModel request,ServiceConfig cfg)
        {
            var form = new Dictionary<string, string>
            {
                ["furiwakekun_dest"] = request.CdHanbaiten,
                ["furiwakekun_user"] = cfg.User,
                ["furiwakekun_pw"] = cfg.Password,
                ["sql"] = request.Sql,
            };

            return new FormUrlEncodedContent(form);
        }

        // レスポンス作成
        private async Task<IC9L09914ResponseModel> HandleResponse(HttpResponseMessage res)
        {
            var resCode = (int)res.StatusCode;
            var text = await res.Content.ReadAsStringAsync();
            var data = text;

            return new IC9L09914ResponseModel
            {
                StatusCode = resCode,
                Data = data
            };
        }
        #endregion
    }
}