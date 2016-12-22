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

            using (DbCommand command = this.Connection.CreateCommand())
            {
                DbCommand cmd = this.Connection.CreateCommand();
                cmd.CommandText = @"--指定エリア内の顧客情報一覧の取得(IC9L30327)";

                cmd.CommandText += blnlimit? @"
                    SELECT * FROM (" : string.Empty;
            
                cmd.CommandText += @"
                    SELECT
                        ROWNUM ROW_ID, 
                    	L310T.CD_RTT,
                        CASE WHEN L227T.CD_CSTMR IS NULL THEN L225T.CD_CSTMR ELSE L227T.CD_CSTMR END CD_CSTMR,
                        CASE WHEN L225T.FG_NEW =:FG_NEW THEN '新規お客様' ELSE CASE WHEN L225T.KB_ONAJI =:KB_ONAJI THEN L225T.KN_OKYAKUSE ELSE L225T.KN_SIYOSEI END END SEI,
                        CASE WHEN L225T.FG_NEW =:FG_NEW THEN ''           ELSE CASE WHEN L225T.KB_ONAJI =:KB_ONAJI THEN L225T.KN_OKYAKUME ELSE L225T.KN_SIYOMEI END END MEI,
                    	NVL(L226T.MJ_SKAOIMG, '') MJ_SKAOIMG,
                    	L225T.FG_RYUUI 
                    FROM 
                      TVWL310T L310T 
                    INNER JOIN TVWL225T L225T ON L310T.CD_RTT = L225T.CD_RTT
                    LEFT JOIN TVWL227T L227T ON L227T.CD_RTT = L310T.CD_RTT AND L227T.CD_CSTMR = L310T.CD_CSTMR 
                    LEFT JOIN TVWL226T L226T ON L227T.CD_KAOTUTI = L226T.CD_KAOTUTI
                    WHERE
                            L310T.CD_KAISYA =:CD_KAISYA 
                        AND L310T.CD_TENPO  =:CD_TENPO 
                        AND L310T.DD_TAITEN IS NULL 
                        AND L310T.KB_RCHIP  =:KB_RCHIP  
                        AND L310T.CD_TAREA  =:CD_TAREA 
                        AND L310T.KB_DELETE =:KB_DELETE 
                    ORDER BY 
                      L310T.CD_RTT DESC ";

                #region oldSQL
                //SELECT
                    //    ROWNUM ROW_ID, 
                    //    L310T.CD_RTT,
                    //    L227T.CD_CSTMR,
                    //    CASE WHEN KB_ONAJI = '1' THEN L225T.KN_OKYAKUSE ELSE L225T.KN_SIYOSEI END SEI,
                    //    CASE WHEN KB_ONAJI = '1' THEN L225T.KN_OKYAKUME ELSE L225T.KN_SIYOMEI END MEI,
                    //    NVL(L226T.MJ_SKAOIMG, '') MJ_SKAOIMG,
                    //    L225T.FG_RYUUI 
                    //FROM 
                    //  TVWL310T L310T 
                    //INNER JOIN TVWL225T L225T ON L310T.CD_RTT = L225T.CD_RTT
                    //LEFT JOIN TVWL227T L227T ON L227T.CD_RTT = L310T.CD_RTT AND L227T.CD_CSTMR = L310T.CD_CSTMR 
                    //LEFT JOIN TVWL226T L226T ON L227T.CD_KAOTUTI = L226T.CD_KAOTUTI
                    //WHERE
                    //        L310T.CD_KAISYA = :CD_KAISYA 
                    //    AND L310T.CD_TENPO  = :CD_TENPO 
                    //    AND L310T.DD_TAITEN IS NULL 
                    //    AND L310T.KB_RCHIP  = :KB_RCHIP  
                    //    AND L310T.CD_TAREA = :CD_TAREA 
                    //    AND L310T.KB_DELETE = :KB_DELETE 
                    //ORDER BY 
                //  L310T.CD_RTT DESC ";
                #endregion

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
                cmd.Add(":KB_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":CD_TAREA", areaCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_ONAJI", L2Constant.TVWL225TConst.KB_ONAJI.Same);
                cmd.Add(":FG_NEW", L2Constant.TVWL225TConst.FG_NEW.New);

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
