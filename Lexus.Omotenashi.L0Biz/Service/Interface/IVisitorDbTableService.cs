using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IVisitorDbTableService
    {
    }

    #region 車両ステータス(TVWL306T)
    public interface ITVWL306TService
    {
        /// <summary>
        /// 車両ステータステーブルを取得する
        /// </summary>
        TVWL306TModel GetTable(string cdKaisya, decimal cdVcl);
        TVWL306TModel GetTableWashPlan(string cdKaisya, string cdTenpo, string ddWashPlan, decimal noWash);

        /// <summary>
        /// 車両ステータステーブルに登録する
        /// </summary>
        int InsertTable(TVWL306TModel model);

        /// <summary>
        /// 来店通知IDを変更する
        /// </summary>
        int UpDateRtt(string cdKaisya, decimal cdVcl, decimal? rttId);

        /// <summary>
        /// 洗車計画を変更する
        /// </summary>
        int UpDateWashPlan(string cdKaisya, decimal cdVcl, string ddWashPlan, decimal? noWash, bool Link);
    }
    #endregion

    #region 作業実績(TVWL313T)
    public interface ITVWL313TService
    {
        /// <summary>
        /// 作業実績テーブルを取得する
        /// </summary>
        TVWL313TModel GetTable(string cdKaisya, string cdTenpo, int ActNo);
        TVWL313TModel GetTableRtt(string cdKaisya, decimal cdVcl, decimal rttId);
        TVWL313TModel GetTableYoyaku(string cdKaisya, decimal cdVcl, decimal cdYoyaku);

        /// <summary>
        /// 作業実績番号を採番する
        /// </summary>
        int GetMaxActual(string cdKaisya, decimal vclId);

        /// <summary>
        /// 作業実績テーブルに登録する
        /// </summary>
        int InsertTable(TVWL313TModel model);

    }
    #endregion
}
