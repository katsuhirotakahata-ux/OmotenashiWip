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
    class GetReservationBatchRepository : BaseRepository, IGetReservationBatchRepository
    {
        #region コンストラクタ
        public GetReservationBatchRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// SMBの予約情報を抽出し、ストール予約テーブルの更新日時の昇順でリストを返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　ストール予約テーブルの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　ストール予約テーブルの入庫、出庫予定日が処理当日以降のもの
        /// 整列条件：SMB更新日時の昇順（一番新しい更新日時を最新更新日マスタに登録するため）
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_NowDate">処理当日</param>
        /// <param name="CD_Kaisya">最新更新日自</param>
        /// <param name="CD_Kaisya">最新更新日至</param>
        /// <returns>検索した他シスＤＢのリスト</returns>
        public List<GetReservationBatchDTO> GetReservationBatch(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.DT_NYUUKOYT");
            sb.AppendLine(",S.DT_SYUKOYT");
            sb.AppendLine(",NVL(R.DD_YOTEI,TO_CHAR(CASE WHEN S.KB_NOUSYA='3' THEN S.DT_SYUKOYT ELSE S.DT_NYUUKOYT END,'YYYYMMDD')) DD_YOTEI");
            sb.AppendLine(",NVL(R.TM_YOTEI,TO_CHAR(CASE WHEN S.KB_NOUSYA='3' THEN S.DT_SYUKOYT ELSE S.DT_NYUUKOYT END,'HH24MI')) TM_YOTEI");
            sb.AppendLine(",SR.DT_SIYOST");
            sb.AppendLine(",SR.DT_SIYOED");
            sb.AppendLine(",R.CD_KATUMOKU");
            sb.AppendLine(",S.KB_NOUSYA");
            sb.AppendLine(",CM.MJ_KUBUNNAI MJ_NOUSYA");
            sb.AppendLine(",SR.NO_SAGYJUN");
            sb.AppendLine(",SR.KB_KOUTEI");
            sb.AppendLine(",R.KB_SNYUUKO");
            sb.AppendLine(",SR.KB_NYUUKO");
            sb.AppendLine(",SR.NO_SYOHIN");
            sb.AppendLine(",TSM.KJ_SYOHINM");
            sb.AppendLine(",SR.CD_TEITENSB");
            sb.AppendLine(",TSB.KJ_SEIBIMEI");
            sb.AppendLine(",D.DT_YOYAKSTA");
            sb.AppendLine(",DM.MJ_DAISYAME");
            //sb.AppendLine(",DM.CD_NORIKUSI CD_DNORIKUSI");
            //sb.AppendLine(",RKDD.KJ_RIKUSIM KJ_DRIKUSIM");
            //sb.AppendLine(",DM.KB_NOSYASYU KB_DNOSYASYU");
            //sb.AppendLine(",DM.CD_NOGYOTAI CD_DNOGYOTAI");
            //sb.AppendLine(",DM.NO_NOSEIRI NO_DNOSEIRI");
            sb.AppendLine(",S.MJ_ICHKKKJ");
            sb.AppendLine(",S.CD_NORIKUSI");
            sb.AppendLine(",RKD.KJ_RIKUSIM");
            sb.AppendLine(",S.KB_NOSYASYU");
            sb.AppendLine(",S.CD_NOGYOTAI");
            sb.AppendLine(",S.NO_NOSEIRI");
            sb.AppendLine(",SR22.MJ_SYAMEI");
            sb.AppendLine(",SR22.CD_COLOR");
            sb.AppendLine(",SYND.KJ_SYAINMEI");
            sb.AppendLine(",SYND.CD_SYAIN");
            sb.AppendLine(",SR22.KB_SINCYU");
            sb.AppendLine(",SYND2.KJ_SYAINMEI STALL_KJ_SYAINMEI");
            sb.AppendLine(",TO_CHAR(SR22.DD_SYODOTOR,'YYYY/MM/DD') DD_SYODOTOR");
            sb.AppendLine(",TO_CHAR(SR22.DD_SYKNMANR,'YYYY/MM/DD') DD_SYKNMANR");
            sb.AppendLine(",SD.MJ_SNTAGYME");
            sb.AppendLine(",REPLACE(JYM.MJ_ZYUYOMEM,CHR(10),' ') MJ_ZYUYOMEM");
            sb.AppendLine(",NYKR.NU_SOUKOUKM");
            sb.AppendLine(",TM.KJ_TENPOMEI");
            sb.AppendLine(",TM2.KJ_TENPOMEI MJ_STAFFTEN");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.NO_YOYAKUID");
            sb.AppendLine(",S.CD_OKYAKU");
            sb.AppendLine(",S.MJ_YOYKMEMO");
            sb.AppendLine(",SR.CD_YOYKMSAI");
            sb.AppendLine(",EP.CD_SYAIN STALL_SYAIN");
            sb.AppendLine(",SYNS.KJ_SYAINMEI STALL_SYAINM");
            sb.AppendLine(",SR.MJ_GYME");
            sb.AppendLine(",NVL(S.NO_YOYAKUID,R.CD_RAITENID) CD_RAITENID");
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOST,'YYYYMMDD') H_DATE");
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOST,'HH24MI') H_TIME");
            sb.AppendLine(",SY3.KJ_SYAINMEI H_STAFF");
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOST,'YYYYMMDD') N_DATE");
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOST,'HH24MI') N_TIME");
            sb.AppendLine(",SY4.KJ_SYAINMEI N_STAFF");
            sb.AppendLine(",NVL(R2.DD_YOTEI,TO_CHAR(S.DT_SYUKOYT,'YYYYMMDD')) W_DATE");
            sb.AppendLine(",NVL(R2.TM_YOTEI,TO_CHAR(S.DT_SYUKOYT,'HH24MI')) W_TIME");
            sb.AppendLine(",KM.KN_OKYAKUSE");
            sb.AppendLine(",KM.KN_OKYAKUME");
            sb.AppendLine(",KM.KJ_OKYAKUM1");
            sb.AppendLine(",KM.KJ_OKYAKUM2");
            sb.AppendLine(",KM.NO_TEL");
            sb.AppendLine(",KF.DD_SEINEN");
            sb.AppendLine(",FF.DD_SEINEN2 FMLBTHCNT");
            sb.AppendLine(",TO_CHAR(SF.DD_NOUSYA,'YYYY/MM/DD') DD_NOUSYA");
            sb.AppendLine(",TMHN.KJ_TENTANMS");
            sb.AppendLine(",TSA.CD_SVKATEGR");
            sb.AppendLine(",TSA.MJ_KATEGRME");
            sb.AppendLine(",S.DT_KOSIN");
            sb.AppendLine(",SF.MJ_SIYOSYA");
            sb.AppendLine(",SF.DD_SAISINNK");
            sb.AppendLine(",SR22.MJ_FRAMEKAT");
            sb.AppendLine(",SR22.NO_FRAME");
            sb.AppendLine(",ECARE.DT_WNGHASEI");
            sb.AppendLine(",CY.KB_KYAYOBI1");
            sb.AppendLine(",CY.KB_KYAYOBI2");
            sb.AppendLine(",CY.KB_KYAYOBI3");
            sb.AppendLine(",CY.KB_KYAYOBI4");
            sb.AppendLine(",CY.KB_KYAYOBI5");
            sb.AppendLine(",CY.KB_KYAYOBI6");
            sb.AppendLine(",CY.KB_KYAYOBI7");
            sb.AppendLine(",CY.KB_KYAYOBI8");
            sb.AppendLine(",CY.KB_KYAYOBI9");
            sb.AppendLine(",CY.KB_KYAYOB10");
            sb.AppendLine(" FROM TBSA001G@ai21j S ");
            sb.AppendLine(" LEFT JOIN TBSA003G@ai21j SD ON SD.CD_KAISYA=S.CD_KAISYA AND SD.CD_TENPO=S.CD_TENPO AND SD.NO_YOYAKUID=S.NO_YOYAKUID AND SD.MJ_SAKUJYO='0'");
            sb.AppendLine(" LEFT JOIN TBSA005G@ai21j SR ON SR.CD_KAISYA=S.CD_KAISYA AND SR.CD_TENPO=S.CD_TENPO AND SR.NO_YOYAKUID=S.NO_YOYAKUID AND SR.MJ_SAKUJYO='0' AND SR.NO_SAGYJUN='1' ");
            sb.AppendLine(" LEFT JOIN (SELECT * FROM TBSA005G@ai21j WHERE KB_KOUTEI='2' AND MJ_SAKUJYO='0') S2 ON S2.CD_KAISYA=S.CD_KAISYA AND S2.CD_TENPO=S.CD_TENPO AND S2.NO_YOYAKUID=S.NO_YOYAKUID");
            sb.AppendLine(" LEFT JOIN (SELECT * FROM TBSA005G@ai21j WHERE KB_KOUTEI='3' AND MJ_SAKUJYO='0') S3 ON S3.CD_KAISYA=S.CD_KAISYA AND S3.CD_TENPO=S.CD_TENPO AND S3.NO_YOYAKUID=S.NO_YOYAKUID");
            sb.AppendLine(" LEFT JOIN TBTLC14G@ai21j R ON R.CD_KAISYA=S.CD_KAISYA AND R.CD_TENPO=S.CD_TENPO AND R.NO_YOYAKUID=S.NO_YOYAKUID AND R.KB_SNYUUKO <> '9'");
            sb.AppendLine(" LEFT JOIN TBTLC14G@ai21j R2 ON R2.CD_KAISYA=S.CD_KAISYA AND R2.CD_TENPO=S.CD_TENPO AND R2.NO_YOYAKUID=S.NO_YOYAKUID AND R2.KB_SNYUUKO <> '9' AND R2.CD_KATUMOKU='14'");
            sb.AppendLine(" LEFT JOIN TBV0231M@ai21j CM ON CM.CD_KAISYA=S.CD_KAISYA AND CM.MJ_KUBUNID='0030' AND CM.MJ_BLOCKID='09' AND CM.CD_KUBUN=S.KB_NOUSYA");
            sb.AppendLine(" LEFT JOIN TBSA015M@ai21j TSM ON TSM.CD_KAISYA=SR.CD_KAISYA AND TSM.CD_TENPO=SR.CD_TENPO AND TSM.NO_SYOHIN=SR.NO_SYOHIN");
            sb.AppendLine(" LEFT JOIN TBSA006M@ai21j TSA ON TSA.CD_KAISYA=TSM.CD_KAISYA AND TSA.CD_SVKATEGR=TSM.CD_SVKATEGR AND TSA.MJ_YOYKRNKE='1'");
            sb.AppendLine(" LEFT JOIN TBFY222M@ai21j TSB ON TSB.CD_KAISYA=SR.CD_KAISYA AND TSB.CD_TEITENSB=SR.CD_TEITENSB AND TSB.KB_DUO='6'");
            sb.AppendLine(" LEFT JOIN TBFY232M@ai21j TSS ON TSS.CD_KAISYA=SR.CD_KAISYA AND TSS.KB_NYUUKO=SR.KB_NYUUKO AND SR.MJ_SAKUJYO='0' AND SR.NO_SAGYJUN='1' ");
            sb.AppendLine(" LEFT JOIN TBTPK00G@ai21j D ON D.CD_KAISYA=S.CD_KAISYA AND D.CD_SYUTENPO=S.CD_TENPO AND D.CD_OKYAKU=S.CD_OKYAKU AND TO_CHAR(D.DT_YOYAKSTA,'YYYY/MM/DD') <= TO_CHAR(S.DT_NYUUKOYT,'YYYY/MM/DD') AND TO_CHAR(D.DT_YOYAKEND,'YYYY/MM/DD') >= TO_CHAR(S.DT_NYUUKOYT,'YYYY/MM/DD') ");
            sb.AppendLine(" LEFT JOIN TBTPK01M@ai21j DM ON DM.CD_KAISYA=D.CD_KAISYA AND DM.CD_SYUTENPO=D.CD_SYUTENPO AND DM.NO_DAISYA=D.NO_DAISYA");
            //sb.AppendLine(" LEFT JOIN TBV0213M@ai21j RKDD ON RKDD.CD_KAISYA=DM.CD_KAISYA AND RKDD.CD_RIKUSI=DM.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBAZ017M@ai21j SR22 ON SR22.CD_KAISYA=S.CD_KAISYA AND SR22.CD_NORIKUSI=S.CD_NORIKUSI AND SR22.KB_NOSYASYU=S.KB_NOSYASYU AND SR22.CD_NOGYOTAI=S.CD_NOGYOTAI AND SR22.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TM ON TM.CD_KAISYA=S.CD_KAISYA AND TM.CD_TENPO=S.CD_TENPO");
            sb.AppendLine(" LEFT JOIN TBAZ006M@ai21j KTD ON KTD.CD_KAISYA=S.CD_KAISYA AND KTD.CD_OKYAKU=S.CD_OKYAKU AND (KTD.KB_TANTOBUN='1' OR KTD.KB_TANTOBUN IS NULL)");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TM2 ON TM2.CD_KAISYA=KTD.CD_KAISYA AND TM2.CD_TENPO=KTD.CD_STAFFTEN");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYND ON SYND.CD_KAISYA=KTD.CD_KAISYA AND SYND.CD_SYAIN=KTD.CD_STAFF");
            sb.AppendLine(" LEFT JOIN TBAZ032M@ai21j NYKR ON NYKR.CD_KAISYA=S.CD_KAISYA AND NYKR.CD_OKYAKU=S.CD_OKYAKU AND NYKR.CD_NORIKUSI=S.CD_NORIKUSI AND NYKR.KB_NOSYASYU=S.KB_NOSYASYU AND NYKR.CD_NOGYOTAI=S.CD_NOGYOTAI AND NYKR.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI,MIN(CD_SYAIN) CD_SYAIN FROM TBSA012G@ai21j GROUP BY CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI) EP ON EP.CD_KAISYA=SR.CD_KAISYA AND EP.CD_TENPO=SR.CD_TENPO AND EP.NO_YOYAKUID=SR.NO_YOYAKUID AND EP.CD_YOYKMSAI=SR.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYND2 ON SYND2.CD_KAISYA=EP.CD_KAISYA AND SYND2.CD_SYAIN=EP.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBSA012G@ai21j EP2 ON EP2.CD_KAISYA=S2.CD_KAISYA AND EP2.CD_TENPO=S2.CD_TENPO AND EP2.NO_YOYAKUID=S2.NO_YOYAKUID AND EP2.CD_YOYKMSAI=S2.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SY3 ON SY3.CD_KAISYA=EP2.CD_KAISYA AND SY3.CD_SYAIN=EP2.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBSA012G@ai21j EP3 ON EP3.CD_KAISYA=S3.CD_KAISYA AND EP3.CD_TENPO=S3.CD_TENPO AND EP3.NO_YOYAKUID=S3.NO_YOYAKUID AND EP3.CD_YOYKMSAI=S3.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SY4 ON SY4.CD_KAISYA=EP3.CD_KAISYA AND SY4.CD_SYAIN=EP3.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBSA011G@ai21j SSW ON SSW.CD_KAISYA=SR.CD_KAISYA and SSW.CD_TENPO=SR.CD_TENPO AND SSW.NO_STALL=SR.NO_STALL AND TO_CHAR(SSW.DT_SAGYO, 'YYYY/MM/DD') = TO_CHAR(SR.DT_SIYOST ,'YYYY/MM/DD')");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYNS ON SYNS.CD_KAISYA=SSW.CD_KAISYA AND SYNS.CD_SYAIN=SSW.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBTEC00G@ai21j JYM ON JYM.CD_KAISYA=S.CD_KAISYA AND JYM.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBV0213M@ai21j RKD ON RKD.CD_KAISYA=S.CD_KAISYA AND RKD.CD_RIKUSI=S.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBAZ000M@ai21j KM ON KM.CD_KAISYA=S.CD_KAISYA AND KM.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ001M@ai21j KF ON KF.CD_KAISYA=S.CD_KAISYA AND KF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ015M@ai21j CY ON CY.CD_KAISYA=S.CD_KAISYA AND CY.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,CD_OKYAKU,COUNT(DD_SEINEN) DD_SEINEN2 FROM TBAZ016M@ai21j GROUP BY CD_KAISYA,CD_OKYAKU) FF ON FF.CD_KAISYA=S.CD_KAISYA AND FF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ018M@ai21j SF ON SF.CD_KAISYA=S.CD_KAISYA AND SF.CD_OKYAKU=S.CD_OKYAKU AND SF.CD_NORIKUSI=S.CD_NORIKUSI AND SF.KB_NOSYASYU=S.KB_NOSYASYU AND SF.CD_NOGYOTAI=S.CD_NOGYOTAI AND SF.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TMHN ON TMHN.CD_KAISYA=SF.CD_KAISYA AND TMHN.CD_TENPO=SF.CD_HANTENPO");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,MJ_FRAMEKAT,NO_FRAME,MAX(DT_WNGHASEI) DT_WNGHASEI FROM TVWL901T GROUP BY CD_KAISYA,MJ_FRAMEKAT,NO_FRAME) ECARE ON ECARE.CD_KAISYA=SF.CD_KAISYA AND ECARE.MJ_FRAMEKAT=SR22.MJ_FRAMEKAT AND ECARE.NO_FRAME = SR22.NO_FRAME");

            sb.AppendLine(" WHERE S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo AND S.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND ((S.DT_NYUUKOYT >= TO_DATE(:DD_NowDate || '00:00:00','YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" OR (S.DT_SYUKOYT >= TO_DATE(:DD_NowDate || '00:00:00','YYYY/MM/DD HH24:MI:SS'))))");
            sb.AppendLine(" AND ((NYKR.DT_KOSIN=(SELECT MAX(DT_KOSIN) FROM TBAZ032M@ai21j XXX WHERE XXX.CD_KAISYA=S.CD_KAISYA AND XXX.CD_OKYAKU=S.CD_OKYAKU AND XXX.CD_NORIKUSI=S.CD_NORIKUSI AND XXX.KB_NOSYASYU=S.KB_NOSYASYU AND XXX.CD_NOGYOTAI=S.CD_NOGYOTAI AND XXX.NO_NOSEIRI=S.NO_NOSEIRI)) or NYKR.DT_KOSIN IS NULL)");
            sb.AppendLine(" AND ((JYM.DT_KOSIN=(SELECT MAX(DT_KOSIN) FROM TBTEC00G@ai21j YYY WHERE YYY.CD_KAISYA=S.CD_KAISYA AND YYY.CD_OKYAKU=S.CD_OKYAKU)) or JYM.DT_KOSIN IS NULL)");
            sb.AppendLine(" AND S.MJ_SAKUJYO='0' AND S.KB_NOUSYA <> '9' AND S.KB_CANCEL='0' AND (S.KB_NOUSYA <> '4' or (S.KB_NOUSYA='4' AND (R.CD_KATUMOKU='13' or R.CD_KATUMOKU IS NULL)))");
            sb.AppendLine(" AND SR.CD_YOYKMSAI IS NOT NULL");
            sb.AppendLine(" ORDER BY S.DT_KOSIN");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_NowDate", DD_CurrentDate);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            //家族情報がある場合、家族の誕生日のリストを追加する
            foreach (var item in list.Where(a=>a.FMLBTHCNT > 0))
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
