using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30302Repository
    {
        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        DataTable GetAllVisitors(string kaisyaCd, string tenpoCd);
        /// <summary>
        /// 全エリア情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        DataTable GetAllAreas(string kaisyaCd, string tenpoCd);
        /// <summary>
        /// エリア単位情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        DataTable GetAreaData(string kaisyaCd, string tenpoCd, string areaCd);
        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        DataTable GetVisitorInfo(string kaisyaCd, string tenpoCd, int rttId, int chipNo);
        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        DataTable GetStaffData(string kaisyaCd, string tenpoCd);
        /// <summary>
        /// 満席フラグ設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <param name="kbManseki"></param>
        /// <returns></returns>
        int SetMansekiFlag(string kaisyaCd, string tenpoCd, string areaCd, string kbManseki);
        /// <summary>
        /// テーブルNo情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        DataTable GetTableNums(string kaisyaCd, string tenpoCd, string areaCd);
        /// <summary>
        /// テーブルNo設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId">対象来店通知ID</param>
        /// <param name="tableNo">設定テーブルNo</param>
        /// <returns></returns>
        int SetTableNo(string kaisyaCd, string tenpoCd, int rttId, int tableNo);
        /// <summary>
        /// 同伴者顔写真取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        DataTable GetCompanionImages(string kaisyaCd, string tenpoCd, decimal rttId, int chipNo);
        /// <summary>
        /// 留意事項取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        DataTable GetNotes(string kaisyaCd, string tenpoCd, int cstmrCd);
        /// <summary>
        /// 指定チップの店内エリアコードを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        IEnumerable<string> GetAreaCode(string kaisyaCd, string tenpoCd, int rttId);
        /// <summary>
        /// TODOステータス設定
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="category"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        int SetTodoStatus(string kaisyaCd, string tenpoCd, int rttId, string category, string val);
    }
}
