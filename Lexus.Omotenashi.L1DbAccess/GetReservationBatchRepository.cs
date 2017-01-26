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

        /// <summary>
        /// 各DBから予約情報を抽出する。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_NowDate">処理当日</param>
        /// <param name="CD_Kaisya">最新更新日自</param>
        /// <param name="CD_Kaisya">最新更新日至</param>
        /// <returns>各システムから取得した予約データのリスト</returns>
        public List<GetReservationBatchDTO> GetReservationBatch(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest, string noaConnection)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            var lstResult = new List<GetReservationBatchDTO>();

            //SMBストール予約DBから取得
            LastestUpdateDTO smbLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 1).First();
            var lstSmb = GetReservationBatchFromSmb(CD_Kaisya, CD_Tenpo, DD_CurrentDate, smbLastUpdate.DtLastUpdatefrom, smbLastUpdate.DtLastUpdateto);
            if (lstSmb != null)
            {
                lstResult = lstResult.Union(lstSmb).ToList();
            }

            //ICJ来店予定DBから取得
            LastestUpdateDTO icjLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 2).First();
            var lstIcropj = GetReservationBatchFromICj(CD_Kaisya, CD_Tenpo, DD_CurrentDate, icjLastUpdate.DtLastUpdatefrom, icjLastUpdate.DtLastUpdateto);
            if (lstIcropj != null)
            {
                lstResult = lstResult.Union(lstIcropj).ToList();
            }

            //NOAへの接続文字列が設定されている場合、NOA.NA_T_JIKAI_KTDテーブルから取得
            if (!string.IsNullOrEmpty(noaConnection))
            {
                LastestUpdateDTO noaLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 3).First();
                var lstNoa = getReservationBatchFromNoa(CD_Kaisya, CD_Tenpo, DD_CurrentDate, noaLastUpdate.DtLastUpdatefrom, noaLastUpdate.DtLastUpdateto);
                if (lstNoa != null)
                {
                    lstResult = lstResult.Union(lstNoa).ToList();
                }
            }

            //
            //LastestUpdateDTO tantoLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 4).First();
            //var lstTanto = GetReservationModifiedTBAZ006M(CD_Kaisya, CD_Tenpo, DD_CurrentDate, tantoLastUpdate.DtLastUpdatefrom, tantoLastUpdate.DtLastUpdateto);
            //if (lstTanto != null)
            //{
            //    //lstResult = lstResult.Union(lstTanto).ToList();
            //}

            //LastestUpdateDTO mekaLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 5).First();
            //var lstMeka = GetReservationModifiedTBSA012G(CD_Kaisya, CD_Tenpo, DD_CurrentDate, mekaLastUpdate.DtLastUpdatefrom, mekaLastUpdate.DtLastUpdateto);
            //if (lstMeka!= null)
            //{
            //    //lstResult = lstResult.Union(lstMeka).ToList();
            //}

            //LastestUpdateDTO deleteLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 6).First();
            //var lstDeleted = GetReservationDeletedTBSA001G(CD_Kaisya, CD_Tenpo, DD_CurrentDate, deleteLastUpdate.DtLastUpdatefrom, deleteLastUpdate.DtLastUpdateto);
            //if (lstDeleted != null)
            //{
            //    //lstResult = lstResult.Union(lstDeleted).ToList();
            //}

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return lstResult;
        }

        #region SMB取得メソッド
        /// <summary>
        /// SMBの予約情報を抽出し、ストール予約テーブルの更新日時の昇順でリストを返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　ストール予約テーブルの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　ストール予約テーブルの入庫、出庫予定日が処理当日以降のもの
        /// 整列条件：SMB更新日時の昇順（一番新しい更新日時を最新更新日マスタに登録するため）
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns>検索したSMBデータのリスト</returns>
        private List<GetReservationBatchDTO> GetReservationBatchFromSmb(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.DT_NYUUKOYT");                                                //ストール予約DB.入庫予定日時
            sb.AppendLine(",S.DT_SYUKOYT");                                                 //ストール予約DB.出庫予定日時
            sb.AppendLine(",NVL(R.DD_YOTEI,TO_CHAR(CASE WHEN S.KB_NOUSYA='3' THEN S.DT_SYUKOYT ELSE S.DT_NYUUKOYT END,'YYYYMMDD')) DD_YOTEI");  //来店予定DB.来店予定日
            sb.AppendLine(",NVL(R.TM_YOTEI,TO_CHAR(CASE WHEN S.KB_NOUSYA='3' THEN S.DT_SYUKOYT ELSE S.DT_NYUUKOYT END,'HH24MI')) TM_YOTEI");    //来店予定DB.来店予定時間
            sb.AppendLine(",SR.DT_SIYOST");                                                 //ストール予約明細ＤＢ.使用終了日
            sb.AppendLine(",SR.DT_SIYOED");                                                 //ストール予約明細ＤＢ.使用終了日
            sb.AppendLine(",R.CD_KATUMOKU");                                                //来店予定DB.活動目的コード
            sb.AppendLine(",S.KB_NOUSYA");                                                  //ストール予約DB.納車区分
            sb.AppendLine(",CM.MJ_KUBUNNAI MJ_NOUSYA");                                     //コード区分DB.納車名称
            sb.AppendLine(",SR.NO_SAGYJUN");                                                //ストール予約明細ＤＢ.作業順
            sb.AppendLine(",SR.KB_KOUTEI");                                                 //ストール予約明細ＤＢ.工程区分
            sb.AppendLine(",R.KB_SNYUUKO");                                                 //来店予定DB.サービス入庫区分
            sb.AppendLine(",SR.KB_NYUUKO");                                                 //ストール予約明細ＤＢ.
            sb.AppendLine(",SR.NO_SYOHIN");                                                 //ストール予約明細ＤＢ.
            sb.AppendLine(",TSM.KJ_SYOHINM");                                               //店舗整備マスタＤＢ.商品名称
            sb.AppendLine(",SR.CD_TEITENSB");                                               //ストール予約明細ＤＢ.定点整備コード
            sb.AppendLine(",TSB.KJ_SEIBIMEI");                                              //定点整備名称ＤＢ.整備名称
            sb.AppendLine(",D.DT_YOYAKSTA");                                                //代車予約DB.
            sb.AppendLine(",DM.MJ_DAISYAME");                                               //代車マスタ.代車名
            sb.AppendLine(",S.MJ_ICHKKKJ");                                                 //ストール予約DB.一見お客様名
            sb.AppendLine(",S.CD_NORIKUSI");                                                //ストール予約DB.登録NO陸支コード
            sb.AppendLine(",RKD.KJ_RIKUSIM");                                               //陸支コードDB.登録NO陸支名称
            sb.AppendLine(",S.KB_NOSYASYU");                                                //ストール予約DB.登録NO車種コード
            sb.AppendLine(",S.CD_NOGYOTAI");                                                //ストール予約DB.登録NO業態コード
            sb.AppendLine(",S.NO_NOSEIRI");                                                 //ストール予約DB.登録NO整理番号
            sb.AppendLine(",SR22.MJ_SYAMEI");                                               //車両基本DB.車名
            sb.AppendLine(",SR22.CD_COLOR");                                                //車両基本DB.カラーコード
            sb.AppendLine(",SYND.KJ_SYAINMEI");                                             //社員DB.社員名
            sb.AppendLine(",SYND.CD_SYAIN");                                                //社員DB.社員コード
            sb.AppendLine(",SR22.KB_SINCYU");                                               //車両基本DB.顧客分類（新中区分）
            sb.AppendLine(",SYND2.KJ_SYAINMEI STALL_KJ_SYAINMEI");                          //社員DB.ストール社員名(エンジニア単位）
            sb.AppendLine(",TO_CHAR(SR22.DD_SYODOTOR,'YYYY/MM/DD') DD_SYODOTOR");           //車両基本DB.初度登録年月日
            sb.AppendLine(",TO_CHAR(SR22.DD_SYKNMANR,'YYYY/MM/DD') DD_SYKNMANR");           //車両基本DB.車検満了日
            sb.AppendLine(",SD.MJ_SNTAGYME");                                               //ストール予約詳細DB.その他ご用命
            sb.AppendLine(",NYKR.NU_SOUKOUKM");                                             //入庫暦DB.走行キロ
            sb.AppendLine(",TM.KJ_TENPOMEI");                                               //共通店舗DB.店舗名
            sb.AppendLine(",KTD.CD_STAFFTEN");                                              //顧客担当DB.スタッフ店舗コード
            sb.AppendLine(",KTD.CD_STAFF");                                                 //顧客担当DB.スタッフコード
            sb.AppendLine(",TM2.KJ_TENPOMEI MJ_STAFFTEN");                                  //共通店舗DB.スタッフ名
            sb.AppendLine(",S.CD_KAISYA");                                                  //ストール予約DB.会社コード
            sb.AppendLine(",S.CD_TENPO");                                                   //ストール予約DB.店舗コード
            sb.AppendLine(",S.NO_YOYAKUID");                                                //ストール予約DB.予約ID
            sb.AppendLine(",S.CD_OKYAKU");                                                  //ストール予約DB.お客様コード
            sb.AppendLine(",SR.CD_YOYKMSAI");                                               //ストール予約明細ＤＢ.予約明細コード
            sb.AppendLine(",EP.CD_SYAIN STALL_SYAIN");                                      //エンジニア計画ＤＢ.ストール社員コード
            sb.AppendLine(",SYNS.KJ_SYAINMEI STALL_SYAINM");                                //社員DB.ストール社員名
            sb.AppendLine(",SR.MJ_GYME");                                                   //ストール予約明細ＤＢ.ご用命
            sb.AppendLine(",NVL(S.NO_YOYAKUID,R.CD_RAITENID) CD_RAITENID");                 //ストール予約明細ＤＢ.予約ID または 来店予定DB.来店ID
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOST,'YYYYMMDD') H_DATE");                      //ストール予約明細ＤＢ.引取予定日
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOST,'HH24MI') H_TIME");                        //ストール予約明細ＤＢ.引取予定時間
            sb.AppendLine(",SY3.KJ_SYAINMEI H_STAFF");                                      //社員DB.社員名
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOST,'YYYYMMDD') N_DATE");                      //ストール予約明細ＤＢ.納車予定日
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOST,'HH24MI') N_TIME");                        //ストール予約明細ＤＢ.納車予定時間
            sb.AppendLine(",SY4.KJ_SYAINMEI N_STAFF");                                      //社員DB.社員名
            sb.AppendLine(",NVL(R2.DD_YOTEI,TO_CHAR(S.DT_SYUKOYT,'YYYYMMDD')) W_DATE");     //来店予定DB.
            sb.AppendLine(",NVL(R2.TM_YOTEI,TO_CHAR(S.DT_SYUKOYT,'HH24MI')) W_TIME");       //来店予定DB.
            sb.AppendLine(",KM.KN_OKYAKUSE");                                               //顧客基本DB.お客様名カナ（姓）
            sb.AppendLine(",KM.KN_OKYAKUME");                                               //顧客基本DB.お客様名カナ（名）
            sb.AppendLine(",KM.KJ_OKYAKUM1");                                               //顧客基本DB.お客様名（姓）
            sb.AppendLine(",KM.KJ_OKYAKUM2");                                               //顧客基本DB.お客様名（名）
            sb.AppendLine(",KM.NO_TEL");                                                    //顧客基本DB.電話番号
            sb.AppendLine(",KF.DD_SEINEN");                                                 //顧客付加DB.生年月日
            sb.AppendLine(",KF.KB_SEIBETU");                                                //顧客付加DB.性別
            sb.AppendLine(",KF.NO_KEITAI");                                                 //顧客付加DB.携帯電話番号
            sb.AppendLine(",FF.DD_SEINEN2 FMLBTHCNT");                                      //家族DB.生年月日
            sb.AppendLine(",TO_CHAR(SF.DD_NOUSYA,'YYYY/MM/DD') DD_NOUSYA");                 //車両付加DB.納車日
            sb.AppendLine(",TMHN.KJ_TENTANMS");                                             //共通店舗DB.販売店舗名称
            sb.AppendLine(",TSA.CD_SVKATEGR");                                              //サービスカテゴリマスタＤＢ.カテゴリコード
            sb.AppendLine(",TSA.MJ_KATEGRME");                                              //サービスカテゴリマスタＤＢ.カテゴリ名称
            sb.AppendLine(",S.DT_KOSIN");                                                   //ストール予約DB.更新年月日
            sb.AppendLine(",SF.CD_HANKAISY");                                               //車両付加DB.販売会社
            sb.AppendLine(",SF.CD_HANTENPO");                                               //車両付加DB.販売店舗コード
            sb.AppendLine(",SF.MJ_SIYOSYA");                                                //車両付加DB.使用者
            sb.AppendLine(",SF.DD_SAISINNK");                                               //車両付加DB.最新入庫日
            sb.AppendLine(",SR22.MJ_FRAMEKAT");                                             //車両基本DB.フレーム型式
            sb.AppendLine(",SR22.NO_FRAME");                                                //車両基本DB.フレームＮＯ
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
            //sb.AppendLine(" LEFT JOIN TBFY232M@ai21j TSS ON TSS.CD_KAISYA=SR.CD_KAISYA AND TSS.KB_NYUUKO=SR.KB_NYUUKO AND SR.MJ_SAKUJYO='0' AND SR.NO_SAGYJUN='1' ");
            sb.AppendLine(" LEFT JOIN TBTPK00G@ai21j D ON D.CD_KAISYA=S.CD_KAISYA AND D.CD_SYUTENPO=S.CD_TENPO AND D.CD_OKYAKU=S.CD_OKYAKU AND TO_CHAR(D.DT_YOYAKSTA,'YYYY/MM/DD') <= TO_CHAR(S.DT_NYUUKOYT,'YYYY/MM/DD') AND TO_CHAR(D.DT_YOYAKEND,'YYYY/MM/DD') >= TO_CHAR(S.DT_NYUUKOYT,'YYYY/MM/DD') ");
            sb.AppendLine(" LEFT JOIN TBTPK01M@ai21j DM ON DM.CD_KAISYA=D.CD_KAISYA AND DM.CD_SYUTENPO=D.CD_SYUTENPO AND DM.NO_DAISYA=D.NO_DAISYA");
            sb.AppendLine(" LEFT JOIN TBAZ017M@ai21j SR22 ON SR22.CD_KAISYA=S.CD_KAISYA AND SR22.CD_NORIKUSI=S.CD_NORIKUSI AND SR22.KB_NOSYASYU=S.KB_NOSYASYU AND SR22.CD_NOGYOTAI=S.CD_NOGYOTAI AND SR22.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TM ON TM.CD_KAISYA=S.CD_KAISYA AND TM.CD_TENPO=S.CD_TENPO");
            sb.AppendLine(" LEFT JOIN TBAZ006M@ai21j KTD ON KTD.CD_KAISYA=S.CD_KAISYA AND KTD.CD_OKYAKU=S.CD_OKYAKU AND (KTD.KB_TANTOBUN='1' OR KTD.KB_TANTOBUN IS NULL)");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TM2 ON TM2.CD_KAISYA=KTD.CD_KAISYA AND TM2.CD_TENPO=KTD.CD_STAFFTEN");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYND ON SYND.CD_KAISYA=KTD.CD_KAISYA AND SYND.CD_SYAIN=KTD.CD_STAFF");
            sb.AppendLine(" LEFT JOIN TBAZ032M@ai21j NYKR ON NYKR.CD_KAISYA=S.CD_KAISYA AND NYKR.CD_OKYAKU=S.CD_OKYAKU AND NYKR.CD_NORIKUSI=S.CD_NORIKUSI AND NYKR.KB_NOSYASYU=S.KB_NOSYASYU AND NYKR.CD_NOGYOTAI=S.CD_NOGYOTAI AND NYKR.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI,MIN(CD_SYAIN) CD_SYAIN, MAX(DT_KOSIN) DT_KOSIN FROM TBSA012G@ai21j GROUP BY CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI) EP ON EP.CD_KAISYA=SR.CD_KAISYA AND EP.CD_TENPO=SR.CD_TENPO AND EP.NO_YOYAKUID=SR.NO_YOYAKUID AND EP.CD_YOYKMSAI=SR.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYND2 ON SYND2.CD_KAISYA=EP.CD_KAISYA AND SYND2.CD_SYAIN=EP.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBSA012G@ai21j EP2 ON EP2.CD_KAISYA=S2.CD_KAISYA AND EP2.CD_TENPO=S2.CD_TENPO AND EP2.NO_YOYAKUID=S2.NO_YOYAKUID AND EP2.CD_YOYKMSAI=S2.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SY3 ON SY3.CD_KAISYA=EP2.CD_KAISYA AND SY3.CD_SYAIN=EP2.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBSA012G@ai21j EP3 ON EP3.CD_KAISYA=S3.CD_KAISYA AND EP3.CD_TENPO=S3.CD_TENPO AND EP3.NO_YOYAKUID=S3.NO_YOYAKUID AND EP3.CD_YOYKMSAI=S3.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SY4 ON SY4.CD_KAISYA=EP3.CD_KAISYA AND SY4.CD_SYAIN=EP3.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBSA011G@ai21j SSW ON SSW.CD_KAISYA=SR.CD_KAISYA and SSW.CD_TENPO=SR.CD_TENPO AND SSW.NO_STALL=SR.NO_STALL AND TO_CHAR(SSW.DT_SAGYO, 'YYYY/MM/DD') = TO_CHAR(SR.DT_SIYOST ,'YYYY/MM/DD')");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYNS ON SYNS.CD_KAISYA=SSW.CD_KAISYA AND SYNS.CD_SYAIN=SSW.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN TBV0213M@ai21j RKD ON RKD.CD_KAISYA=S.CD_KAISYA AND RKD.CD_RIKUSI=S.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBAZ000M@ai21j KM ON KM.CD_KAISYA=S.CD_KAISYA AND KM.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ001M@ai21j KF ON KF.CD_KAISYA=S.CD_KAISYA AND KF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ015M@ai21j CY ON CY.CD_KAISYA=S.CD_KAISYA AND CY.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,CD_OKYAKU,COUNT(DD_SEINEN) DD_SEINEN2 FROM TBAZ016M@ai21j GROUP BY CD_KAISYA,CD_OKYAKU) FF ON FF.CD_KAISYA=S.CD_KAISYA AND FF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ018M@ai21j SF ON SF.CD_KAISYA=S.CD_KAISYA AND SF.CD_OKYAKU=S.CD_OKYAKU AND SF.CD_NORIKUSI=S.CD_NORIKUSI AND SF.KB_NOSYASYU=S.KB_NOSYASYU AND SF.CD_NOGYOTAI=S.CD_NOGYOTAI AND SF.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TMHN ON TMHN.CD_KAISYA=SF.CD_KAISYA AND TMHN.CD_TENPO=SF.CD_HANTENPO");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,MJ_FRAMEKAT,NO_FRAME,MAX(DT_WNGHASEI) DT_WNGHASEI FROM TVWL901T GROUP BY CD_KAISYA,MJ_FRAMEKAT,NO_FRAME) ECARE ON ECARE.CD_KAISYA=SF.CD_KAISYA AND ECARE.MJ_FRAMEKAT=SR22.MJ_FRAMEKAT AND ECARE.NO_FRAME = SR22.NO_FRAME");

            sb.AppendLine(" WHERE S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND  S.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND (S.DT_NYUUKOYT >= TO_DATE(:DD_NowDate1 || '00:00:00','YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine("   OR S.DT_SYUKOYT >= TO_DATE(:DD_NowDate2 || '00:00:00','YYYY/MM/DD HH24:MI:SS') ) ");
            sb.AppendLine(" AND ((NYKR.DT_KOSIN=(SELECT MAX(DT_KOSIN) FROM TBAZ032M@ai21j XXX WHERE XXX.CD_KAISYA=S.CD_KAISYA AND XXX.CD_OKYAKU=S.CD_OKYAKU AND XXX.CD_NORIKUSI=S.CD_NORIKUSI AND XXX.KB_NOSYASYU=S.KB_NOSYASYU AND XXX.CD_NOGYOTAI=S.CD_NOGYOTAI AND XXX.NO_NOSEIRI=S.NO_NOSEIRI)) or NYKR.DT_KOSIN IS NULL)");
            sb.AppendLine(" AND S.MJ_SAKUJYO='0' AND S.KB_NOUSYA <> '9' AND S.KB_CANCEL='0' AND (S.KB_NOUSYA <> '4' or (S.KB_NOUSYA='4' AND (R.CD_KATUMOKU='13' or R.CD_KATUMOKU IS NULL)))");
            sb.AppendLine(" AND SR.CD_YOYKMSAI IS NOT NULL");
            sb.AppendLine(" ORDER BY S.DT_KOSIN");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);
            command.Add(":DD_NowDate1", DD_CurrentDate);
            command.Add(":DD_NowDate2", DD_CurrentDate);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            //システム由来を１(SMB)に設定
            list.ForEach(a => a.CDSRCSYS = 1);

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


        /// <summary>
        /// コード区分DBから指定された区分IDの情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="idList">区分IDリスト</param>
        /// <returns>コード区分リスト</returns>
        public List<CodeKubunDTO> GetCodeKubunListDB(string cdKaisya, string idList)
        {
            string sql =
                  "SELECT MJ_KUBUNID, CD_KUBUN, MJ_KUBUNMEI, MJ_KUBUNNAI FROM TBV0231M@ai21j "
                + " WHERE CD_KAISYA = :CD_KAISYA "
                + " AND MJ_BLOCKID = '02' "
                + " AND MJ_KUBUNID IN(" + idList + ") "
                + " ORDER BY MJ_KUBUNID,CD_KUBUN";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", cdKaisya);

            var dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<CodeKubunDTO>();
            CommonUtil.SetDTOListValueFromDataTable<CodeKubunDTO>(list, dt);
            return list;
        }

        #endregion

        #region ICJ取得メソッド
        /// <summary>
        /// ICJ来店予定DBの非連動データを抽出し、リストを返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　予約ID が０でサービス区分コードが空白のものかつ
        /// 　　　　　来店予定DBの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　来店予定DBの入庫、出庫予定日が処理当日以降のもの
        /// 整列条件：
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns>検索したICJデータのリスト</returns>
        private List<GetReservationBatchDTO> GetReservationBatchFromICj(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine("  S.DD_YOTEI");
            sb.AppendLine(" ,S.TM_YOTEI");
            sb.AppendLine(" ,S.CD_KATUMOKU");                                               //来店予定DB.活動目的コード
            sb.AppendLine(" ,S32.KJ_KMNM");                                                 //活動目的DB.活動目的名
            // krti:テーブル準備後、有効にする
            //sb.AppendLine(" ,S26.KJ_KIKKAKE");                                              //活動種別DB.活動種別名
            sb.AppendLine(",S.KB_SNYUUKO");                                                 //来店予定DB.サービス入庫区分
            sb.AppendLine(",S.CD_OKYAKU");                                                  //来店予定DB.お客様コード
            sb.AppendLine(",S.CD_NORIKUSI");                                                //来店予定DB.登録NO陸支コード
            sb.AppendLine(",S.KB_NOSYASYU");                                                //来店予定DB.登録NO車種コード
            sb.AppendLine(",S.CD_NOGYOTAI");                                                //来店予定DB.登録NO業態コード
            sb.AppendLine(",S.NO_NOSEIRI");                                                 //来店予定DB.登録NO整理番号
            sb.AppendLine(",S.CD_OTASTF CD_SYAIN");                                         //来店予定DB.応対予定社員コード
            sb.AppendLine(",S.KB_NYUSYUKO");                                                //来店予定DB.入出庫区分
            sb.AppendLine(",S.CD_ACTITEM");                                                 //来店予定DB.活動項目ID
            sb.AppendLine(",S.NO_ACTITMDT");                                                //来店予定DB.活動項目明細NO
            sb.AppendLine(",S.CD_KAISYA");                                                  //来店予定DB.会社コード
            sb.AppendLine(",S.CD_TENPO");                                                   //来店予定DB.店舗コード
            sb.AppendLine(",S.CD_RAITENID");                                                //来店予定DB.来店予定ID
            sb.AppendLine(",S.DT_KOSIN");                                                   //来店予定DB.更新日時
            sb.AppendLine(",RKD.KJ_RIKUSIM");                                               //陸支コードDB.登録NO陸支名称
            sb.AppendLine(",TM.KJ_TENPOMEI");                                               //共通店舗DB.店舗名
            sb.AppendLine(",KTD.CD_STAFFTEN");                                              //顧客担当DB.スタッフ店舗コード
            sb.AppendLine(",KTD.CD_STAFF");                                                 //顧客担当DB.スタッフコード
            sb.AppendLine(",TM2.KJ_TENPOMEI MJ_STAFFTEN");                                  //共通店舗DB.スタッフ名
            sb.AppendLine(",SR22.MJ_SYAMEI");                                               //車両基本DB.車名
            sb.AppendLine(",SR22.CD_COLOR");                                                //車両基本DB.カラーコード
            sb.AppendLine(",SYND.KJ_SYAINMEI");                                             //社員DB.社員名
            sb.AppendLine(",TM2.KJ_TENPOMEI MJ_STAFFTEN");                                  //共通店舗DB.スタッフ名
            sb.AppendLine(",KM.KN_OKYAKUSE");                                               //顧客基本DB.お客様名カナ（姓）
            sb.AppendLine(",KM.KN_OKYAKUME");                                               //顧客基本DB.お客様名カナ（名）
            sb.AppendLine(",KM.KJ_OKYAKUM1");                                               //顧客基本DB.お客様名（姓）
            sb.AppendLine(",KM.KJ_OKYAKUM2");                                               //顧客基本DB.お客様名（名）
            sb.AppendLine(",KM.NO_TEL");                                                    //顧客基本DB.電話番号
            sb.AppendLine(",KF.DD_SEINEN");                                                 //顧客付加DB.生年月日
            sb.AppendLine(",KF.KB_SEIBETU");                                                //顧客付加DB.性別
            sb.AppendLine(",KF.NO_KEITAI");                                                 //顧客付加DB.携帯電話番号
            sb.AppendLine(",FF.DD_SEINEN2 FMLBTHCNT");                                      //家族DB.生年月日
            sb.AppendLine(",TMHN.KJ_TENTANMS");                                             //共通店舗DB.販売店舗名称
            sb.AppendLine(",SF.CD_HANKAISY");                                               //車両付加DB.販売会社
            sb.AppendLine(",SF.CD_HANTENPO");                                               //車両付加DB.販売店舗コード
            sb.AppendLine(",SF.MJ_SIYOSYA");                                                //車両付加DB.使用者
            sb.AppendLine(",SF.DD_SAISINNK");                                               //車両付加DB.最新入庫日

            sb.AppendLine(" FROM TBTLC14G@ai21j S");
            sb.AppendLine(" LEFT JOIN TBTLC32M@ai21j S32 ON S32.CD_KAISYA=S.CD_KAISYA AND S32.CD_BDHANTEN=S.CD_BDHANTEN AND S32.CD_KATUMOKU = S.CD_KATUMOKU");

            // krti:テーブル準備後、有効にする
            //sb.AppendLine(" LEFT JOIN TBTQC26M@ai21j S26 ON S26.CD_KAISYA=S.CD_KAISYA AND S26.CD_BDHANTEN=S.CD_BDHANTEN AND S26.CD_KIKKAKE = S.CD_KIKKAKE");
            sb.AppendLine(" LEFT JOIN TBV0213M@ai21j RKD ON RKD.CD_KAISYA=S.CD_KAISYA AND RKD.CD_RIKUSI=S.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TM ON TM.CD_KAISYA=S.CD_KAISYA AND TM.CD_TENPO=S.CD_TENPO");
            sb.AppendLine(" LEFT JOIN TBAZ006M@ai21j KTD ON KTD.CD_KAISYA=S.CD_KAISYA AND KTD.CD_OKYAKU=S.CD_OKYAKU AND (KTD.KB_TANTOBUN='1' OR KTD.KB_TANTOBUN IS NULL)");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TM2 ON TM2.CD_KAISYA=KTD.CD_KAISYA AND TM2.CD_TENPO=KTD.CD_STAFFTEN");
            sb.AppendLine(" LEFT JOIN TBAZ017M@ai21j SR22 ON SR22.CD_KAISYA=S.CD_KAISYA AND SR22.CD_NORIKUSI=S.CD_NORIKUSI AND SR22.KB_NOSYASYU=S.KB_NOSYASYU AND SR22.CD_NOGYOTAI=S.CD_NOGYOTAI AND SR22.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYND ON SYND.CD_KAISYA=KTD.CD_KAISYA AND SYND.CD_SYAIN=KTD.CD_STAFF");
            sb.AppendLine(" LEFT JOIN TBAZ000M@ai21j KM ON KM.CD_KAISYA=S.CD_KAISYA AND KM.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ001M@ai21j KF ON KF.CD_KAISYA=S.CD_KAISYA AND KF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,CD_OKYAKU,COUNT(DD_SEINEN) DD_SEINEN2 FROM TBAZ016M@ai21j GROUP BY CD_KAISYA,CD_OKYAKU) FF ON FF.CD_KAISYA=S.CD_KAISYA AND FF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBV0201M@ai21j TMHN ON TMHN.CD_KAISYA=S.CD_KAISYA AND TMHN.CD_TENPO=S.CD_BDHANTEN");
            sb.AppendLine(" LEFT JOIN TBAZ018M@ai21j SF ON SF.CD_KAISYA=S.CD_KAISYA AND SF.CD_OKYAKU=S.CD_OKYAKU AND SF.CD_NORIKUSI=S.CD_NORIKUSI AND SF.KB_NOSYASYU=S.KB_NOSYASYU AND SF.CD_NOGYOTAI=S.CD_NOGYOTAI AND SF.NO_NOSEIRI=S.NO_NOSEIRI");

            sb.AppendLine(" WHERE ");
            sb.AppendLine(" S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND S.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND S.DD_YOTEI >= TO_DATE(:DD_NowDate || '00:00:00','YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND S.NO_YOYAKUID = 0 ");
            sb.AppendLine(" AND S.KB_SNYUUKO = ' '");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);
            command.Add(":DD_NowDate", DD_CurrentDate);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            //システム由来を２(ICJ)に設定
            list.ForEach(a => a.CDSRCSYS = 2);

            return list;
        }
        #endregion

        #region NOA取得メソッド
        private List<GetReservationBatchDTO> getReservationBatchFromNoa(string cD_Kaisya, string cD_Tenpo, string dD_CurrentDate, string dD_LastupdateFrom, string dD_LastupdateTo)
        {
            //システム由来を3(NOA)に設定
            //list.ForEach(a => a.CDSRCSYS = 3);

            return new List<GetReservationBatchDTO>();
        }
        #endregion


        /// <summary>
        /// 顧客担当DBの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckTantoDTO> GetReservationModifiedTBAZ006M(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            #region TVWL101t columns
            sb.AppendLine(" S.CD_YOYAKU");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.CD_OKYAKU");
            sb.AppendLine(",S.DT_YOYAKU");
            sb.AppendLine(",S.CD_SMBYOYAKU");
            sb.AppendLine(",S.TM_YOTEI");

            sb.AppendLine(",S.CD_CSTMR");

            sb.AppendLine(",S.DT_SAKUSEI");
            sb.AppendLine(",S.DT_KOSIN");
            sb.AppendLine(",S.CD_SKSISYA");
            sb.AppendLine(",S.CD_KSNSYA");
            sb.AppendLine(",S.CD_SKSIKINO");
            sb.AppendLine(",S.CD_KSNKINO");
            #endregion
            sb.AppendLine(",KTD.CD_STAFFTEN CD_STAFFTEN_NEW");                                              //顧客担当DB.スタッフ店舗コード
            sb.AppendLine(",KTD.CD_STAFF CD_STAFF_NEW");                                                 //顧客担当DB.スタッフコード
            sb.AppendLine(",SYND.KJ_SYAINMEI KJ_SYAINMEI_NEW");                                             //社員DB.社員名
            sb.AppendLine(",KTD.DT_KOSIN DT_KOSIN_SMB");                                      //

            sb.AppendLine(" FROM TVWL101T S ");
            sb.AppendLine(" JOIN TBAZ006M@ai21j KTD ON KTD.CD_KAISYA=S.CD_KAISYA AND KTD.CD_OKYAKU=S.CD_OKYAKU AND (KTD.KB_TANTOBUN='1' OR KTD.KB_TANTOBUN IS NULL)");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYND ON SYND.CD_KAISYA=KTD.CD_KAISYA AND SYND.CD_SYAIN=KTD.CD_STAFF");

            sb.AppendLine(" WHERE S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_NowDate1 ");
            sb.AppendLine(" AND KTD.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_NowDate1", DD_CurrentDate);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<ReservationCheckTantoDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckTantoDTO>(list, dt);

            return list;
        }

        /// <summary>
        /// エンジニア計画DBの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckMekaDTO> GetReservationModifiedTBSA012G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            #region TVWL101t columns
            sb.AppendLine(" S.CD_YOYAKU");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.CD_OKYAKU");
            sb.AppendLine(",S.DT_YOYAKU");
            sb.AppendLine(",S.CD_SMBYOYAKU");
            sb.AppendLine(",S.TM_YOTEI");
            sb.AppendLine(",S.DT_SAKUSEI");
            sb.AppendLine(",S.DT_KOSIN");
            sb.AppendLine(",S.CD_SKSISYA");
            sb.AppendLine(",S.CD_KSNSYA");
            sb.AppendLine(",S.CD_SKSIKINO");
            sb.AppendLine(",S.CD_KSNKINO");
            #endregion
            sb.AppendLine(",EP.CD_SYAIN STALL_SYAIN_NEW");                                      //エンジニア計画ＤＢ.ストール社員コード
            sb.AppendLine(",SYND2.KJ_SYAINMEI STALL_SYAINM_NEW");                          //社員DB.ストール社員名(エンジニア単位）
            sb.AppendLine(",EP.DT_KOSIN DT_KOSIN_SMB");                                      //

            sb.AppendLine(" FROM TVWL101T S ");
            sb.AppendLine(" JOIN TBSA005G@ai21j SR ON SR.CD_KAISYA=S.CD_KAISYA AND SR.CD_TENPO=S.CD_TENPO AND SR.NO_YOYAKUID=S.CD_SMBYOYAKU AND SR.MJ_SAKUJYO='0' AND SR.NO_SAGYJUN='1' ");
            sb.AppendLine(" LEFT JOIN (SELECT CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI,MIN(CD_SYAIN) CD_SYAIN, MAX(DT_KOSIN) DT_KOSIN FROM TBSA012G@ai21j GROUP BY CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI) EP ON EP.CD_KAISYA=SR.CD_KAISYA AND EP.CD_TENPO=SR.CD_TENPO AND EP.NO_YOYAKUID=SR.NO_YOYAKUID AND EP.CD_YOYKMSAI=SR.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYND2 ON SYND2.CD_KAISYA=EP.CD_KAISYA AND SYND2.CD_SYAIN=EP.CD_SYAIN");

            sb.AppendLine(" WHERE S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_NowDate1 ");
            sb.AppendLine(" AND EP.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_NowDate1", DD_CurrentDate);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<ReservationCheckMekaDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckMekaDTO>(list, dt);

            list.ForEach(a => a.NO_PRIO = 1);
            return list;
        }

        /// <summary>
        /// スタッフストール割当ＤＢの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckMekaDTO> GetReservationModifiedTBSA011G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            #region TVWL101t columns
            sb.AppendLine(" S.CD_YOYAKU");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.CD_OKYAKU");
            sb.AppendLine(",S.DT_YOYAKU");
            sb.AppendLine(",S.CD_SMBYOYAKU");
            sb.AppendLine(",S.TM_YOTEI");
            sb.AppendLine(",S.KN_OKYAKUSE");
            sb.AppendLine(",S.KN_OKYAKUME");
            sb.AppendLine(",S.KJ_OKYAKUM1");
            sb.AppendLine(",S.KJ_OKYAKUM2");
            sb.AppendLine(",S.CD_NORIKUSI");
            sb.AppendLine(",S.KJ_RIKUSIM");
            sb.AppendLine(",S.KB_NOSYASYU");
            sb.AppendLine(",S.CD_NOGYOTAI");
            sb.AppendLine(",S.CD_NOGYOTAID");
            sb.AppendLine(",S.NO_NOSEIRI");
            sb.AppendLine(",S.MJ_SYAMEI");
            sb.AppendLine(",S.KJ_COLOR");
            sb.AppendLine(",S.CD_COLOR");
            sb.AppendLine(",S.KJ_SYARYOPOINT");
            sb.AppendLine(",S.CD_MOKUTEKI");
            sb.AppendLine(",S.MJ_MOKUA");
            sb.AppendLine(",S.MJ_MOKUP");
            sb.AppendLine(",S.CD_NYUSYUKKO");
            sb.AppendLine(",S.MJ_DAISYAME");
            sb.AppendLine(",S.KJ_BUNRUI");
            sb.AppendLine(",S.KJ_HANTENPO");
            sb.AppendLine(",S.KJ_TANTO");
            sb.AppendLine(",S.KJ_MEKA");
            sb.AppendLine(",S.DD_SYKNMANR");
            sb.AppendLine(",S.DD_SYODOTOR");
            sb.AppendLine(",S.NU_SOUKOUKM");
            sb.AppendLine(",S.MJ_MEM");
            sb.AppendLine(",S.MJ_SIYOSYA");
            sb.AppendLine(",S.CD_STATUS");
            sb.AppendLine(",S.CD_VCL");
            sb.AppendLine(",S.CD_CSTMR");
            sb.AppendLine(",S.CD_RTT");
            sb.AppendLine(",S.CD_TODOID");
            sb.AppendLine(",S.CD_TNTSC");
            sb.AppendLine(",S.NO_TEL");
            sb.AppendLine(",S.DD_HKYOTEI");
            sb.AppendLine(",S.TM_HKYOTEI");
            sb.AppendLine(",S.KB_EXTBIRTH");
            sb.AppendLine(",S.KB_EXTECARE");
            sb.AppendLine(",S.KB_EXTVIP");
            sb.AppendLine(",S.KB_LYOYAKU");
            sb.AppendLine(",S.MJ_SNTAGYME");
            sb.AppendLine(",S.DT_SAKUSEI");
            sb.AppendLine(",S.DT_KOSIN");
            sb.AppendLine(",S.CD_SKSISYA");
            sb.AppendLine(",S.CD_KSNSYA");
            sb.AppendLine(",S.CD_SKSIKINO");
            sb.AppendLine(",S.CD_KSNKINO");
            #endregion
            sb.AppendLine(",SYNS.KJ_SYAINMEI STALL_SYAINM_NEW");                                //社員DB.ストール社員名
            sb.AppendLine(",SSW.CD_SYAIN STALL_SYAIN_NEW");                                      //.ストール社員コード
            sb.AppendLine(",SSW.DT_KOSIN DT_KOSIN_SMB");                                      //.ストール社員コード

            sb.AppendLine(" FROM TVWL101T S ");
            sb.AppendLine(" JOIN TBSA005G@ai21j SR ON SR.CD_KAISYA=S.CD_KAISYA AND SR.CD_TENPO=S.CD_TENPO AND SR.NO_YOYAKUID=S.CD_SMBYOYAKU AND SR.MJ_SAKUJYO='0' AND SR.NO_SAGYJUN='1' ");
            sb.AppendLine(" LEFT JOIN TBSA011G@ai21j SSW ON SSW.CD_KAISYA=SR.CD_KAISYA and SSW.CD_TENPO=SR.CD_TENPO AND SSW.NO_STALL=SR.NO_STALL AND TO_CHAR(SSW.DT_SAGYO, 'YYYY/MM/DD') = TO_CHAR(SR.DT_SIYOST ,'YYYY/MM/DD')");
            sb.AppendLine(" LEFT JOIN TBV0214M@ai21j SYNS ON SYNS.CD_KAISYA=SSW.CD_KAISYA AND SYNS.CD_SYAIN=SSW.CD_SYAIN");

            sb.AppendLine(" WHERE S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_NowDate1 ");
            sb.AppendLine(" AND SSW.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_NowDate1", DD_CurrentDate);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<ReservationCheckMekaDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckMekaDTO>(list, dt);

            return list;
        }

        /// <summary>
        /// ストール予約DBの削除フラグより来店予定DBから削除対象を検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationDTO> GetReservationDeletedTBSA001G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.CD_YOYAKU");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.CD_OKYAKU");
            sb.AppendLine(",S.DT_YOYAKU");
            sb.AppendLine(",S.CD_SMBYOYAKU");
            sb.AppendLine(",S.TM_YOTEI");
            sb.AppendLine(",S.KN_OKYAKUSE");
            sb.AppendLine(",S.KN_OKYAKUME");
            sb.AppendLine(",S.KJ_OKYAKUM1");
            sb.AppendLine(",S.KJ_OKYAKUM2");
            sb.AppendLine(",S.CD_NORIKUSI");
            sb.AppendLine(",S.KJ_RIKUSIM");
            sb.AppendLine(",S.KB_NOSYASYU");
            sb.AppendLine(",S.CD_NOGYOTAI");
            sb.AppendLine(",S.CD_NOGYOTAID");
            sb.AppendLine(",S.NO_NOSEIRI");
            sb.AppendLine(",S.MJ_SYAMEI");
            sb.AppendLine(",S.KJ_COLOR");
            sb.AppendLine(",S.CD_COLOR");
            sb.AppendLine(",S.KJ_SYARYOPOINT");
            sb.AppendLine(",S.CD_MOKUTEKI");
            sb.AppendLine(",S.MJ_MOKUA");
            sb.AppendLine(",S.MJ_MOKUP");
            sb.AppendLine(",S.CD_NYUSYUKKO");
            sb.AppendLine(",S.MJ_DAISYAME");
            sb.AppendLine(",S.KJ_BUNRUI");
            sb.AppendLine(",S.KJ_HANTENPO");
            sb.AppendLine(",S.KJ_TANTO");
            sb.AppendLine(",S.KJ_MEKA");
            sb.AppendLine(",S.DD_SYKNMANR");
            sb.AppendLine(",S.DD_SYODOTOR");
            sb.AppendLine(",S.NU_SOUKOUKM");
            sb.AppendLine(",S.MJ_MEM");
            sb.AppendLine(",S.MJ_SIYOSYA");
            sb.AppendLine(",S.CD_STATUS");
            sb.AppendLine(",S.CD_VCL");
            sb.AppendLine(",S.CD_CSTMR");
            sb.AppendLine(",S.CD_RTT");
            sb.AppendLine(",S.CD_TODOID");
            sb.AppendLine(",S.CD_TNTSC");
            sb.AppendLine(",S.NO_TEL");
            sb.AppendLine(",S.DD_HKYOTEI");
            sb.AppendLine(",S.TM_HKYOTEI");
            sb.AppendLine(",S.KB_EXTBIRTH");
            sb.AppendLine(",S.KB_EXTECARE");
            sb.AppendLine(",S.KB_EXTVIP");
            sb.AppendLine(",S.KB_LYOYAKU");
            sb.AppendLine(",S.MJ_SNTAGYME");
            sb.AppendLine(",S.DT_SAKUSEI");
            sb.AppendLine(",S.DT_KOSIN");
            sb.AppendLine(",S.CD_SKSISYA");
            sb.AppendLine(",S.CD_KSNSYA");
            sb.AppendLine(",S.CD_SKSIKINO");
            sb.AppendLine(",S.CD_KSNKINO");

            sb.AppendLine(" FROM TVWL101T S ");
            sb.AppendLine(" JOIN TBSA001G@ai21j SR ON SR.CD_KAISYA=S.CD_KAISYA AND SR.CD_TENPO=S.CD_TENPO AND SR.NO_YOYAKUID=S.CD_SMBYOYAKU ");

            sb.AppendLine(" WHERE S.CD_KAISYA=:CD_Kaisya AND S.CD_TENPO=:CD_Tenpo");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_NowDate1 ");
            sb.AppendLine(" AND SR.MJ_SAKUJYO='1' ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_NowDate1", DD_CurrentDate);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<Lexus.Omotenashi.L1DbAccess.DTO.ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDTO> (list, dt);

            return list;
        }
    }
}
