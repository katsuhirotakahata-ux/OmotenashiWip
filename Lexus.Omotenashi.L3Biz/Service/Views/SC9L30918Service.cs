using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public class SC9L30918Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30918Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30918Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 未使用RFIDタグ情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public SC9L30918Model GetRFIDList(string cdKaisya, string cdTenpo)
        {

            SC9L30918Model model = new SC9L30918Model();

            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
                throw new ArgumentException("Argment Err (SC9L30332:GetInitParameter  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
                throw new ArgumentException("Argment Err (SC9L30332:GetInitParameter  CdTenpo)");


            List<SC9L30918_DTO> SC9L30918_DTO = this.DbContext.SC9L30918.GetRFIDList(cdKaisya, cdTenpo);

            for (int i = 0; i < SC9L30918_DTO.Count; i++)
            {

                RFIDInfo t_RFIDInfo=new RFIDInfo();
                t_RFIDInfo.tagInfo = SC9L30918_DTO[i].mj_TagInfo;

                model.RFIDTagInfo.Add(t_RFIDInfo);
            }


            return model;
        }

    }
}
