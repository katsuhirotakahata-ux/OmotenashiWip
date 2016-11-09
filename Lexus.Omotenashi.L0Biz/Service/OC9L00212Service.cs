using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class OC9L00212Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00212Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public OC9L00212Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 読込
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <returns></returns>
        public OC9L00212Model Load(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd)
        {
            var dto = this.DbContext.OC9L00212.GetOC9L00212( kaisyaCd, tenpoCd, rttCd,  mokutekiCd);
            var model = new OC9L00212Model();
            model.kaisyaCd = dto.kaisyaCd;
            model.tenpoCd = dto.tenpoCd;
            model.rttCd = dto.rttCd;
            model.mokutekiCd = dto.mokutekiCd;
            model.mokutekiMj = dto.mokutekiMj;
            model.matiazukariKb = dto.matiazukariKb;
            model.modoriDd = dto.modoriDd;
            model.modoriTm = dto.modoriTm;
            model.sntagymeMj = dto.sntagymeMj;
            return model;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model">保存データ</param>
        public void Commit(OC9L00212Model model)
        {
            this.DbContext.OC9L00212.UpdateOC9L00212(
                model.kaisyaCd, model.tenpoCd, model.rttCd, model.mokutekiCd,
                model.mokutekiMj, model.matiazukariKb, model.modoriDd, model.modoriTm, model.sntagymeMj);
        }
    }
}
