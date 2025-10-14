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

        /// <summary>
        /// ご用命集約情報更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="goyomeiType">ご用命集約更新種別</param>
        void UpdateGoyomeiAggregation(GoyomeiAggregationModel goyomeiAgg);

        /// <summary>
        /// ご用命集約情報更新(予約ID)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        void UpdateGoyomeiAggregation(string cdKaisya, string cdTenpo, decimal cdYoyaku);

        /// <summary>
        /// ご用命集約情報更新(来店通知ID)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        void UpdateGoyomeiAggregation(decimal cdRtt);

        /// <summary>
        /// ご用命集約情報更新(全体)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        void UpdateGoyomeiAggregation(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 重複しているご用命を削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="Cstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        void DeleteOverlappingGoyomei(string cdKaisya, string cdTenpo, decimal Cstmr, decimal cdVcl, string dtYoyaku, string tmYotei);

        /// <summary>
        /// 予約削除区分を更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="Cstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <param name="deleteOrRestoreFlg">削除/復元フラグ(0:復元　1:削除)</param>
        void UpdateKbDelReserve(string cdKaisya, string cdTenpo, decimal Cstmr, decimal cdVcl, string dtYoyaku, string tmYotei, string deleteOrRestoreFlg);
    }
}
