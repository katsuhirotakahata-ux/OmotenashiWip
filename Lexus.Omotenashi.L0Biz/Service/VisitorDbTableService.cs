using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using System.Reflection;


namespace Lexus.Omotenashi.L0Biz.Service.Table
{
    public class VisitorDbTableService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorDbTableService
    {
        public VisitorDbTableService(L0ServiceContext serviceContext) : base(serviceContext) { }
    }

    #region 車両ステータス(TVWL306T)
    public class TVWL306TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL306TService
    {
        #region コンストラクタ
        public TVWL306TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// 車両ステータスを取得する
        /// </summary>
        public TVWL306TModel GetTable(string cdKaisya, decimal cdVcl)
        {
            L0DbAccess.DTO.Table.TVWL306T_DTO dto = this.DbContext.TVWL306T.Select(cdKaisya, cdVcl);
            TVWL306TModel model = new TVWL306TModel();
            model.setModel(dto);
            return model;
        }

        /// <summary>
        /// 洗車計画から車両ステータスを取得する
        /// </summary>
        public TVWL306TModel GetTableWashPlan(string cdKaisya, string cdTenpo, string ddWashPlan, decimal noWash)
        {
            TVWL306T_DTO dto = this.DbContext.TVWL306T.SelectWashPlan(cdKaisya, cdTenpo, ddWashPlan, noWash);
            TVWL306TModel model = new TVWL306TModel();
            model.setModel(dto);
            return model;
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 車両ステータスに登録
        /// </summary>
        public int InsertTable(TVWL306TModel model)
        {
            return this.DbContext.TVWL306T.Insert(model.cnvDto());
        }
        #endregion

        #region UPDATE
        /// <summary>
        /// 来店通知IDを更新する
        /// </summary>
        public int UpDateRtt(string cdKaisya, decimal cdVcl, decimal? rttId)
        {
            return this.DbContext.TVWL306T.UpDateRtt(cdKaisya, cdVcl, rttId);
        }

        /// <summary>
        /// 洗車計画を更新する
        /// </summary>
        public int UpDateWashPlan(string cdKaisya, decimal cdVcl, string ddWashPlan, decimal? noWash, bool link)
        {
            return this.DbContext.TVWL306T.UpDateWashPlan(cdKaisya, cdVcl, ddWashPlan, noWash, link);
        }

        /// <summary>
        /// 洗車計画を更新する
        /// </summary>
        public int UpDateNoActual(string cdKaisya, decimal cdVcl, int noActual)
        {
            return this.DbContext.TVWL306T.UpDateNoActual(cdKaisya, cdVcl, noActual);
        }
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

    #region 作業実績(TVWL313T)
    public class TVWL313TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL313TService
    {
        #region コンストラクタ
        public TVWL313TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// 作業実績番号からデータを取得
        /// </summary>
        /// <returns></returns>
        public TVWL313TModel GetTable(string cdKaisya, string cdTenpo, int ActNo) 
        {
            TVWL313TDTO dto = this.DbContext.TVWL313T.Select(cdKaisya, cdTenpo, ActNo);
            TVWL313TModel model = new TVWL313TModel();
            model.setModel(dto);
            return model;
        }

        /// <summary>
        /// 来店通知IDからデータを取得
        /// </summary>
        /// <returns></returns>
        public TVWL313TModel GetTableRtt(string cdKaisya, decimal cdVcl, decimal rttId)
        {
            TVWL313TDTO dto = this.DbContext.TVWL313T.SelectRtt(cdKaisya, cdVcl, rttId);
            TVWL313TModel model = new TVWL313TModel();
            model.setModel(dto);
            return model;
        }

        /// <summary>
        /// 予約IDからデータを取得
        /// </summary>
        /// <returns></returns>
        public TVWL313TModel GetTableYoyaku(string cdKaisya, decimal cdVcl, decimal cdYoyaku)
        {
            TVWL313TDTO dto = this.DbContext.TVWL313T.SelectYoyaku(cdKaisya, cdVcl, cdYoyaku);
            TVWL313TModel model = new TVWL313TModel();
            model.setModel(dto);
            return model;
        }

        /// <summary>
        /// 作業実績番号を採番する
        /// </summary>
        /// <returns></returns>
        public int GetMaxActual(string cdKaisya, decimal vclId)
        {
            return this.DbContext.TVWL313T.GetMaxActual(cdKaisya, vclId);
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 作業実績テーブルに登録
        /// </summary>
        /// <returns></returns>
        public int InsertTable(TVWL313TModel model)
        {
            return this.DbContext.TVWL313T.Insert(model.cnvDto());
        }
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion

    }
    #endregion
}
