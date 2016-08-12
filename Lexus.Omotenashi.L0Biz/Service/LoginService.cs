using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.DTO;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class LoginService : BaseService<L0ServiceContext, L0DbAccessContext>, ILoginService
    {
        public LoginService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        public LoginDTO Authenticate(string userId, string password)
        {
            // ログインIDは「社員コード@ディーラーコードなので、分割する。
            string[] splited = userId.Split('@');
            if (splited.Length != 2)
            {
                return null;
            }
            DataTable dt = this.DbContext.DummyLogin.Authenticate(splited[0], splited[1], password);
            if (dt.Rows.Count != 1)
            {
                return null;
            }
            LoginDTO dto = new LoginDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        public LoginDTO GetUserInfo(string userId)
        {
            // ログインIDは「社員コード@ディーラーコードなので、分割する。
            string[] splited = userId.Split('@');
            if (splited.Length != 2)
            {
                return null;
            }
            DataTable dt = this.DbContext.DummyLogin.GetUserInfo(splited[0], splited[1]);
            if (dt.Rows.Count != 1)
            {
                return null;
            }
            LoginDTO dto = new LoginDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }
    }
}
