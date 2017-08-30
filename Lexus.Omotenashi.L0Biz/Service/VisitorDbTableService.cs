using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;


namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VisitorDbTableService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorDbTableService
    {
        public VisitorDbTableService(L0ServiceContext serviceContext) : base(serviceContext) { }
    }

    #region 来店者/同伴者ステータス(TVWL301T)
    public class TVWL301TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL301TService
    {
        #region コンストラクタ
        public TVWL301TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

    #region 呈茶実績履歴(TVWL303T)
    public class TVWL303TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL303TService
    {
        #region コンストラクタ
        public TVWL303TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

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

    #region 作業報告実績(TVWL307T)
    public class TVWL307TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL307TService
    {
        #region コンストラクタ
        public TVWL307TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

    #region 店内情報(TVWL310T)
    public class TVWL310TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL310TService
    {
        #region コンストラクタ
        public TVWL310TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// ﾁｯﾌﾟ情報を取得する
        /// </summary>
        /// <returns></returns>
        public TVWL310TModel GetTable(string cdKaisya, string cdTenpo, decimal rttCd, decimal chipNo)
        {
            TVWL310TDTO dto = this.DbContext.TVWL310T.Select(cdKaisya, cdTenpo, rttCd, chipNo);
            return new TVWL310TModel(dto);
        }
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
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
        /// <summary>
        /// 来店通知IDを変更する
        /// </summary>
        public int UpDateRttChange(string cdKaisya, decimal cdVcl, decimal noActual, decimal befRttId, decimal aftrRttId)
        {
            return this.DbContext.TVWL313T.UpDateRttChange(cdKaisya, cdVcl, noActual, befRttId, aftrRttId);
        }
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

    #region 洗車リスト(TVWL315T)
    public class TVWL315TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL315TService
    {
        #region コンストラクタ
        public TVWL315TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// 主キー指定による単一レコード取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="washPlan"></param>
        /// <param name="washNo"></param>
        /// <returns></returns>
        public TVWL315TModel Select(string cdKaisya, string cdTenpo, string washPlan, int washNo)
        {
            TVWL315TDTO dto = DbContext.TVWL315T.Select(cdKaisya, cdTenpo, washPlan, washNo);

            var model = new TVWL315TModel();
            model.setModel(dto);

            return model;
        }
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        /// <summary>
        /// 来店通知IDを変更する
        /// </summary>
        public int UpDateRtt(string kaisyaCd, string cdTenpo, string washPlan, decimal noWash, decimal rttId)
        {
            return this.DbContext.TVWL315T.UpDateRtt(kaisyaCd, cdTenpo, washPlan, noWash, rttId);
        }

        /// <summary>
        /// モデル内の主キーによる更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Update(TVWL315TModel model)
        {
            return DbContext.TVWL315T.Update(model.cnvDto());
        }
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

    #region スタッフスケジュール(TVWL317T)
    public class TVWL317TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL317TService
    {
        #region コンストラクタ
        public TVWL317TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

    #region SC応対リスト(TVWL318T)
    public class TVWL318TService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL318TService
    {
        #region コンストラクタ
        public TVWL318TService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

    #region マスタ


    #region ドリンクマスタ(TVWL303M)
    public class TVWL303MService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL303MService
    {
        #region コンストラクタ
        public TVWL303MService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// ドリンクマスタを全て取得する
        /// </summary>
        /// <returns></returns>
        public List<TVWL303MModel> GetTableAll(string cdKaisya, string cdTenpo)
        {
            List<TVWL303MDTO> dto = this.DbContext.TVWL303M.SelectAll(cdKaisya, cdTenpo);
            List<TVWL303MModel> model = new List<TVWL303MModel>();
            for (int i = 0; i < dto.Count(); i++)
            {
                var work = new TVWL303MModel();
                work.setModel(dto[i]);
                model.Add(work);
            }

            return model;
        }
        #endregion

        #region INSERT
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        #endregion

    }
    #endregion

    #region 洗車時間枠マスタ(TVWL314M)
    public class TVWL314MService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL314MService
    {
        #region コンストラクタ
        public TVWL314MService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// 洗車計画日単位のデータを取得する
        /// </summary>
        /// <returns></returns>
        public List<TVWL314MModel> GetTable(string cdKaisya, string cdTenpo, string ddWashPlan)
        {
            List<TVWL314MDTO> dto = this.DbContext.TVWL314M.Select(cdKaisya, cdTenpo, ddWashPlan);
            List<TVWL314MModel> model = new List<TVWL314MModel>();
            for (int i = 0; i < dto.Count(); i++)
            {
                var work = new TVWL314MModel();
                work.setModel(dto[i]);
                model.Add(work);
            }

            return model;
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 洗車時間枠マスタに登録
        /// </summary>
        /// <returns></returns>
        public int InsertTable(TVWL314MModel model)
        {
            return this.DbContext.TVWL314M.Insert(model.cnvDto());
        }
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        /// <summary>
        /// 洗車時間枠マスタから削除
        /// </summary>
        /// <returns></returns>
        public int DeleteTable(string cdKaisya, string cdTenpo, string ddWashPlan)
        {
            return this.DbContext.TVWL314M.Delete(cdKaisya, cdTenpo, ddWashPlan);
        }
        #endregion

    }
    #endregion

    #region 顧客タブマスタ(TVWL315M)
    public class TVWL315MService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL315MService
    {
        #region コンストラクタ
        public TVWL315MService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        /// <summary>
        /// 全タブ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<TVWL315MModel> GetAll(string cdKaisya, string cdTenpo)
        {
            var dto = DbContext.TVWL315M.Select(cdKaisya, cdTenpo);
            return dto.Select(t => {
                var model = new TVWL315MModel();
                model.FromDTO(t);
                return model;
            }).ToList();
        }
    }
    #endregion

    #region 洗車作業人数マスタ(TVWL320M)
    public class TVWL320MService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL320MService
    {
        #region コンストラクタ
        public TVWL320MService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// 人数単位のデータを取得する
        /// </summary>
        /// <returns></returns>
        public TVWL320MModel GetTable(string cdKaisya, string cdTenpo, int noPeople)
        {
            TVWL320MDTO dto = this.DbContext.TVWL320M.Select(cdKaisya, cdTenpo, noPeople);
            TVWL320MModel model = new TVWL320MModel();
            model.setModel(dto);
            return model;
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 洗車作業人数マスタに登録
        /// </summary>
        /// <returns></returns>
        public int InsertTable(TVWL320MModel model)
        {
            return this.DbContext.TVWL320M.Insert(model.cnvDto());
        }
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        /// <summary>
        /// 洗車作業人数マスタから削除
        /// </summary>
        /// <returns></returns>
        public int DeleteTable(string cdKaisya, string cdTenpo, decimal noPeople)
        {
            return this.DbContext.TVWL320M.Delete(cdKaisya, cdTenpo, noPeople);
        }
        #endregion

    }
    #endregion

    #region 洗車作業時間マスタ(TVWL321M)
    public class TVWL321MService : BaseService<L0ServiceContext, L0DbAccessContext>, ITVWL321MService
    {
        #region コンストラクタ
        public TVWL321MService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region SELECT
        /// <summary>
        /// 洗車枠計画単位で取得
        /// </summary>
        /// <returns></returns>
        public TVWL321MModel GetTable(string cdKaisya, string cdTenpo, string ddWashSpec, decimal noWashSetting)
        {
            TVWL321MDTO dto = this.DbContext.TVWL321M.Select(cdKaisya, cdTenpo, ddWashSpec, noWashSetting);
            TVWL321MModel model = new TVWL321MModel();
            model.setModel(dto);
            return model;
        }
        #endregion

        #region INSERT
        /// <summary>
        /// 洗車作業時間マスタに登録
        /// </summary>
        /// <returns></returns>
        public int InsertTable(TVWL321MModel model)
        {
            return this.DbContext.TVWL321M.Insert(model.cnvDto());
        }
        #endregion

        #region UPDATE
        #endregion

        #region DELETE
        /// <summary>
        /// 洗車作業時間マスタから削除
        /// </summary>
        /// <returns></returns>
        public int DeleteTable(string cdKaisya, string cdTenpo, string ddWashSpec, decimal noWashSetting)
        {
            return this.DbContext.TVWL321M.Delete(cdKaisya, cdTenpo, ddWashSpec, noWashSetting);
        }

        /// <summary>
        /// 洗車作業時間マスタから削除
        /// </summary>
        /// <returns></returns>
        public int DeleteTable(string cdKaisya, string cdTenpo)
        {
            return this.DbContext.TVWL321M.Delete(cdKaisya, cdTenpo);
        }
        #endregion

    }
    #endregion

    #endregion
}
