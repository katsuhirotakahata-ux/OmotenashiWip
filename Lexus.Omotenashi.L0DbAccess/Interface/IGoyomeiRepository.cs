using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IGoyomeiRepository
    {
        List<GoyomeiDTO> GetGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string yoyakuDt, string yoteiTm);
        void CreateGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue, string yoyakuDt, string yoteiTm, string kbGoyomei, string cdStatus);
        void DeleteGoyomeiList(decimal cdGymelist);
        void MergeGoyomei(decimal cdYoyaku, string dtYoyaku, string tmYotei, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue, string kbGoyomei);
        void UpdateGoyomeiList(decimal cdGymelist, string yoyakuDt, string yoteiTm);
        void UpdateCdRtuke(decimal cdYoyaku, decimal cdRtuke);

        /// <summary>
        /// 指定された区分のご用命を削除します(SMB)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="kbGoyomei">ご用命区分</param>
        void DeleteGoyomei(string cdKaisya, string cdTenpo, decimal cdYoyaku, string kbGoyomei);

        /// <summary>
        /// 指定された顧客・車両・予約時間のご用命を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <returns>ご用命リスト</returns>
        List<GoyomeiDTO> GetGoyomeiList(string cdKaisya, string cdTenpo,decimal cdCstmr,decimal cdVcl,string dtYoyaku,string tmYotei);

        /// <summary>
        /// 予約削除区分を更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <param name="deleteOrRestoreFlg">削除/復元フラグ(0:復元　1:削除)</param>
        void UpdateKbDelReserve(string cdKaisya, string cdTenpo, decimal Cstmr, decimal cdVcl, string dtYoyaku, string tmYotei, string deleteOrRestoreFlg);
    }
}
