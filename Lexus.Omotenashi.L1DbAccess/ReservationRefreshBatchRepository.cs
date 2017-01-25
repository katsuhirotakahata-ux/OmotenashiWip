using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess
{
    class ReservationRefreshBatchRepository : BaseRepository, IReservationRefreshBatchRepository
    {
        #region コンストラクタ
        public ReservationRefreshBatchRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理日</param>
        /// <returns>検索した他シスＤＢのリスト</returns>
        public List<GetReservationBatchDTO> ReservationRefresh(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            var lstSmb = GetReservationBatchFromOmotenashi(CD_Kaisya, CD_Tenpo, DD_CurrentDate);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return lstSmb;
        }

        #region 来店予定DB取得メソッド
        /// <summary>
        /// 来店予定DBから予定日が処理日以降を抽出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <returns>検索した来店予定DBのリスト</returns>
        private List<GetReservationBatchDTO> GetReservationBatchFromOmotenashi(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.CD_KAISYA");                                                  //来店予定DB.会社コード
            sb.AppendLine(",S.CD_TENPO");                                                   //来店予定DB.店舗コード
            sb.AppendLine(",S.CD_YOYAKU NO_YOYAKUID");                                      //来店予定DB.予約ID
            sb.AppendLine(",S.DT_YOYAKU DD_YOTEI");                                         //来店予定DB.来店日付
            sb.AppendLine(",S.CD_OKYAKU");                                                  //来店予定DB.お客様コード
            sb.AppendLine(",KF.DD_SEINEN");                                                 //顧客付加DB.生年月日
            sb.AppendLine(",KF.KB_SEIBETU");                                                //顧客付加DB.性別
            sb.AppendLine(",KF.NO_KEITAI");                                                 //顧客付加DB.携帯電話番号
            sb.AppendLine(",FF.DD_SEINEN2 FMLBTHCNT");                                      //家族DB.生年月日
            sb.AppendLine(",SR22.MJ_FRAMEKAT");                                             //車両基本DB.フレーム型式
            sb.AppendLine(",SR22.NO_FRAME");                                                //車両基本DB.フレームＮＯ
            sb.AppendLine(",SF.CD_HANKAISY");                                               //車両付加DB.販売会社
            sb.AppendLine(",SF.CD_HANTENPO");                                               //車両付加DB.販売店舗コード
            sb.AppendLine(",SF.MJ_SIYOSYA");                                                //車両付加DB.使用者
            sb.AppendLine(",SF.DD_SAISINNK");                                               //車両付加DB.最新入庫日
            sb.AppendLine(",ECARE.DT_WNGHASEI");                                            //ｅケアＷＮＧＤＢ.WNG発生日時
            sb.AppendLine(",CY.KB_KYAYOBI1");                                               //顧客メモDB.顧客予備区分１
            sb.AppendLine(",CY.KB_KYAYOBI2");                                               //顧客メモDB.顧客予備区分２
            sb.AppendLine(",CY.KB_KYAYOBI3");                                               //顧客メモDB.顧客予備区分３
            sb.AppendLine(",CY.KB_KYAYOBI4");                                               //顧客メモDB.顧客予備区分４
            sb.AppendLine(",CY.KB_KYAYOBI5");                                               //顧客メモDB.顧客予備区分５
            sb.AppendLine(",CY.KB_KYAYOBI6");                                               //顧客メモDB.顧客予備区分６
            sb.AppendLine(",CY.KB_KYAYOBI7");                                               //顧客メモDB.顧客予備区分７
            sb.AppendLine(",CY.KB_KYAYOBI8");                                               //顧客メモDB.顧客予備区分８
            sb.AppendLine(",CY.KB_KYAYOBI9");                                               //顧客メモDB.顧客予備区分９
            sb.AppendLine(",CY.KB_KYAYOB10");                                               //顧客メモDB.顧客予備区分１0
            sb.AppendLine(" FROM TVWL101T S ");
            sb.AppendLine(" LEFT JOIN TBAZ017M@ai21j SR22 ON SR22.CD_KAISYA=S.CD_KAISYA AND SR22.CD_NORIKUSI=S.CD_NORIKUSI AND SR22.KB_NOSYASYU=S.KB_NOSYASYU AND SR22.CD_NOGYOTAI=S.CD_NOGYOTAI AND SR22.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN TBAZ001M@ai21j KF ON KF.CD_KAISYA=S.CD_KAISYA AND KF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ015M@ai21j CY ON CY.CD_KAISYA=S.CD_KAISYA AND CY.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ018M@ai21j SF ON SF.CD_KAISYA=S.CD_KAISYA AND SF.CD_OKYAKU=S.CD_OKYAKU AND SF.CD_NORIKUSI=S.CD_NORIKUSI AND SF.KB_NOSYASYU=S.KB_NOSYASYU AND SF.CD_NOGYOTAI=S.CD_NOGYOTAI AND SF.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,CD_OKYAKU,COUNT(DD_SEINEN) DD_SEINEN2 FROM TBAZ016M@ai21j GROUP BY CD_KAISYA,CD_OKYAKU) FF ON FF.CD_KAISYA=S.CD_KAISYA AND FF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,MJ_FRAMEKAT,NO_FRAME,MAX(DT_WNGHASEI) DT_WNGHASEI FROM TVWL901T GROUP BY CD_KAISYA,MJ_FRAMEKAT,NO_FRAME) ECARE ON ECARE.CD_KAISYA=S.CD_KAISYA AND ECARE.MJ_FRAMEKAT=SR22.MJ_FRAMEKAT AND ECARE.NO_FRAME = SR22.NO_FRAME");

            sb.AppendLine(" WHERE S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_NowDate1 ");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_NowDate1", DD_CurrentDate);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            //家族情報がある場合、家族の誕生日のリストを追加する
            foreach (var item in list.Where(a => a.FMLBTHCNT > 0))
            {
                item.FMLBTHS = GetCustomerFamilyBirthday(item.CdKaisya, item.CDOKYAKU);
            }

            return list;
        }

        /// <summary>
        /// 家族DBから家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <returns>家族の誕生日</returns>
        public List<string> GetCustomerFamilyBirthday(string cdKaisya, string cdOkyaku)
        {
            if (string.IsNullOrEmpty(cdOkyaku))
            {
                return null;
            }
            string sql =
                "SELECT t1.DD_SEINEN DD_SEINEN "
              + "FROM TBAZ016M@ai21j t1 "
              + "WHERE t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            var lstFamilyBirthday = new List<string>();
            foreach (DataRow field in dt.Rows)
            {
                string birthday = field[0].ToString();
                if (birthday != "00000000") 
                {
                    lstFamilyBirthday.Add(birthday);
                }
            }
            return lstFamilyBirthday;
            
        }

        #endregion
    }
}
