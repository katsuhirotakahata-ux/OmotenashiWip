using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    class GetReservationListRepository : BaseRepository, IGetReservationListRepository
    {
        #region コンストラクタ
        public GetReservationListRepository(string programId,string userId, DbConnection connection)
            : base(programId,userId,connection)
        {
        }
        #endregion

        #region メソッド
        public List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo)
        {
            StringBuilder sb = new StringBuilder();

            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            //車両登録番号いずれかが空白の場合は、「会社コード、店舗コード、予約年月日」で検索する
            if (rikusiMe == "" || syasyuKb == "" || gyotaiCd == "" || seiriNo == "")
            {
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA, CD_TENPO, CD_OKYAKU, DT_YOYAKU, TM_YOTEI, KN_OKYAKUSE, KN_OKYAKUME");
                sb.AppendLine("  ,KJ_OKYAKUM1, KJ_OKYAKUM2, KJ_NORIKUSIME, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI, MJ_SYAMEI");
                sb.AppendLine("  ,KJ_COLOR, CD_COLOR, CD_MOKUTEKI, KJ_MOKUTEKI, KJ_KATSUDO, MJ_DAISYAME, KJ_BUNRUI");
                sb.AppendLine("  ,KJ_TANTO, KJ_MEKA, KB_ROYAL, KB_FREECHK, DD_SYKNMANR, DD_SYODOTOR, NU_SOUKOUKM, MJ_ZYUYOMEM");
                sb.AppendLine("  ,MJ_SMBMEM");
                sb.AppendLine(" FROM TVWL101T");
                sb.AppendLine(" WHERE");
                sb.AppendLine("      CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  and CD_TENPO = :CD_TENPO");
                sb.AppendLine("  and DT_YOYAKU = :DT_YOYAKU");

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);

            }
            else
            {

                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA, CD_TENPO, CD_OKYAKU, DT_YOYAKU, TM_YOTEI, KN_OKYAKUSE, KN_OKYAKUME");
                sb.AppendLine("  ,KJ_OKYAKUM1, KJ_OKYAKUM2, KJ_NORIKUSIME, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI, MJ_SYAMEI");
                sb.AppendLine("  ,KJ_COLOR, CD_COLOR, CD_MOKUTEKI, KJ_MOKUTEKI, KJ_KATSUDO, MJ_DAISYAME, KJ_BUNRUI");
                sb.AppendLine("  ,KJ_TANTO, KJ_MEKA, KB_ROYAL, KB_FREECHK, DD_SYKNMANR, DD_SYODOTOR, NU_SOUKOUKM, MJ_ZYUYOMEM");
                sb.AppendLine("  ,MJ_SMBMEM");
                sb.AppendLine(" FROM TVWL101T");
                sb.AppendLine(" WHERE");
                sb.AppendLine("      CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine("  AND TRIM(KJ_NORIKUSIME) = :KJ_NORIKUSIME");
                sb.AppendLine("  AND KB_NOSYASYU = :KB_NOSYASYU");
                sb.AppendLine("  AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sb.AppendLine("  AND NO_NOSEIRI = :NO_NOSEIRI");

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":KJ_NORIKUSIME", rikusiMe);
                command.Add(":KB_NOSYASYU", syasyuKb);
                command.Add(":CD_NOGYOTAI", gyotaiCd);
                command.Add(":NO_NOSEIRI", seiriNo);
            }

            this.Fill(dt, command);




            if (dt.Rows.Count < 1)
            {
                return null;
            }

            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);

            return list;
        }
        #endregion

    }
}
