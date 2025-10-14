using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// OC9L00212_受付情報部品 データアクセスのインターフェース
    /// </summary>
    public interface IOC9L00212Repository
    {
        /// <summary>
        /// ご用命入力補助マスタ データ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ご用命入力補助マスタ</returns>
        List<SettingMasterDTO> GetInputAssistanceList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 来店目的情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>来店目的情報</returns>
        OC9L00212DTO GetOC9L00212(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 来店目的情報を更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiMj">来店目的名称</param>
        /// <param name="matiazukariKb">待ち/外出区分</param>
        /// <param name="modoriDd">戻り予定日</param>
        /// <param name="modoriTm">戻り予定日時</param>
        /// <param name="sntagymeMj">その他ご用命</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns>処理結果</returns>
        int UpdateOC9L00212(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd, string matiazukariMj, string matiazukariKb
            , string modoriDd, string modoriTm, string sntagymeMj, decimal cdCstmr, decimal cdVcl);
    }
}
