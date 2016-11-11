using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30303;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    /// <summary>
    /// お客様詳細画面のサービス
    /// </summary>
    public interface ISC9L30303Service
    {
        /// <summary>
        /// お客様詳細画面のデータ全て取得
        /// </summary>
        /// <param name="rttId"></param>
        SC9L30303Model GetDispDataInfo(CommonKey ck, int rttId);

        /// <summary>
        /// お客様情報表示エリア取得
        /// </summary>
        /// <param name="rttId"></param>
        CustomerInfo GetCustomerInfo(CommonKey ck, int rttId);

        /// <summary>
        /// 所在地リスト取得
        /// </summary>
        /// <param name="rttId"></param>
        AreaData[] GetAreaTableInfo(CommonKey ck);
        
        /// <summary>
        /// 来店者リスト情報取得
        /// </summary>
        /// <param name="rttId"></param>
        VisitorData[] GetVisitorGroupInfo(CommonKey ck, int rttId);
        
        /// <summary>
        /// 来店者情報表示エリア取得(1人)
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="noSeq"></param>
        VisitorData GetVisitorInfo(CommonKey ck, int rttId, int noSeq);
        
        /// <summary>
        /// 飲み物リスト取得
        /// </summary>
        TeicyaData[] GetTeicyaListInfo(CommonKey ck);
    
        /// <summary>
        /// 作行状況
        /// </summary>
        /// <param name="rttId"></param>
        WorkStatusInfo GetWorkStatusInfo(CommonKey ck, int rttId);

        /// <summary>
        /// ToDo取得
        /// </summary>
        /// <param name="rttId"></param>
        ToDoData[] GetToDoInfo(CommonKey ck, int rttId);
    }
}
