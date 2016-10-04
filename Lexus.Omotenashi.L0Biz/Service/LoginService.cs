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

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class LoginService : BaseService<L0ServiceContext, L0DbAccessContext>, ILoginService
    {
        public LoginService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        public UserInfo Authenticate(string userId, string password)
        {
            Log.Info("ProgramId(before login).." + this.ProgramId);
            Log.Info("UserId(before login).." + this.UserId);
            // ログインIDは「社員コード@ディーラーコードなので、分割する。
            string[] splited = userId.Split('@');
            if (splited.Length != 2)
            {
                return null;
            }
            LoginDTO dto = this.DbContext.DummyLogin.Authenticate(splited[0], splited[1], password);

            if (dto == null)
            {
                return null;
            }

            UserInfo userInfo = new UserInfo
            {
                CdKaisya = dto.CdKaisya,
                CdSyain = dto.CdSyain,
                KjSyainMei = dto.KjSyainMei,
                CdSyozoTen = dto.CdSyozoTen,
                CdDealer = dto.CdDealer,
            };
            return userInfo;
        }

        public UserInfo GetUserInfo(string userId)
        {
            Log.Info("ProgramId(after login).." + this.ProgramId);
            Log.Info("UserId(after login).." + this.UserId);
            // ログインIDは「社員コード@ディーラーコードなので、分割する。
            string[] splited = userId.Split('@');
            if (splited.Length != 2)
            {
                return null;
            }
            LoginDTO dto = this.DbContext.DummyLogin.GetUserInfo(splited[0], splited[1]);

            UserInfo userInfo = new UserInfo
            {
                CdKaisya = dto.CdKaisya,
                CdSyain = dto.CdSyain,
                KjSyainMei = dto.KjSyainMei,
                CdSyozoTen = dto.CdSyozoTen,
                CdDealer = dto.CdDealer,
            };
            return userInfo;
        }
    }
}
