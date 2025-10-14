using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// SC9L20117_のデータアクセスクラス
    /// </summary>
    class SC9L20117Repository : BaseRepository, ISC9L20117Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20117Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// 洗車情報を取得
        /// </summary>
        /// <returns>洗車情報</returns>
        public DataTable GetWashCarInfo()
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("  SELECT  ");
            sb.AppendLine("    ROWNUM  ");
            sb.AppendLine("    , L315T.CD_RTT AS CD_RTT_WASHL  ");
            sb.AppendLine("    , L306T.CD_RTT AS CD_RTT_CARS  ");
            sb.AppendLine("    , L225T.MJ_UMOKUTEKI AS MJ_UMOKUTEKI  ");
            sb.AppendLine("    , CASE WHEN L225T.DT_UKETSIKE IS NOT NULL THEN TO_CHAR(L225T.DT_UKETSIKE,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_UKETSIKE  ");
            sb.AppendLine("    , L315T.CD_VCL AS CD_VCL  ");
            sb.AppendLine("    , L011T.KJ_RIKUSIM AS KJ_RIKUSIM  ");
            sb.AppendLine("    , L011T.KB_NOSYASYU AS KB_NOSYASYU  ");
            sb.AppendLine("    , L011T.CD_NOGYOTAI AS CD_NOGYOTAI  ");
            sb.AppendLine("    , L011T.NO_NOSEIRI AS NO_NOSEIRI  ");
            sb.AppendLine("    , CASE WHEN L225T.DT_KENTI IS NOT NULL THEN TO_CHAR(L225T.DT_KENTI,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_KENTI  ");
            sb.AppendLine("    , L315T.NO_WASH AS NO_WASH  ");
            sb.AppendLine("    , L315T.DD_WASHPLAN AS DD_WASHPLAN  ");
            sb.AppendLine("    , L315T.CD_YOYAKU AS CD_YOYAKU  ");
            sb.AppendLine("    , CASE  ");
            sb.AppendLine("      WHEN L315T.KB_RESERV = '01'  ");
            sb.AppendLine("      THEN '01:無料'  ");
            sb.AppendLine("      WHEN L315T.KB_RESERV = '02'  ");
            sb.AppendLine("      THEN '02:予約'  ");
            sb.AppendLine("      END KB_YOYAKU  ");
            sb.AppendLine("    , CASE  ");
            sb.AppendLine("      WHEN L315T.KB_LINK = '01'  ");
            sb.AppendLine("      THEN '01:SMB'  ");
            sb.AppendLine("      WHEN L315T.KB_LINK = '02'  ");
            sb.AppendLine("      THEN '02:おもてなし'  ");
            sb.AppendLine("      END AS KB_LINK  ");
            sb.AppendLine("    , CASE WHEN L315T.DT_WORKCOMP IS NOT NULL THEN TO_CHAR(L315T.DT_WORKCOMP,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_WORKCOMP  ");
            sb.AppendLine("    , CASE  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '10'  ");
            sb.AppendLine("      THEN '10：整備待ち'  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '11'  ");
            sb.AppendLine("      THEN '11：整備中'  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '12'  ");
            sb.AppendLine("      THEN '12：整備完了'  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '20'  ");
            sb.AppendLine("      THEN '20：洗車待ち'  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '21'  ");
            sb.AppendLine("      THEN '21：洗車中'  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '22'  ");
            sb.AppendLine("      THEN '22：洗車完了'  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '30'  ");
            sb.AppendLine("      THEN '30：拭上待ち'  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '31'  ");
            sb.AppendLine("      THEN '31：拭上中'  ");
            sb.AppendLine("      WHEN L313T.CD_STTSWORK = '32'  ");
            sb.AppendLine("      THEN '32：拭上完了'  ");
            sb.AppendLine("      END AS CD_STTSWORK  ");
            sb.AppendLine("    , L313T.NO_WORKACT AS NO_WORKACT  ");
            sb.AppendLine("    , CASE WHEN L313T.DT_MAINTST IS NOT NULL THEN TO_CHAR(L313T.DT_MAINTST,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_MAINTST  ");
            sb.AppendLine("    , CASE WHEN L313T.DT_MAINTED IS NOT NULL THEN TO_CHAR(L313T.DT_MAINTED,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_MAINTED  ");
            sb.AppendLine("    , CASE  ");
            sb.AppendLine("      WHEN L313T.CD_MAINTSTAT = '01'  ");
            sb.AppendLine("      THEN '01:待ち'  ");
            sb.AppendLine("      WHEN L313T.CD_MAINTSTAT = '10'  ");
            sb.AppendLine("      THEN '10:作業中'  ");
            sb.AppendLine("      WHEN L313T.CD_MAINTSTAT = '30'  ");
            sb.AppendLine("      THEN '30:完了'  ");
            sb.AppendLine("      ELSE L313T.CD_MAINTSTAT  ");
            sb.AppendLine("      END CD_MAINTSTAT  ");
            sb.AppendLine("    , CASE WHEN L313T.DT_WASHST IS NOT NULL THEN TO_CHAR(L313T.DT_WASHST,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_WASHST  ");
            sb.AppendLine("    , CASE WHEN L313T.DT_WASHED IS NOT NULL THEN TO_CHAR(L313T.DT_WASHED,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_WASHED  ");
            sb.AppendLine("    , CASE  ");
            sb.AppendLine("      WHEN L313T.CD_WASHSTAT = '01'  ");
            sb.AppendLine("      THEN '01:待ち'  ");
            sb.AppendLine("      WHEN L313T.CD_WASHSTAT = '10'  ");
            sb.AppendLine("      THEN '10:作業中'  ");
            sb.AppendLine("      WHEN L313T.CD_WASHSTAT = '30'  ");
            sb.AppendLine("      THEN '30:完了'  ");
            sb.AppendLine("      ELSE L313T.CD_WASHSTAT  ");
            sb.AppendLine("      END CD_WASHSTAT  ");
            sb.AppendLine("    , L313T.CD_WASHSYAIN AS CD_WASHSYAIN  ");
            sb.AppendLine("    , CASE WHEN L224VAWASH.KJ_SYAINMEI IS NOT NULL THEN L313T.CD_WASHSYAIN|| '：' ||L224VAWASH.KJ_SYAINMEI ELSE L313T.CD_WASHSYAIN END  AS KJ_WASHSYAIN  ");
            sb.AppendLine("    , CASE WHEN L313T.DT_WIPEST IS NOT NULL THEN TO_CHAR(L313T.DT_WIPEST,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_WIPEST  ");
            sb.AppendLine("    , CASE WHEN L313T.DT_WIPEED IS NOT NULL THEN TO_CHAR(L313T.DT_WIPEED,'YYYY/MM/DD HH24:MI:SS') ELSE '' END AS DT_WIPEED  ");
            sb.AppendLine("    , CASE  ");
            sb.AppendLine("      WHEN L313T.CD_WIPESTAT = '01'  ");
            sb.AppendLine("      THEN '01:待ち'  ");
            sb.AppendLine("      WHEN L313T.CD_WIPESTAT = '10'  ");
            sb.AppendLine("      THEN '10:作業中'  ");
            sb.AppendLine("      WHEN L313T.CD_WIPESTAT = '30'  ");
            sb.AppendLine("      THEN '30:完了'  ");
            sb.AppendLine("      ELSE L313T.CD_WIPESTAT  ");
            sb.AppendLine("      END CD_WIPESTAT  ");
            sb.AppendLine("    , L313T.CD_WIPESYAIN AS CD_WIPESYAIN  ");
            sb.AppendLine("    , CASE WHEN L224VWIPE.KJ_SYAINMEI IS NOT NULL THEN L313T.CD_WIPESYAIN|| '：' ||L224VWIPE.KJ_SYAINMEI ELSE L313T.CD_WIPESYAIN END AS KJ_WIPESYAIN  ");
            sb.AppendLine("    , L315T.KB_SCSUPPORT ");
            sb.AppendLine("  FROM  ");
            sb.AppendLine("    ");
            sb.AppendLine("    TVWL315T L315T  ");
            sb.AppendLine("  LEFT JOIN TVWL313T L313T  ");
            sb.AppendLine("    ON  L315T.CD_HANBAITEN = L313T.CD_HANBAITEN  ");
            sb.AppendLine("    AND L315T.CD_VCL = L313T.CD_VCL  ");
            sb.AppendLine("    AND L315T.DD_WASHPLAN = L313T.DD_WASHPLAN  ");
            sb.AppendLine("    AND L315T.NO_WASH = L313T.NO_WASH  ");
            sb.AppendLine("  LEFT JOIN TVWL225T L225T  ");
            sb.AppendLine("    ON  L315T.CD_HANBAITEN  = L225T.CD_HANBAITEN  ");
            sb.AppendLine("    AND L315T.CD_KAISYA  = L225T.CD_KAISYA  ");
            sb.AppendLine("    AND L315T.CD_RTT     = L225T.CD_RTT  ");
            sb.AppendLine("    AND L315T.CD_RTT     = L225T.CD_RTT  ");
            sb.AppendLine("  LEFT JOIN TVWL306T L306T  ");
            sb.AppendLine("    ON  L306T.CD_HANBAITEN  = L225T.CD_HANBAITEN  ");
            sb.AppendLine("    AND L306T.CD_KAISYA  = L225T.CD_KAISYA  ");
            sb.AppendLine("    AND L306T.CD_RTT     = L225T.CD_RTT  ");
            sb.AppendLine("  LEFT JOIN TVWL224V L224VWIPE  ");
            sb.AppendLine("    ON  L313T.CD_HANBAITEN = L224VWIPE.CD_HANBAITEN  ");
            sb.AppendLine("    AND L313T.CD_KAISYA = L224VWIPE.CD_KAISYA  ");
            sb.AppendLine("    AND L313T.CD_WIPESYAIN = L224VWIPE.CD_SYAIN  ");
            sb.AppendLine("  LEFT JOIN TVWL224V L224VAWASH  ");
            sb.AppendLine("    ON  L313T.CD_HANBAITEN = L224VAWASH.CD_HANBAITEN  ");
            sb.AppendLine("    AND L313T.CD_KAISYA = L224VAWASH.CD_KAISYA  ");
            sb.AppendLine("    AND L313T.CD_WASHSYAIN = L224VAWASH.CD_SYAIN  ");
            sb.AppendLine("  LEFT JOIN TVWL011T L011T  ");
            sb.AppendLine("    ON  L315T.CD_HANBAITEN = L011T.CD_HANBAITEN  ");
            sb.AppendLine("    AND L315T.CD_VCL = L011T.CD_VCL  ");
            sb.AppendLine("  WHERE  ");
            sb.AppendLine("    L315T.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("    AND L315T.DD_WASHPLAN = TO_CHAR(SYSDATE, 'yyyyMMdd')  ");
            sb.AppendLine("    AND L315T.KB_DELETE = '0'  ");
            sb.AppendLine("    AND (L313T.CD_WIPESTAT in('01','10') or L313T.CD_WIPESTAT IS NULL)  ");
            sb.AppendLine("  ORDER BY  ");
            sb.AppendLine("    L315T.CD_HANBAITEN, L315T.DT_WORKCOMP ASC  "); 

            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }
        #endregion

        
    }
}
