using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30331;
using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態取得のデータアクセス
    /// </summary>
    public class IC9L30331Repository : BaseRepository, IIC9L30331Repository
    {
        /// <summary>
        /// 初期化処理を行います。
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30331Repository(BaseDbAccessContext context) : base(context)
        {
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>作業通知別ウォッチ表示選択状態</returns>
        public List<IC9L30331WorkNotificationWatchDisplaySelectionDTO> GetWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
    SELECT WORKT.CD_WORKNOTI
         , WORKT.FL_SELECT
         , WORKT.FL_SMBSERV
         , WORKT.FL_WASH
         , WORKT.FL_OWNASGONLY
      FROM TVWL320T WORKT
     WHERE WORKT.CD_HANBAITEN     = :CD_HANBAITEN
       AND WORKT.CD_KAISYA     = :CD_KAISYA
       AND WORKT.CD_TENPO      = :CD_TENPO
       AND WORKT.CD_SYAIN      = :CD_SYAIN
  ORDER BY WORKT.CD_WORKNOTI
";
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);

                Fill(dt, command);
            }

            List<IC9L30331WorkNotificationWatchDisplaySelectionDTO> list = new List<IC9L30331WorkNotificationWatchDisplaySelectionDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
    }
}
