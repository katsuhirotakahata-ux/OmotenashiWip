using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Configuration;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20123_顧客車両情報検索サービス
    /// </summary>
    public class SC9L20123Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20123Service
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20123Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数
        
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns></returns>
        public List<SC9L20123Detail> GetInitData(string kaisyaCd, string tenpoCd, string tuutiDt)
        {
            List<SC9L20123Detail> dto = new List<SC9L20123Detail>();

            //DataTable dt = this.DbContext.SC9L20123Repository.GetCarAndCostomerInfoList(kaisyaCd, tenpoCd, tuutiDt);
            //CommonUtil.SetDTOListValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns></returns>
        public List<SC9L20123Detail> SearchDetail(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel)
        {
            List<SC9L20123Detail> dto = new List<SC9L20123Detail>();

            DataTable AllInOne = this.DbContext.SC9L20123Repository.GetCarAndCostomerInfoList(kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum, NoTel);

            CommonUtil.SetDTOListValueFromDataTable(dto, AllInOne);

            return dto;
        }

        #endregion

        #region 非公開関数


        #endregion
    }
}
