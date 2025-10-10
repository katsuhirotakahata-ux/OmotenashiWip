using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class KeyTagLabelRepository : BaseRepository, IKeyTagLabelRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public KeyTagLabelRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 鍵タグラベル情報を取得します。
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public KeyTagDTO GetKagiTag(decimal rttCd)
        {
            string sql =
                "SELECT CD_RTT, FG_NEW, KB_RTT, CD_UKEST, CD_UMOKUTEKI, "
              + "KJ_OKYAKUM, KN_OKYAKUSE,KN_OKYAKUME, KJ_SIYOM, MJ_SYASYU, NO_NOSEIRI, MJ_RTMOKUTEKI, KB_UMATIGAISYUTU, DT_KENTI, DD_UMODORI, TM_UMODORI, MJ_RYUUI, MJ_SNTAGYME, CD_GCAMERA "
              + "FROM TVWL240V "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "AND CD_RTT = :CD_RTT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", rttCd);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new KeyTagDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// プリンター名を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tempoCd"></param>
        /// <param name="gateCameraCd"></param>
        /// <returns></returns>
        public string GetPrinterName(string kaisyaCd, string tempoCd, string gateCameraCd)
        {
            string sql =
                "SELECT MJ_PRINTER "
              + "FROM TVWL030M "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_KAISYA = :CD_KAISYA AND CD_TENPO = :CD_TENPO AND CD_GETO = :CD_GCAMERA ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tempoCd);
            command.Add(":CD_GCAMERA", gateCameraCd.PadRight(128));

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            if (!dt.Rows[0].IsNull(0))
            {
                return dt.Rows[0].Field<string>(0).Trim();
            }
            else
            {
                return null;
            }
        }
    }
}
