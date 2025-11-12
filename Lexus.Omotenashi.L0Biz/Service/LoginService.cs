using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Util;
using System.Configuration;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// ログイン処理を行うクラス
    /// </summary>
    public class LoginService : BaseService<L0ServiceContext, L0DbAccessContext>, ILoginService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public LoginService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// ログイン種別の設定ファイルでのキー名
        /// </summary>
        private const string LOGIN_TYPE_KEY = "LoginType";

        /// <summary>
        /// ログイン種別：ATSC認証
        /// </summary>
        private const string LOGIN_TYPE_ATSC = "atsc";

        /// <summary>
        /// 会社コードの設定ファイルでのキー名
        /// </summary>
        private const string KAISYA_CODE = "KaisyaCode";

        /// <summary>
        /// 店舗コードの設定ファイルでのキー名
        /// </summary>
        private const string TENPO_CODE = "TenpoCode";

        /// <summary>
        /// ATSC認証であるか判定します。
        /// </summary>
        private bool IsAtsc
        {
            get { return ConfigurationManager.AppSettings[LOGIN_TYPE_KEY] == LOGIN_TYPE_ATSC; }
        }

        /// <summary>
        /// ブランド販売店コードに対応した会社コードを取得します。
        /// </summary>
        private string GetKaisyaCode(string dealer)
        {
            L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ServiceContext.ProgramId, this.ServiceContext.HanbaitenCd);
            Dictionary<string, object> data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("CD_KAISYA");
            foreach (string kaisyaDealer in data["CD_KAISYA"].ToString().Split(','))
            {
                var t = kaisyaDealer.Split('@');
                if (t.Length == 2 && t[1] == dealer)
                {
                    return t[0];
                }
            }
            return null;
        }

        /// <summary>
        /// 店舗コードを取得します。
        /// </summary>
        private string[] TenpoCodes
        {
            get 
            {
                L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ServiceContext.ProgramId, this.ServiceContext.HanbaitenCd);
                Dictionary<string, object> data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("CD_TENPO");

                return data["CD_TENPO"].ToString().Split(','); 
            }
        }

        /// <summary>
        /// 認証を行います。
        /// </summary>
        /// <param name="userId">ユーザID</param>
        /// <param name="password">パスワード</param>
        /// <returns>認証に成功した場合はユーザ情報を戻す。認証失敗時は null</returns>
        public UserInfo Authenticate(string userId, string password)
        {
            Log.Info("ProgramId(before login).." + this.ProgramId);
            Log.Info("UserId(before login).." + this.UserId);

            if (IsAtsc)
            {
                return AuthenticateAtsc(userId);
            }
            else
            {
                return AuthenticateDummyLogin(userId, password);
            }
        }

        /// <summary>
        /// ATSCでの認証を行います。
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        private UserInfo AuthenticateAtsc(string userId)
        {
            // ログインIDは「ユーザID@ATSC会社コード」なので、分割する。
            string[] splited = userId.Split('@');
            if (splited.Length != 2)
            {
                return null;
            }

            string kaisyaCode = GetKaisyaCode(splited[1]);
            if (kaisyaCode == null)
            {
                return null;
            }

            LoginDTO dto = this.DbContext.AtscLogin.Authenticate(splited[0], kaisyaCode);
            if (dto == null || TenpoCodes.Contains(dto.CdSyozoTen) == false)
            {
                return null;
            }

            // おもてなし-1004 y.abe 2019/06/04 START
            bool isLexus = this.ServiceContext.StoreTypeService.IsLexus(dto.CdKaisya, dto.CdSyozoTen);
            // おもてなし-1004 y.abe 2019/06/04 END

            UserInfo userInfo = new UserInfo
            {
                CdKaisya = dto.CdKaisya,
                CdSyain = dto.CdSyain,
                KjSyainMei = dto.KjSyainMei,
                CdSyozoTen = dto.CdSyozoTen,
                CdDealer = splited[1],

                // おもてなし-1004 y.abe 2019/06/04 START
                IsLexus = isLexus
                // おもてなし-1004 y.abe 2019/06/04 END

            };
            return userInfo;
        }

        /// <summary>
        /// ダミーログインでの認証を行います。
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        private UserInfo AuthenticateDummyLogin(string userId, string password)
        {
            // ログインIDは「社員コード@ディーラーコード」なので、分割する。
            string[] splited = userId.Split('@');
            if (splited.Length != 2)
            {
                return null;
            }

            LoginDTO dto = this.DbContext.DummyLogin.Authenticate(splited[0], splited[1], password);
            if (dto == null || TenpoCodes.Contains(dto.CdSyozoTen) == false)
            {
                return null;
            }

            // おもてなし-1004 y.abe 2019/06/04 START
            bool isLexus = this.ServiceContext.StoreTypeService.IsLexus(dto.CdKaisya, dto.CdSyozoTen);
            // おもてなし-1004 y.abe 2019/06/04 END


            UserInfo userInfo = new UserInfo
            {
                CdKaisya = dto.CdKaisya,
                CdSyain = dto.CdSyain,
                KjSyainMei = dto.KjSyainMei,
                CdSyozoTen = dto.CdSyozoTen,
                CdDealer = dto.CdDealer,
                CdHanbaiten = dto.CdHanbaiten,

                // おもてなし-1004 y.abe 2019/06/04 START
                IsLexus = isLexus
                // おもてなし-1004 y.abe 2019/06/04 END

            };
            return userInfo;
        }

        /// <summary>
        /// ユーザ情報を取得します。
        /// </summary>
        /// <param name="userId">ユーザID</param>
        /// <returns>ユーザ情報</returns>
        public UserInfo GetUserInfo(string userId)
        {
            Log.Info("ProgramId(after login).." + this.ProgramId);
            Log.Info("UserId(after login).." + this.UserId);

            if (IsAtsc)
            {
                return GetUserInfoAtsc(userId);
            }
            else
            {
                return GetUserInfoDummyLogin(userId);
            }
        }

        /// <summary>
        /// ATSC認証でのユーザ情報を取得します。
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        private UserInfo GetUserInfoAtsc(string userId)
        {
            // ログインIDは「ユーザID@ATSC会社コード」なので、分割する。
            string[] splited = userId.Split('@');
            if (splited.Length != 2)
            {
                return null;
            }

            string kaisyaCode = GetKaisyaCode(splited[1]);
            if (kaisyaCode == null)
            {
                return null;
            }

            LoginDTO dto = this.DbContext.AtscLogin.GetUserInfo(splited[0], kaisyaCode);
            if (dto == null || TenpoCodes.Contains(dto.CdSyozoTen) == false)
            {
                return null;
            }

            // おもてなし-1004 y.abe 2019/06/04 START
            bool isLexus = this.ServiceContext.StoreTypeService.IsLexus(dto.CdKaisya, dto.CdSyozoTen);
            // おもてなし-1004 y.abe 2019/06/04 END

            UserInfo userInfo = new UserInfo
            {
                CdKaisya = dto.CdKaisya,
                CdSyain = dto.CdSyain,
                KjSyainMei = dto.KjSyainMei,
                CdSyozoTen = dto.CdSyozoTen,
                CdDealer = splited[1],
                DdSaisinUp = dto.DdSaisinUp,

                // おもてなし-1004 y.abe 2019/06/04 START
                IsLexus = isLexus
                // おもてなし-1004 y.abe 2019/06/04 END

            };
            return userInfo;
        }

        /// <summary>
        /// ダミーログインでのユーザ情報を取得します。
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        private UserInfo GetUserInfoDummyLogin(string userId)
        {
            // ログインIDは「社員コード@ディーラーコードなので、分割する。
            string[] splited = userId.Split('@');
            if (splited.Length != 2)
            {
                return null;
            }

            LoginDTO dto = this.DbContext.DummyLogin.GetUserInfo(splited[0], splited[1]);
            if (dto == null || TenpoCodes.Contains(dto.CdSyozoTen) == false)
            {
                return null;
            }

            // おもてなし-1004 y.abe 2019/06/04 START
            bool isLexus = this.ServiceContext.StoreTypeService.IsLexus(dto.CdKaisya, dto.CdSyozoTen);
            // おもてなし-1004 y.abe 2019/06/04 END

            UserInfo userInfo = new UserInfo
            {
                CdKaisya = dto.CdKaisya,
                CdSyain = dto.CdSyain,
                KjSyainMei = dto.KjSyainMei,
                CdSyozoTen = dto.CdSyozoTen,
                CdDealer = dto.CdDealer,
                CdHanbaiten = dto.CdHanbaiten,
                // おもてなし-1004 y.abe 2019/06/04 START
                IsLexus = isLexus
                // おもてなし-1004 y.abe 2019/06/04 END

            };
            return userInfo;
        }

        /// <summary>
        /// iPhone_ログインAPIのResponseXMLの生成
        /// </summary>
        /// <param name="ret">処理結果クラスのリスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public AC9L09902ResponseXmlData CreateResponseXml(AC9L09902ResponseXmlData.RootDetail ret, DateTime rcvDate)
        {
            // Responseクラス生成
            AC9L09902ResponseXmlData response = new AC9L09902ResponseXmlData();

            // Headerクラスに値をセット
            AC9L09902ResponseXmlData.RootHead head = new AC9L09902ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラスに値をセット
            AC9L09902ResponseXmlData.RootDetail detail = new AC9L09902ResponseXmlData.RootDetail();
            detail = ret;

            // Header,Detailにセットした値をResponseに反映
            response.Head = head;
            response.Detail = detail;

            return response;
        }
    }
}