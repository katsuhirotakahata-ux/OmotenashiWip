using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30917_洗車実績登録I/Fのデータアクセスクラス
    /// </summary>
    public class IC9L30917Repository : BaseRepository, IIC9L30917Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30917Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// サービス洗車の予約情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="rikushCd">登録NO陸支コード</param>
        /// <param name="syasyuKbn">登録NO車種区分</param>
        /// <param name="gyotaiCd">登録NO業態コード</param>
        /// <param name="seiriNo">登録NO整理番号</param>
        /// <returns>予約情報</returns>
        public List<IC9L30917ServiceWashReserveInfoDataDTO> GetServiceWashReserveInfo(string kaisyaCd, string rikushCd, string syasyuKbn, string gyotaiCd, string seiriNo)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- サービス洗車の予約情報取得(IC9L30917) ");
                sql.AppendLine("SELECT ");
                sql.AppendLine("    L101T.CD_YOYAKU ");
                sql.AppendLine("    , L101T.CD_VCL ");
                sql.AppendLine("FROM ");
                sql.AppendLine("    TVWL101T L101T ");
                sql.AppendLine("INNER JOIN ");
                sql.AppendLine("    TVWL011T L011T ");
                sql.AppendLine("    ON L101T.CD_HANBAITEN = L011T.CD_HANBAITEN ");
                sql.AppendLine("    AND L101T.CD_VCL = L011T.CD_VCL ");
                sql.AppendLine("    AND L101T.CD_CSTMR = L011T.CD_CSTMR ");
                sql.AppendLine("INNER JOIN ");
                sql.AppendLine("    TVWL315T L315T ");
                sql.AppendLine("    ON L101T.CD_HANBAITEN = L315T.CD_HANBAITEN ");
                sql.AppendLine("    AND L101T.CD_KAISYA = L315T.CD_KAISYA ");
                sql.AppendLine("    AND L101T.CD_TENPO = L315T.CD_TENPO ");
                sql.AppendLine("    AND L101T.CD_YOYAKU = L315T.CD_YOYAKU ");
                sql.AppendLine("LEFT JOIN ");
                sql.AppendLine("    TVWL313T L313T ");
                sql.AppendLine("    ON L315T.CD_HANBAITEN   = L313T.CD_HANBAITEN ");
                sql.AppendLine("    AND L315T.CD_KAISYA   = L313T.CD_KAISYA ");
                sql.AppendLine("    AND L315T.CD_VCL      = L313T.CD_VCL ");
                sql.AppendLine("    AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN ");
                sql.AppendLine("    AND L315T.NO_WASH     = L313T.NO_WASH ");
                sql.AppendLine("WHERE ");
                sql.AppendLine("    L101T.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD') ");
                sql.AppendLine("    AND ( ");
                sql.AppendLine("        L101T.KB_DELETE IS NULL ");
                sql.AppendLine("        OR L101T.KB_DELETE = :KB_DELETE ");
                sql.AppendLine("    ) ");
                sql.AppendLine("    AND L101T.MJ_MOKUP IS NOT NULL ");
                sql.AppendLine("    AND ( ");
                sql.AppendLine("        L313T.CD_WIPESTAT IS NULL ");
                sql.AppendLine("        OR L313T.CD_WIPESTAT <> :CD_WIPESTAT ");
                sql.AppendLine("    ) ");
                sql.AppendLine("    AND L011T.CD_HANBAITEN    = :CD_HANBAITEN ");
                sql.AppendLine("    AND L011T.CD_KAISYA    = :CD_KAISYA ");
                sql.AppendLine("    AND L011T.CD_NORIKUSI  = :CD_NORIKUSI ");
                sql.AppendLine("    AND L011T.KB_NOSYASYU  = :KB_NOSYASYU ");
                sql.AppendLine("    AND L011T.CD_NOGYOTAID  = :CD_NOGYOTAID || ' ' ");
                sql.AppendLine("    AND L011T.NO_NOSEIRI   = :NO_NOSEIRI ");
                sql.AppendLine("ORDER BY ");
                sql.AppendLine("    L101T.TM_SGYOED ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);
                command.Add(":CD_WIPESTAT", L3Constant.DB.CD_WIPESTAT.COMPLETE); 
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_NORIKUSI", rikushCd);
                command.Add(":KB_NOSYASYU", syasyuKbn);
                command.Add(":CD_NOGYOTAID", gyotaiCd);
                command.Add(":NO_NOSEIRI", seiriNo);

                // 実行
                this.Fill(dt, command);
            }

            List<IC9L30917ServiceWashReserveInfoDataDTO> list = new List<IC9L30917ServiceWashReserveInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// サービス洗車の洗車枠取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <returns>洗車枠情報</returns>
        public List<IC9L30917WashFrameInfoDataDTO> GetServiceWashFrameInfo(string kaisyaCd, string tenpoCd, string yoyakuId)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- サービス洗車の洗車枠取得(IC9L30917) ");
                sql.AppendLine("SELECT ");
                sql.AppendLine("    L315V.A_CD_RTT      AS CD_RTT ");
                sql.AppendLine("    , L315V.P_CD_VCL    AS CD_VCL ");
                sql.AppendLine("    , L315V.DD_WASHPLAN ");
                sql.AppendLine("    , L315V.NO_WASH ");
                sql.AppendLine("FROM ");
                sql.AppendLine("    TVWL315V L315V ");
                sql.AppendLine("WHERE ");
                sql.AppendLine("    L315V.CD_HANBAITEN       = :CD_HANBAITEN ");
                sql.AppendLine("    AND L315V.CD_KAISYA       = :CD_KAISYA ");
                sql.AppendLine("    AND L315V.CD_TENPO    = :CD_TENPO ");
                sql.AppendLine("    AND L315V.P_CD_YOYAKU = :P_CD_YOYAKU ");
                sql.AppendLine("    AND L315V.KB_LINK     = :KB_LINK ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":P_CD_YOYAKU", yoyakuId);
                command.Add(":KB_LINK", L3Constant.DB.KB_LINK.SMB);

                // 実行
                this.Fill(dt, command);
            }

            List<IC9L30917WashFrameInfoDataDTO> list = new List<IC9L30917WashFrameInfoDataDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// セルフ洗車の洗車枠取得
        /// <param name="washWorkKbn">洗車実績区分</param>
        /// <param name="rfidTag">RFIDタグ情報</param>
        /// <returns>洗車枠情報</returns>
        public List<IC9L30917WashFrameInfoDataDTO> GetSelfWashFrameInfo(string washWorkKbn, string rfidTag)
        {
            DataTable dt = new DataTable();
            List<IC9L30917WashFrameInfoDataDTO> list = new List<IC9L30917WashFrameInfoDataDTO>();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("-- セルフ洗車の洗車枠取得(IC9L30917) ");
                sql.AppendLine("SELECT ");
                sql.AppendLine("    L225V.CD_RTT ");
                sql.AppendLine("    , L225V.CD_VCL ");
                sql.AppendLine("    , L315V.DD_WASHPLAN ");
                sql.AppendLine("    , L315V.NO_WASH ");
                sql.AppendLine("FROM ");
                sql.AppendLine("    TVWL225V L225V ");
                sql.AppendLine("INNER JOIN ");
                sql.AppendLine("    TVWL011T L011T ");
                sql.AppendLine("    ON L225V.CD_HANBAITEN = L011T.CD_HANBAITEN ");
                sql.AppendLine("    AND L225V.CD_VCL = L011T.CD_VCL ");
                sql.AppendLine("    AND L225V.CD_CSTMR = L011T.CD_CSTMR ");
                sql.AppendLine("INNER JOIN ");
                sql.AppendLine("    TVWL315V L315V ");
                sql.AppendLine("    ON L225V.CD_HANBAITEN = L315V.CD_HANBAITEN ");
                sql.AppendLine("    AND L225V.CD_RTT = L315V.A_CD_RTT ");
                sql.AppendLine("WHERE ");
                sql.AppendLine("    L225V.CD_HANBAITEN        = :CD_HANBAITEN ");
                sql.AppendLine("    AND L225V.CD_UKEST        = :CD_UKEST ");
                sql.AppendLine("    AND L315V.CD_WASHSTAT = :CD_WASHSTAT ");
                sql.AppendLine("    AND L315V.MJ_TAGINFO  = :MJ_TAGINFO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete);
                command.Add(":MJ_TAGINFO", rfidTag);

                if (washWorkKbn == L3Constant.API_CONST.KB_WASH_WORK.WASH_START)
                {
                    //洗車開始の場合は、洗車ステータスが待ちであること
                    command.Add(":CD_WASHSTAT", L3Constant.DB.CD_WASHSTAT.WAIT);
                }
                else if (washWorkKbn == L3Constant.API_CONST.KB_WASH_WORK.WASH_END)
                {
                    //洗車終了の場合は、洗車ステータスが作業中であること
                    command.Add(":CD_WASHSTAT", L3Constant.DB.CD_WASHSTAT.WORKING);
                }
                else
                {
                    //空のリストを返す
                    return list;
                }

                // 実行
                this.Fill(dt, command);
            }

            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        #endregion
    }
}
