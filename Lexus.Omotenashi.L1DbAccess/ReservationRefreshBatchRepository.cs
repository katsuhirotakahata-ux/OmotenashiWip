using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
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
            var lstResult = GetReservationBatchFromOmotenashi(CD_Kaisya, CD_Tenpo, DD_CurrentDate);

            //ai,icjから顧客車両情報を取得
            GetCustomerInfo(CD_Kaisya, lstResult);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return lstResult;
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
            sb.AppendLine(",S.CD_VCL");                                                     //来店予定DB.車両ID
            sb.AppendLine(",S.CD_CSTMR");                                                   //来店予定DB.顧客ID
            sb.AppendLine(",C.KJ_KYAYOBI1 KB_KYAYOBI1");                                    //おもてなし_顧客基本.顧客予備区分値1
            sb.AppendLine(",C.KJ_KYAYOBI2 KB_KYAYOBI2");                                    //おもてなし_顧客基本.顧客予備区分値2
            sb.AppendLine(" FROM TVWL101T S ");
            sb.AppendLine(" JOIN TVWL010T C ON C.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine(" AND C.CD_CSTMR = S.CD_CSTMR");

            sb.AppendLine(" WHERE S.CD_HANBAITEN=:CD_hanbaiten");
            sb.AppendLine(" AND S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_NowDate1 ");
            sb.AppendLine(" AND (S.KB_DELETE = '0' OR S.KB_DELETE IS NULL)");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_hanbaiten", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_NowDate1", DD_CurrentDate);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            return list;
        }

        /// <summary>
        /// 顧客情報の取得、ai → icj の順で取得
        /// </summary>
        /// <param name="CD_Kaisya"></param>
        /// <param name="reservations"></param>
        private void GetCustomerInfo(string CD_Kaisya, IEnumerable<GetReservationBatchDTO> reservations)
        {
            foreach (var rsv in reservations.Where(a => !string.IsNullOrEmpty(a.CDOKYAKU)))
            {
                BatchCustomerDTO customer = null;

                customer = GetCustomerFromAi21(CD_Kaisya, rsv.CDOKYAKU);
                if (customer == null)
                {
                    customer = GetCustomerFromIcj(CD_Kaisya, rsv.CDOKYAKU);
                    if (customer == null)
                    {
                        //TODO: from Noa
                    }
                }

                //来店予定情報に顧客情報を埋め込み
                FillCustomerData(rsv, customer);
            }
        }

        /// <summary>
        /// aiの顧客情報を取得
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Okyaku">お客様コード</param>
        /// <returns></returns>
        private BatchCustomerDTO GetCustomerFromAi21(string CD_Kaisya, string CD_Okyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");

            sb.AppendLine(" C2.DD_SEINEN");                 //顧客付加DB.生年月日

            sb.AppendLine(" FROM TBAZ000M C1");
            sb.AppendLine(" LEFT JOIN TBAZ001M C2 ON C2.CD_HANBAITEN=C1.CD_HANBAITEN ");
            sb.AppendLine("      AND C2.CD_KAISYA=C1.CD_KAISYA AND C2.CD_OKYAKU=C1.CD_OKYAKU");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("   C1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND C1.CD_KAISYA = :CD_Kaisya");
            sb.AppendLine(" AND C1.CD_OKYAKU = :CD_OKYAKU");
            sb.AppendLine(" AND C1.KB_KYAMASYO != '1'");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Okyaku", CD_Okyaku);

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var val = new BatchCustomerDTO();
            CommonUtil.SetDTOValueFromDataTable(val, dt);

            //家族誕生日の追加
            val.FMLBTHS = GetCustomerFamilyBirthday(CD_Kaisya, CD_Okyaku);

            //システム由来を1(ai21)に設定
            val.CD_SRCSYS = 1;

            return val;
        }

        /// <summary>
        /// i-crop-jの顧客情報を取得
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Okyaku">お客様コード</param>
        /// <returns></returns>
        private BatchCustomerDTO GetCustomerFromIcj(string CD_Kaisya, string CD_Okyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" C2.DD_SEINEN");                 //顧客付加DB.生年月日

            sb.AppendLine(" FROM TBTEC04G C1");
            sb.AppendLine(" LEFT JOIN TBTEC08G C2 ON C2.CD_HANBAITEN=C1.CD_HANBAITEN ");
            sb.AppendLine("      AND C2.CD_KAISYA=C1.CD_KAISYA AND C2.CD_OKYAKU=C1.CD_OKYAKU");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("   C1.CD_HANBAITEN=:CD_HANBAITEN");
            sb.AppendLine(" AND C1.CD_KAISYA=:CD_Kaisya");
            sb.AppendLine(" AND C1.CD_OKYAKU = :CD_Okyaku");
            sb.AppendLine(" AND C1.KB_KYAMASYO != '1'");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Okyaku", CD_Okyaku);

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var dto = new BatchCustomerDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            //家族誕生日の追加
            dto.FMLBTHS = GetCustomerFamilyBirthdayIcj(CD_Kaisya, CD_Okyaku);

            //システム由来を2(icj)に設定
            dto.CD_SRCSYS = 2;

            return dto;
        }

        /// <summary>
        /// 顧客情報を予約情報に移送
        /// </summary>
        /// <param name="reservation">予約情報</param>
        /// <param name="customer">顧客情報</param>
        private void FillCustomerData(GetReservationBatchDTO reservation, BatchCustomerDTO customer)
        {
            if (customer != null)
            {
                reservation.DDSEINEN = customer.DD_SEINEN;                         //顧客付加DB.生年月日
                reservation.FMLBTHS = customer.FMLBTHS;                            //家族DB.生年月日
            }
        }

        /// <summary>
        /// 家族DB(TBAZ016M)から家族の誕生日を取得します。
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
              + "FROM TBAZ016M t1 "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        
        /// <summary>
        /// 家族DB(ICJ:TBTEC10G)から家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <returns>家族の誕生日</returns>
        public List<string> GetCustomerFamilyBirthdayIcj(string cdKaisya, string cdOkyaku)
        {
            if (string.IsNullOrEmpty(cdOkyaku))
            {
                return null;
            }
            string sql =
                "SELECT t1.DD_SEINEN DD_SEINEN "
              + "FROM TBTEC10G t1 "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
