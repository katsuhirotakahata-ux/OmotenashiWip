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
        /// <summary>
        /// ステータスコード：来店予定
        /// </summary>
        private const string STATUS_RAITENYOTEI = "01";

        /// <summary>
        /// 入出庫区分：入庫：引取納車
        /// </summary>
        private const string NYUSYUKKO_I_HIKITORINOUSYA = "11";

        /// <summary>
        /// 入出庫区分：入庫：引取
        /// </summary>
        private const string NYUSYUKKO_I_HIKITORI = "13";

        /// <summary>
        /// 入出庫区分：入庫：商品車整備
        /// </summary>
        private const string NYUSYUKKO_I_SYOUHINSYASEIBI = "15";

        /// <summary>
        /// 入出庫区分：引渡：引取納車
        /// </summary>
        private const string NYUSYUKKO_O_HIKITORINOUSYA = "21";

        /// <summary>
        /// 入出庫区分：引渡：納車
        /// </summary>
        private const string NYUSYUKKO_O_NOUSYA = "22";

        #region コンストラクタ
        public GetReservationListRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 予定リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiMe">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// <returns>予定リスト</returns>
        public List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            //車両登録番号がすべて空白でない場合は、「会社コード、店舗コード、予約年月日、車両登録番号」で検索する
            if (rikusiMe != "" && syasyuKb != "" && gyotaiCd != "" && seiriNo != "")
            {
                sb.AppendLine("SELECT");
                sb.AppendLine(" CD_KAISYA");
                sb.AppendLine(",CD_TENPO");
                sb.AppendLine(",CD_OKYAKU");
                sb.AppendLine(",DT_YOYAKU");
                sb.AppendLine(",CD_YOYAKU");
                sb.AppendLine(",TM_YOTEI");
                sb.AppendLine(",KN_OKYAKUSE");
                sb.AppendLine(",KN_OKYAKUME");
                sb.AppendLine(",KJ_OKYAKUM1");
                sb.AppendLine(",KJ_OKYAKUM2");
                sb.AppendLine(",KJ_RIKUSIM");
                sb.AppendLine(",KB_NOSYASYU");
                sb.AppendLine(",CD_NOGYOTAI");
                sb.AppendLine(",CD_NOGYOTAID");
                sb.AppendLine(",NO_NOSEIRI");
                sb.AppendLine(",MJ_SYAMEI");
                sb.AppendLine(",KJ_COLOR");
                sb.AppendLine(",CD_COLOR");
                sb.AppendLine(",KJ_SYARYOPOINT");
                sb.AppendLine(",CD_MOKUTEKI");
                sb.AppendLine(",MJ_MOKUA");
                sb.AppendLine(",MJ_MOKUP");
                sb.AppendLine(",CD_NYUSYUKKO");
                sb.AppendLine(",MJ_DAISYAME");
                sb.AppendLine(",KJ_HANTENPO");
                sb.AppendLine(",KJ_BUNRUI");
                sb.AppendLine(",KJ_TANTO");
                sb.AppendLine(",KJ_MEKA");
                sb.AppendLine(",DD_SYKNMANR");
                sb.AppendLine(",DD_SYODOTOR");
                sb.AppendLine(",NU_SOUKOUKM");
                sb.AppendLine(",MJ_MEM");
                sb.AppendLine(",MJ_SIYOSYA");
                sb.AppendLine(",CD_STATUS");
                sb.AppendLine(",CD_VCL");
                sb.AppendLine(",CD_CSTMR");
                sb.AppendLine(",CD_RTT");
                sb.AppendLine(",CD_TODOID");
                sb.AppendLine(",CD_TNTSC");
                sb.AppendLine(",NO_TEL");
                sb.AppendLine(",DD_HKYOTEI");
                sb.AppendLine(",TM_HKYOTEI");
                sb.AppendLine(",KB_EXTBIRTH");
                sb.AppendLine(",KB_EXTECARE");
                sb.AppendLine(",KB_EXTVIP");
                sb.AppendLine(",KB_LYOYAKU");
                sb.AppendLine(",MJ_SNTAGYME");
                sb.AppendLine(" FROM TVWL101T");
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND TRIM(KJ_RIKUSIM) = :KJ_RIKUSIM");
                sb.AppendLine(" AND KB_NOSYASYU = :KB_NOSYASYU");
                sb.AppendLine(" AND CD_NOGYOTAI = :CD_NOGYOTAI");
                sb.AppendLine(" AND NO_NOSEIRI = :NO_NOSEIRI");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":KJ_RIKUSIM", rikusiMe);
                command.Add(":KB_NOSYASYU", syasyuKb);
                command.Add(":CD_NOGYOTAI", gyotaiCd.PadRight(3));
                command.Add(":NO_NOSEIRI", seiriNo);
            }
            else
            {
                //車両登録番号のいずれかが空白の場合は、「会社コード、店舗コード、予約年月日」で検索する
                sb.AppendLine("SELECT");
                sb.AppendLine(" CD_KAISYA");
                sb.AppendLine(",CD_TENPO");
                sb.AppendLine(",CD_OKYAKU");
                sb.AppendLine(",DT_YOYAKU");
                sb.AppendLine(",CD_YOYAKU");
                sb.AppendLine(",TM_YOTEI");
                sb.AppendLine(",KN_OKYAKUSE");
                sb.AppendLine(",KN_OKYAKUME");
                sb.AppendLine(",KJ_OKYAKUM1");
                sb.AppendLine(",KJ_OKYAKUM2");
                sb.AppendLine(",KJ_RIKUSIM");
                sb.AppendLine(",KB_NOSYASYU");
                sb.AppendLine(",CD_NOGYOTAI");
                sb.AppendLine(",CD_NOGYOTAID");
                sb.AppendLine(",NO_NOSEIRI");
                sb.AppendLine(",MJ_SYAMEI");
                sb.AppendLine(",KJ_COLOR");
                sb.AppendLine(",CD_COLOR");
                sb.AppendLine(",KJ_SYARYOPOINT");
                sb.AppendLine(",CD_MOKUTEKI");
                sb.AppendLine(",MJ_MOKUA");
                sb.AppendLine(",MJ_MOKUP");
                sb.AppendLine(",CD_NYUSYUKKO");
                sb.AppendLine(",MJ_DAISYAME");
                sb.AppendLine(",KJ_HANTENPO");
                sb.AppendLine(",KJ_BUNRUI");
                sb.AppendLine(",KJ_TANTO");
                sb.AppendLine(",KJ_MEKA");
                sb.AppendLine(",DD_SYKNMANR");
                sb.AppendLine(",DD_SYODOTOR");
                sb.AppendLine(",NU_SOUKOUKM");
                sb.AppendLine(",MJ_MEM");
                sb.AppendLine(",MJ_SIYOSYA");
                sb.AppendLine(",CD_STATUS");
                sb.AppendLine(",CD_VCL");
                sb.AppendLine(",CD_CSTMR");
                sb.AppendLine(",CD_TODOID");
                sb.AppendLine(",CD_RTT");
                sb.AppendLine(",CD_TNTSC");
                sb.AppendLine(",NO_TEL");
                sb.AppendLine(",DD_HKYOTEI");
                sb.AppendLine(",TM_HKYOTEI");
                sb.AppendLine(",KB_EXTBIRTH");
                sb.AppendLine(",KB_EXTECARE");
                sb.AppendLine(",KB_EXTVIP");
                sb.AppendLine(",KB_LYOYAKU");
                sb.AppendLine(",MJ_SNTAGYME");
                sb.AppendLine(" FROM TVWL101T");
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
                sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_YOYAKU", yoyakuDt);
            }
            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }

        /// <summary>
        /// 来店予定リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiMe">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        public List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, decimal mode)
        {
            List<ReservationDTO> list = GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, rikusiMe, syasyuKb, gyotaiCd, seiriNo);
            
            return RemoveList(list, mode);
        }

        /// <summary>
        /// 予定リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>予定リスト</returns>
        public List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            sb.AppendLine("SELECT");
            sb.AppendLine(" CD_KAISYA");
            sb.AppendLine(",CD_TENPO");
            sb.AppendLine(",CD_OKYAKU");
            sb.AppendLine(",DT_YOYAKU");
            sb.AppendLine(",CD_YOYAKU");
            sb.AppendLine(",TM_YOTEI");
            sb.AppendLine(",KN_OKYAKUSE");
            sb.AppendLine(",KN_OKYAKUME");
            sb.AppendLine(",KJ_OKYAKUM1");
            sb.AppendLine(",KJ_OKYAKUM2");
            sb.AppendLine(",KJ_RIKUSIM");
            sb.AppendLine(",KB_NOSYASYU");
            sb.AppendLine(",CD_NOGYOTAI");
            sb.AppendLine(",CD_NOGYOTAID");
            sb.AppendLine(",NO_NOSEIRI");
            sb.AppendLine(",MJ_SYAMEI");
            sb.AppendLine(",KJ_COLOR");
            sb.AppendLine(",CD_COLOR");
            sb.AppendLine(",KJ_SYARYOPOINT");
            sb.AppendLine(",CD_MOKUTEKI");
            sb.AppendLine(",MJ_MOKUA");
            sb.AppendLine(",MJ_MOKUP");
            sb.AppendLine(",CD_NYUSYUKKO");
            sb.AppendLine(",MJ_DAISYAME");
            sb.AppendLine(",KJ_HANTENPO");
            sb.AppendLine(",KJ_BUNRUI");
            sb.AppendLine(",KJ_TANTO");
            sb.AppendLine(",KJ_MEKA");
            sb.AppendLine(",DD_SYKNMANR");
            sb.AppendLine(",DD_SYODOTOR");
            sb.AppendLine(",NU_SOUKOUKM");
            sb.AppendLine(",MJ_MEM");
            sb.AppendLine(",MJ_SIYOSYA");
            sb.AppendLine(",CD_STATUS");
            sb.AppendLine(",CD_VCL");
            sb.AppendLine(",CD_CSTMR");
            sb.AppendLine(",CD_RTT");
            sb.AppendLine(",CD_TODOID");
            sb.AppendLine(",CD_TNTSC");
            sb.AppendLine(",NO_TEL");
            sb.AppendLine(",DD_HKYOTEI");
            sb.AppendLine(",TM_HKYOTEI");
            sb.AppendLine(",KB_EXTBIRTH");
            sb.AppendLine(",KB_EXTECARE");
            sb.AppendLine(",KB_EXTVIP");
            sb.AppendLine(",KB_LYOYAKU");
            sb.AppendLine(",MJ_SNTAGYME");
            sb.AppendLine(" FROM TVWL101T");
            sb.AppendLine(" WHERE");
            sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine(" AND CD_VCL = :CD_VCL");
            sb.AppendLine(" AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine(" AND MJ_MOKUP IS NOT NULL");

            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":DT_YOYAKU", yoyakuDt);
            command.Add(":CD_VCL", vclCd);
            command.Add(":CD_CSTMR", cstmrCd);

            this.Fill(dt, command);
            List<ReservationDTO> list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO>(list, dt);
            return list;
        }

        /// <summary>
        /// 来店予定リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        public List<ReservationDTO> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd, decimal mode)
        {
            List<ReservationDTO> list = GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, vclCd, cstmrCd);

            return RemoveList(list, mode);
        }

        /// <summary>
        /// 予定リストから不要な分を削除します
        /// </summary>
        /// <param name="list">予定リスト</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        private List<ReservationDTO> RemoveList(List<ReservationDTO> list, decimal mode)
        {
                foreach (ReservationDTO dto in list)
                {
                    // 来店予定以外を削除
                    if (dto.CdStatus != STATUS_RAITENYOTEI)
                    {
                        list.Remove(dto);
                        continue;
                    }
                    // Watchの削除処理
                    if (mode == 1)
                    {
                        if (dto.CdNyushukko == NYUSYUKKO_I_HIKITORINOUSYA ||
                            dto.CdNyushukko == NYUSYUKKO_I_HIKITORI)
                        {
                            list.Remove(dto);
                            continue;
                        }
                    }
                    // 共通の削除処理
                    if (dto.CdNyushukko == NYUSYUKKO_I_SYOUHINSYASEIBI ||
                        dto.CdNyushukko == NYUSYUKKO_O_HIKITORINOUSYA ||
                        dto.CdNyushukko == NYUSYUKKO_O_NOUSYA)
                    {
                        list.Remove(dto);
                        continue;
                    }
                }
            return list;
        }
        #endregion
    }
}
