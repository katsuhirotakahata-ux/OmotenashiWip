using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin;
using Owin;
using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using static Lexus.Omotenashi.L0Biz.Models.StartupModel;

[assembly: OwinStartup(typeof(Lexus.Omotenashi.L3Web.Startup))]

namespace Lexus.Omotenashi.L3Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }

        /// <summary>
        /// ATSCトークン有効期限切れ(エラーコード)
        /// </summary>
        private const string ATSC_TOKEN_ERROR = "9991";

        /// <summary>
        /// 独自トークン有効期限切れ(エラーコード)
        /// </summary>
        private const string CUSTOM_TOKEN_ERROR = "9992";

        public void ConfigureAuth(IAppBuilder app)
        {
            // まずJWTの検証は全体に登録しておく（ただし後段で対象パスだけ必須化）
            var issuer = ConfigurationManager.AppSettings["JwtIssuer"];
            var audience = ConfigurationManager.AppSettings["JwtAudience"];
            var certPath = ConfigurationManager.AppSettings["JwtSigningCertPath"];
            var certPassword = ConfigurationManager.AppSettings["JwtSigningCertPassword"];

            var cert = new X509Certificate2(
                certPath,
                certPassword,
                X509KeyStorageFlags.MachineKeySet |
                X509KeyStorageFlags.PersistKeySet);

            var signingKey = new X509SecurityKey(cert);

            // 対象パスだけ「必須化」して401を返す
            app.Use(async (ctx, next) =>
            {
                // WebService 配下だけJWT必須にする
                var path = (ctx.Request.Path.Value ?? "").ToLowerInvariant();
                var isWebService = path.StartsWith("/webservice/");

                if (!isWebService)
                {
                    await next();
                    return;
                }

                var soapActionHeader = ctx.Request.Headers["SOAPAction"];

                string idFunction = null;

                if (!string.IsNullOrEmpty(soapActionHeader))
                {
                    try
                    {
                        var uri = new Uri(soapActionHeader);
                        idFunction = uri.Segments.Last().Trim('/');
                    }
                    catch (UriFormatException)
                    {
                        // 万一ヘッダが URI として不正な場合は文字列操作で取得
                        var parts = soapActionHeader.Split('/');
                        idFunction = parts.LastOrDefault()?.Trim();
                    }
                }

                // iPhoneから呼び出されるAPI
                var jwtRequiredApisSetting = ConfigurationManager.AppSettings["JwtRequiredApis"] ?? "";

                var jwtRequiredApis = jwtRequiredApisSetting
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .ToArray();

                if (!jwtRequiredApis.Contains(idFunction))
                {
                    await next();
                    return;
                }

                // Authorization ヘッダから直接取得
                var authHeader = ctx.Request.Headers.Get("Authorization");
                string token = null;

                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    token = authHeader.Substring("Bearer ".Length).Trim();
                }

                if (string.IsNullOrEmpty(token))
                {
                    ctx.Response.StatusCode = 401; // トークンなし
                    return;
                }

                // JwtSecurityTokenHandler で検証
                var handler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtToken;
                try
                {
                    var principal = handler.ValidateToken(token, new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = signingKey,
                        ValidateIssuer = true,
                        ValidIssuer = issuer,
                        ValidateAudience = true,
                        ValidAudience = audience,
                        ValidateLifetime = false,
                    }, out var validatedToken);

                    jwtToken = (JwtSecurityToken)validatedToken;
                }
                catch (SecurityTokenInvalidIssuerException)
                {
                    ctx.Response.StatusCode = 403; // Issuer 不正
                    return;
                }
                catch (SecurityTokenInvalidSignatureException)
                {
                    ctx.Response.StatusCode = 403; // 署名不正
                    return;
                }
                catch
                {
                    ctx.Response.StatusCode = 400; // その他エラー
                    return;
                }

                // ATSCトークンの有効期限チェック(日本時間JST)
                var atscExpClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "atscexp")?.Value;
                if (!string.IsNullOrEmpty(atscExpClaim))
                {
                    if (DateTime.TryParse(atscExpClaim, out DateTime atscExpOffset))
                    {
                        // UTC → 日本時間に変換
                        var jst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
                        var atscExpJst = TimeZoneInfo.ConvertTime(atscExpOffset, jst);

                        // 有効期限を24時間延長
                        atscExpJst = atscExpJst.AddHours(24);

                        if (DateTime.Now > atscExpJst)
                        {
                            ctx.Response.StatusCode = 200;
                            ctx.Response.ContentType = "text/xml; charset=utf-8";

                            var resData = CreateResponseXml(idFunction, ATSC_TOKEN_ERROR, string.Empty, string.Empty);

                            // ATSC有効期限切れ
                            var bytes = SerializeToXmlUtf8(resData);
                            await ctx.Response.WriteAsync(Encoding.UTF8.GetString(bytes));
                            return;
                        }
                    }
                    else
                    {
                        // atscexp が不正なら無効
                        ctx.Response.StatusCode = 112;
                        return;
                    }
                }

                // 独自トークンの有効期限チェック(日本時間JST)
                var expClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp)?.Value;
                if (!string.IsNullOrEmpty(expClaim))
                {
                    var expUnix = long.Parse(expClaim.ToString());
                    var expUtc = DateTimeOffset.FromUnixTimeSeconds(expUnix).UtcDateTime;

                    var jst = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
                    var expJst = TimeZoneInfo.ConvertTime(expUtc, jst);

                    if (DateTime.Now > expJst)
                    {
                        ctx.Response.StatusCode = 200;
                        ctx.Response.ContentType = "text/xml; charset=utf-8";

                        var subClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;

                        // レスポンス用XML作成
                        var resData = CreateResponseXml(idFunction, CUSTOM_TOKEN_ERROR, atscExpClaim, subClaim);
                        var bytes = SerializeToXmlUtf8(resData);
                        await ctx.Response.WriteAsync(Encoding.UTF8.GetString(bytes));
                        return;
                    }
                }

                // 認証済みなら次へ（ASMXハンドラへ）
                await next();
            });
        }

        private StartupResponseXmlData CreateResponseXml(string idFunction, string resultCode, string atscExpClaim, string userId)
        {
            // サービス初期化
            var l0ServiceContext = new L0ServiceContext(idFunction);
            var startupService = new StartupService(l0ServiceContext);
            // ResponseXML生成

            StartupResponseXmlData resData = new StartupResponseXmlData();
            DateTime rcvTime = DateTime.Now;
            StartupResponseXmlData.RootDetail detail = null;

            resData.Head = new StartupResponseXmlData.RootHead
            {
                ReceivedDate = rcvTime.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // ATSCトークン有効期限切れ
            if (ATSC_TOKEN_ERROR == resultCode)
            {
                detail = new StartupResponseXmlData.RootDetail
                {
                    ResultCode = ATSC_TOKEN_ERROR,
                };

                // 独自トークン有効期限切れ
            }
            else
            {
                Log.Info("独自トークン再発行");
                // 独自トークン再発行
                var token = l0ServiceContext.TokenService.IssueToken(idFunction, atscExpClaim);

                // クッキー再発行(WebView用)
                var cookies = l0ServiceContext.IphoneCookiesService.SetCookies(userId);

                detail = new StartupResponseXmlData.RootDetail
                {
                    ResultCode = resultCode,
                    Token = token,
                    Cookies = cookies
                };
            }

            resData = startupService.CreateResponseXml(detail, rcvTime);
            return resData;
        }

        private byte[] SerializeToXmlUtf8<T>(T obj)
        {
            var serializer = new XmlSerializer(typeof(T));

            using (var ms = new MemoryStream())
            {
                var settings = new XmlWriterSettings
                {
                    Encoding = Encoding.UTF8,
                    Indent = true,
                    OmitXmlDeclaration = false
                };

                using (var writer = XmlWriter.Create(ms, settings))
                {
                    serializer.Serialize(writer, obj);
                }

                return ms.ToArray();
            }
        }
    }
}
