using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;

namespace Lexus.Omotenashi.L3DbAccess
{

    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IC9L30327Repository _IC9L30327 = null;
        public IC9L30327Repository IC9L30327
        {
            get { return _IC9L30327 ?? (_IC9L30327 = new IC9L30327Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30327_エリア情報一覧取得IFのデータアクセスクラス
    /// </summary>
    public class IC9L30327Repository : BaseRepository, IIC9L30327Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30327Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 指定エリア内の顧客情報一覧の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="areaCd">エリアコード</param>
        /// <param name="startindex">リスト取得開始位置</param>
        /// <param name="getcount">リスト要求数</param>
        /// <returns></returns>
        public List<IC9L30327_DTO> GetCustomerInfo(string kaisyaCd, string tenpoCd, string areaCd, string startindex, string getcount)
        {
            bool blnlimit = false;
            DataTable dt = new DataTable();

            blnlimit = (!string.IsNullOrEmpty(startindex) && !string.IsNullOrEmpty(getcount));

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                //DbCommand cmd = this.Connection.CreateCommand();
                cmd.CommandText = @"--指定エリア内の顧客情報一覧の取得(IC9L30327)";

                cmd.CommandText += blnlimit? @"
                    SELECT * FROM (" : string.Empty;
            
                cmd.CommandText += @"

                    SELECT
                      ROWNUM ROW_ID,
                      L310T.CD_RTT,
                      L310T.NO_RCHIP,
                      L310T.KB_RCHIP,
                      L310T.CD_CSTMR,
                      L240V.KN_OKYAKUME MEI,
                      L240V.KN_OKYAKUSE SEI,
                      L240V.KJ_OKYAKUM  SEIMEI,
                      NVL(L241V.MJ_SSKAOIMG, '') MJ_SKAOIMG,
                      CASE WHEN L240V.FG_RYUUI = '1' OR L240V.CD_TODOID = 1 OR TRIM(NVL(L240V.KJ_KYAYOBI1,'') || NVL(L240V.KJ_KYAYOBI2, '')) is not null THEN '1'
                      ELSE '0' END FG_RYUUI
                      --L240V.FG_RYUUI
                    FROM
                      TVWL310T L310T
                    INNER JOIN TVWL240V L240V
                            ON L310T.CD_RTT = L240V.CD_RTT
                    LEFT  JOIN TVWL241V L241V
                            ON L240V.CD_RTT   = L241V.CD_RTT
                           AND L310T.CD_CSTMR = L241V.CD_CSTMR
                    WHERE
                          L310T.CD_KAISYA   = :CD_KAISYA
                      AND L310T.CD_TENPO    = :CD_TENPO
                      AND L310T.DD_TAITEN  IS NULL
                      AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                      AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                      AND L310T.CD_TAREA    = :CD_TAREA
                      AND L310T.KB_DELETE   = :KB_DELETE
                    ORDER BY
                      L240V.KJ_SIYOM, L310T.CD_RTT, L310T.NO_RCHIP";

                cmd.CommandText += blnlimit ? @") WHERE ROW_ID BETWEEN :decStart AND :decEnd " : string.Empty;

                // パラメータ設定
                if (blnlimit)
                {
                    decimal decStart = decimal.Parse(startindex);
                    decimal decEnd = decStart + decimal.Parse(getcount) -1;
                    cmd.Add(":decStart", decStart);
                    cmd.Add(":decEnd", decEnd);
                }
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_TAREA", areaCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                // コマンド実行
                this.Fill(dt, cmd);

                List<IC9L30327_DTO> list = new List<IC9L30327_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<IC9L30327_DTO>(list, dt);

                return list;
            }
        }

        #endregion
    }
}
