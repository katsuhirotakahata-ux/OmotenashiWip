using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    class SC9L09914Repository : BaseRepository, ISC9L09914Repository
    {

        #region コンストラクタ

        public SC9L09914Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数定義

        /// <summary>
        /// お見送り通知ID
        /// </summary>
        private const string SENDOFF_INSERT = "3200";

        #endregion

        /// <summary>
        ///  通知履歴を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>通知履歴</returns>
        public List<SC9L09914DTO> GetNotificationHistoryMaster(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"
                    SELECT
                        DD_TUTI
                        , TM_TUTI
                        , MJ_TUTI 
                    FROM
                        TVWL020T 
                    WHERE
                        CD_HANBAITEN = :CD_HANBAITEN
                        AND CD_KAISYA = :CD_KAISYA
                        AND CD_TENPO = :CD_TENPO
                        AND DD_TUTI = TO_CHAR(SYSDATE, 'YYYYMMDD') 
                        AND ( 
                            CD_TUTI IN ('2090', '4410', '4310', '3200') 
                            OR ( 
                                CD_TUTI = '4260' 
                                AND ( 
                                    CD_SKSIKINO IN ('SC9L30332', 'SC9L30333' , 'SC9L30334')
                                )
                            )
                        ) 
                    ORDER BY
                        TM_TUTI DESC";

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<SC9L09914DTO> list = new List<SC9L09914DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        ///  車両情報を取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="tutiId">通知ID</param>
        /// <returns>車両情報</returns>
        public CarInfoDTO GetCarInfo(string cdRtt, string cdCstmr, string tutiId)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("  KJ_RIKUSIM ");
                sql.AppendLine("  , KB_NOSYASYU ");
                sql.AppendLine("  , CD_NOGYOTAI  ");
                sql.AppendLine("  FROM  ");
                sql.AppendLine("    TVWL225V  ");
                sql.AppendLine(" WHERE ");

                // お見送り通知の場合
                if (SENDOFF_INSERT.Equals(tutiId))
                {
                    sql.AppendLine("  CD_CSTMR = :CD_CSTMR ");
                    sql.AppendLine(" ORDER BY ");
                    sql.AppendLine("  DT_SAKUSEI DESC FETCH FIRST 1 ROW ONLY "); 
                }
                // お見送り通知以外の場合
                else
                {
                    sql.AppendLine("  CD_RTT = :CD_RTT ");
                }

                // パラメータ構築
                cmd.Add(":CD_RTT", cdRtt);
                cmd.Add(":CD_CSTMR", cdCstmr);

                cmd.CommandText = sql.ToString();

                this.Fill(dt, cmd);

                CarInfoDTO list = new CarInfoDTO();
                CommonUtil.SetDTOValueFromDataTable(list, dt);

                return list;
            }
        }

        /// <summary>
        /// エリア名とテーブル名を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdArea">エリアコード</param>
        /// <param name="cdTableNo">テーブルコード</param>
        /// <returns>エリア名とテーブル名</returns>
        public SC9L09914AreaInfoDTO GetAreaName(string cdKaisya, string cdTenpo, string cdArea, string cdTableNo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("    M302.MJ_TABLENO ");
                sql.AppendLine("    , M301.MJ_TANAMEA  ");
                sql.AppendLine(" FROM  ");
                sql.AppendLine("    TVWL302M  M302 ");
                sql.AppendLine("    INNER JOIN TVWL301M M301 ");
                sql.AppendLine("    ON M301.CD_HANBAITEN = M302.CD_HANBAITEN ");
                sql.AppendLine("    AND M301.CD_KAISYA = M302.CD_KAISYA ");
                sql.AppendLine("    AND  M301.CD_TENPO = M302.CD_TENPO");
                sql.AppendLine("    AND  M301.CD_TAREA = M302.CD_TAREA");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("    M302.CD_HANBAITEN = :CD_HANBAITEN");
                sql.AppendLine("    AND M302.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("    AND M302.CD_TENPO = :CD_TENPO");
                sql.AppendLine("    AND M302.CD_TAREA = :CD_TAREA ");
                sql.AppendLine("    AND M302.CD_TABLENO = :CD_TABLENO ");

                // パラメータ構築
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_TAREA", cdArea);
                cmd.Add(":CD_TABLENO", cdTableNo);

                cmd.CommandText = sql.ToString();

                this.Fill(dt, cmd);

                SC9L09914AreaInfoDTO list = new SC9L09914AreaInfoDTO();
                CommonUtil.SetDTOValueFromDataTable(list, dt);

                return list;
            }
        }

        /// <summary>
        ///  留意事項を取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>留意事項</returns>
        public string GetRyuui(string cdRtt)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("    MJ_RYUUI ");
                sql.AppendLine(" FROM  ");
                sql.AppendLine("    TVWL225V  ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("    CD_RTT = :CD_RTT");

                // パラメータ構築
                cmd.Add(":CD_RTT", cdRtt);

                cmd.CommandText = sql.ToString();

                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return string.Empty;
                }
                else
                {
                    return dt.Rows[0]["MJ_RYUUI"].ToString();
                }
            }
        }

        /// <summary>
        ///  店内移動時通知の顧客情報を取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>顧客情報</returns>
        public SC9L09914CustomerInfoDTO GetCustomerInfo(string cdRtt)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT ");
                sql.AppendLine("    MJ_SYASYU ");
                sql.AppendLine("    , MJ_COLOR ");
                sql.AppendLine("    , NO_NOSEIRI ");
                sql.AppendLine("    , MJ_MOKUP ");
                sql.AppendLine("    , MJ_WTANTO ");
                sql.AppendLine(" FROM  ");
                sql.AppendLine("    TVWL225V  ");
                sql.AppendLine(" WHERE ");
                sql.AppendLine("    CD_RTT = :CD_RTT");

                // パラメータ構築
                cmd.Add(":CD_RTT", cdRtt);

                cmd.CommandText = sql.ToString();

                this.Fill(dt, cmd);

                SC9L09914CustomerInfoDTO list = new SC9L09914CustomerInfoDTO();
                CommonUtil.SetDTOValueFromDataTable(list, dt);

                return list;
            }
        }
    }
}
