using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGoyomeiService
    {
        GoyomeiListModel LoadGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string yoyakuDt, string yoteiTm, int editMode, int dispMode = 0);
        string CommitGoyomeiList(GoyomeiListModel modelList);
        string CommitGoyomeiList(GoyomeiListModel modelList, string fgCallResave);
        void MergeGoyomei(decimal cdYoyaku, string dtYoyaku, string tmYotei, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue, string kbGoyomei);
        void UpdateCdRtuke(decimal cdYoyaku, decimal cdRtt);
        
        /// <summary>
        /// ご用命マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ご用命マスタリスト</returns>
        List<GoyomeiMasterDTO> GetMasterList(string cdKaisya, string cdTenpo);
    }
}
