using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class TokenService : BaseService<L0ServiceContext, L0DbAccessContext>, ITokenService
    {

        public TokenService(L0ServiceContext serviceContext)
        : base(serviceContext)
        {
        }

        /// <summary>
        /// トークン発行
        /// </summary>
        /// <param name="userId">ユーザーID</param>
        /// <param name="atscExpiration">ATSCの有効期限</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string IssueToken(string userId, string atscExpiration)
        {

            // 鍵情報を取得
            var issuer = System.Configuration.ConfigurationManager.AppSettings["JwtIssuer"];
            var audience = System.Configuration.ConfigurationManager.AppSettings["JwtAudience"];
            var certPath = System.Configuration.ConfigurationManager.AppSettings["JwtSigningCertPath"];
            var certPassword = System.Configuration.ConfigurationManager.AppSettings["JwtSigningCertPassword"];
            var expires = System.Configuration.ConfigurationManager.AppSettings["JwtExpires"];

            // 証明書を読み込む
            var cert = LoadCertificateFromFile(certPath, certPassword);

            if (!cert.HasPrivateKey) { 
                throw new Exception("Signing certificate does not have a private key.");
            }

            var now = DateTime.UtcNow;

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("atscexp", atscExpiration), // ATSC有効期限
            };

            var signingKey = new X509SecurityKey(cert);
            var creds = new SigningCredentials(signingKey, SecurityAlgorithms.RsaSha256);

            var token = new JwtSecurityToken(
                issuer: issuer, // 発行者
                audience: audience, // 対象者
                claims: claims,
                notBefore: now,
                expires: now.AddMinutes(int.Parse(expires)), // 有効期限
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private X509Certificate2 LoadCertificateFromFile(string path, string password)
        {
            // パス未指定チェック
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Certificate path is required.");
            }

            // パスにファイルが存在するかチェック
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Certificate file not found.", path);
            }

            return new X509Certificate2(
                path,
                password,
                X509KeyStorageFlags.MachineKeySet |
                X509KeyStorageFlags.PersistKeySet |
                X509KeyStorageFlags.Exportable
            );
        }
    }
}
