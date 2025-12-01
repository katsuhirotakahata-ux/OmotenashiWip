using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;
using Lexus.Omotenashi.Common.Constant;
using System.Text;
using System;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// お客様行先管理画面(外出客リストタブ)
    /// </summary>
    public class SC9L30341Repository : L3BaseRepository, ISC9L30341Repository
    {
        #region 定数
        private enum sMode
        {
            cstmrName = 0,
            noSeiri = 1,
        }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30341Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion


        #region メソッド

        /// <summary>
        /// 外出客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd)
        {
            return ExcuteTenpoOutCustomer(kaisyaCd, tenpoCd, null, null, null, null, null);
        }

        /// <summary>
        /// 外出客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <returns></returns>
        public List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd, int target, string word, bool? isKanji)
        {
            return ExcuteTenpoOutCustomer(kaisyaCd, tenpoCd, target, word, null, null, isKanji);
        }

        /// <summary>
        /// 外出客リストの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <returns></returns>
        public List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd, int target, string word, decimal rttId, decimal chipNo, bool? isKanji)
        {
            return  ExcuteTenpoOutCustomer(kaisyaCd, tenpoCd, target, word, rttId, chipNo, isKanji);
        }

        /// <summary>
        /// 外出客リスト取得実行
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <returns></returns>
        /// 
        private List<SC9L30341_Visitor_DTO> ExcuteTenpoOutCustomer(string kaisyaCd, string tenpoCd, int? target, string word, decimal? rttId, decimal? chipNo, bool? isKanji)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {

                //検索設定
                string condition = "";
                if (!string.IsNullOrEmpty(word) && isKanji != null)
                {
                    switch (target)
                    {
                        case (int)sMode.cstmrName:
                            //名前検索の場合
                            if (isKanji == true)
                            {
                                //漢字の場合
                                condition += "   AND L240V.KJ_OKYAKUM   LIKE :WORD   ";
                            }
                            else
                            {
                                condition += "   AND (L240V.KN_OKYAKUSE   LIKE :WORD ";
                                condition += "   OR L240V.KN_OKYAKUME   LIKE :WORD ) ";
                            }
                            break;
                        case (int)sMode.noSeiri:
                            //車番検索の場合
                            condition += "   AND L240V.NO_NOSEIRI    LIKE :WORD                         ";
                            break;
                        default:
                            break;
                    }
                }

                if (rttId != null)
                {
                    //来店通知IDが指定されている場合
                    condition += " AND L240V.CD_RTT = :CD_RTT ";
                }
                if (chipNo != null)
                {
                    //チップ番号が指定されている場合
                    condition += " AND L310T.NO_RCHIP = :NO_RCHIP ";
                }
                cmd.CommandText =
                  @"-- 外出客リスト画面(SC9L30341)
                      SELECT L240V.CD_RTT      AS CD_RTT                          -- 来店通知ID               
                           , L240V.CD_CSTMR    AS CD_CSTMR                        -- 来店通知の顧客ID(名義人)  
                           , L310T.NO_RCHIP    AS NO_RCHIP                        -- チップ番号               
                           , L240V.DT_KENTI    AS DT_KENTI                        -- 来店時間（検知日時）
                           , L240V.DD_UMODORI  AS DD_UMODORI                      -- 戻り日                   
                           , L240V.TM_UMODORI  AS TM_UMODORI                      -- 戻り時間
                           , L240V.DD_HKYOTEI  AS DD_HKYOTEI                      -- 引渡予定年月日
                           , L240V.TM_HKYOTEI  AS TM_HKYOTEI                      -- 引渡予定時間
                           , L241V.MJ_SKAOIMG  AS MJ_SKAOIMG                      -- ご本人顔画像（S）
                           , L240V.KN_OKYAKUSE AS KN_OKYAKUSE                     -- お名前（お客様カナ姓)        
                           , L240V.KN_OKYAKUME AS KN_OKYAKUME                     -- お名前（お客様カナ名)        
                           , L240V.KJ_OKYAKUM  AS KJ_OKYAKUM                      -- お名前（お客さま名漢字)
                           , L240V.MJ_WTANTO   AS MJ_WTANTO                       -- 担当SC名    
                           , L240V.KJ_MEKA     AS KJ_MEKA                         -- 担当TS名
                           , TRIM (L240V.MJ_SYASYU)   AS MJ_SYASYU                -- 車種                     
                           , L240V.MJ_COLOR   AS MJ_COLOR                         -- 車色                     
                           , L240V.KJ_RIKUSIM  AS KJ_RIKUSIM                      -- 登録NO（陸支名称）        
                           , L240V.KB_NOSYASYU AS KB_NOSYASYU                     -- 登録NO（車種区分）        
                           , L240V.CD_NOGYOTAI AS CD_NOGYOTAI                     -- 登録NO（業態コード）      
                           , L240V.NO_NOSEIRI  AS NO_NOSEIRI                      -- 登録NO（整理番号）        
                           , L240V.MJ_UMOKUTEKI AS MJ_UMOKUTEKI                   -- 来店目的                 
                           , L240V.CD_UMOKUTEKI AS CD_UMOKUTEKI                   -- 来店目的コード            
                           , L313T.CD_MAINTSTAT AS CD_MAINTSTAT                   -- 整備ステータス
                           , L313T.CD_WASHSTAT AS CD_WASHSTAT                     -- 洗車ステータス
                           , L313T.CD_WIPESTAT AS CD_WIPESTAT                     -- 拭上ステータス
                           , L306T.CD_PAREA    AS CD_PAREA                        -- 駐車エリアコード
                           , L319M.MJ_PANAMEP    AS MJ_PANAMEP                    -- 駐車場名称(PC表示名称)
                           , L306T.KB_VEKEY    KB_VEKEY                           -- 鍵ステータス
                           , L240V.MJ_MOUSI    AS MJ_BIKO                         -- メモ
                           , L240V.CD_VCL    AS CD_VCL                            -- 車両ID
                           , L315T.DT_DISABLED AS DT_DISABLED                     -- 削除指定日
                           , L310T.DT_KOSIN AS DT_KOSIN                           -- データ更新日時
                        FROM TVWL310T L310T
                       INNER JOIN 
                       			(				
			SELECT				
			          T25.CD_HANBAITEN				
			        , T25.CD_RTT				
			        , T25.CD_KAISYA				
			        , T25.CD_TENPO				
			        , T25.CD_VCL				
			        , T25.CD_CSTMR				
			        , T25.DT_KENTI				
			        , T25.DT_UKETSIKE				
			        , T25.KJ_RIKUSIM				
			        , T25.KB_NOSYASYU				
			        , T25.CD_NOGYOTAI				
			        , T25.NO_NOSEIRI				
			        , T25.CD_GCAMERA				
			        , T25.KB_RTT				
			        , T25.KN_OKYAKUSE       --お客様名カナ姓				
			        , T25.KN_OKYAKUME       --お客様名カナ名				
			        , CASE  WHEN T25.FG_NEW = '1' THEN 				
			                    CASE WHEN T25.CD_YOYAKU = 0 THEN '新規お客様' ELSE '予約お客様' END 				
			                ELSE T25.KJ_OKYAKUM END KJ_OKYAKUM --お客様名漢字				
			        , CASE  WHEN T25.KB_ONAJI = '1' THEN  T25.KN_OKYAKUSE ELSE T25.KN_SIYOSEI END KN_SIYOSEI				
			        , CASE  WHEN T25.KB_ONAJI = '1' THEN  T25.KN_OKYAKUME ELSE T25.KN_SIYOMEI END KN_SIYOMEI				
			        , REPLACE(CASE  WHEN T25.KB_ONAJI = '1' AND T25.FG_NEW = '1' THEN 				
			                    CASE WHEN T25.CD_YOYAKU = 0 THEN '新規お客様' ELSE '予約お客様' END				
			                WHEN T25.KB_ONAJI = '1' AND T25.FG_NEW = '0' THEN				
			                    T25.KJ_OKYAKUM				
			                ELSE				
			                    T25.KJ_SIYOM				
			          END ,'　','') KJ_SIYOM				
			        , T25.KJ_TANSCPMEI				
			        , T25.KJ_KYAYOBI1				
			        , T25.KJ_KYAYOBI2				
			        , T25.MJ_SYASYU				
			        , T25.MJ_COLOR				
			        , CASE WHEN T25.KN_OKYAKUSE IS NULL AND T25.KN_OKYAKUME IS NULL 				
			                  AND T25.KN_SIYOSEI IS NULL AND T25.KJ_SIYOM IS NULL THEN 				
			               '1' ELSE '0' END FG_NEW --新規フラグ				
			        , NVL(T25.CD_YOYAKU,0) CD_YOYAKU				
			        , T01.DT_YOYAKU    --予約日				
			        , T01.TM_YOTEI     --予約時間				
			        , CASE WHEN T01.KJ_MEKA IS NULL THEN NULL				
			               ELSE T01.KJ_MEKA || 'TS'				
			          END AS KJ_MEKA       --当日メカ				
			        , NVL(NVL(T101P.DD_HKYOTEI,V107.DD_HKYOTEI),T25.DD_SGYOED)    DD_HKYOTEI --引渡し予定日　予定無ければ作業完了日時				
			        , NVL(NVL(T101P.TM_HKYOTEI,V107.TM_HKYOTEI),T25.TM_SGYOED)    TM_HKYOTEI --引渡し予定時　予定無ければ作業完了日時				
			        , T01.CD_NYUSYUKKO  --入出庫区分				
			        , NVL(T101P.MJ_MOKUP,V107.MJ_MOKUP)     MJ_MOKUP        --PC用目的名称　★複数来店対応				
			        , NVL(T101P.MJ_MOKUP,V107.MJ_MOKUP) MJ_RTMOKUTEKI
                    , T22.MJ_MOUSI --申し送り事項（カンマ区切り
			        , T25.FG_TANJYOBI				
			        , T25.FG_EKEA				
			        , T25.CD_UKEST				
			        ----------------------------------------------------------------------				
			        --来店目的				
			        -- 予定情報を優先、なければ来店通知(この場合はコード98が取れる想定)				
			        , NVL(NVL(T101P.CD_MOKUTEKI ,V107.CD_MOKUTEKI),T25.CD_UMOKUTEKI) CD_UMOKUTEKI       --受付時目的コード				
			        , NVL(NVL(T101P.MJ_MOKUP,V107.MJ_MOKUP),T25.MJ_UMOKUTEKI) MJ_UMOKUTEKI              --PC用目的名称★複数来店対応				
			        , NVL(NVL(T101P.CD_MOKUTEKI_ALL,V107.CD_MOKUTEKI_ALL),T25.CD_UMOKUTEKI) CD_UMOKUTEKI_ALL    --受付時目的コード全部				
							
			        ----------------------------------------------------------------------				
			        , T25.KB_UMATIGAISYUTU KB_UMATIGAISYUTU  --待ち外出区分（デフォルトなし）				
			        , T25.FG_KYUKEIGAISYUTU FG_KYUKEIGAISYUTU  --休憩外出フラグ				
			        , CASE WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.DD_UMODORI 				
			               WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.DD_UMODORI 				
			          ELSE '' END DD_UMODORI   --外出時のみ取得				
			        , CASE WHEN T25.KB_UMATIGAISYUTU = '2' THEN T25.TM_UMODORI 				
			               WHEN T25.KB_UMATIGAISYUTU = '1' AND T25.FG_KYUKEIGAISYUTU = '1' THEN T25.TM_UMODORI 				
			          ELSE '' END TM_UMODORI   --外出時のみ取得				
			        ----------------------------------------------------------------------				
			         --その他ご用命				
			        , REGEXP_REPLACE(NVL2(T21Y.MJ_SNTAGYME,T21Y.MJ_SNTAGYME || ',','') ||  NVL2(T21R.MJ_SNTAGYME,T21R.MJ_SNTAGYME || ',','') || NVL(T21T.MJ_SNTAGYME,''),'(,$|,,$)','') MJ_SNTAGYME				
			        ----------------------------------------------------------------------				
			        , '' MJ_MEM         --★ウォッチ通知用？目的別に取得する必要がある				
			        , T25.DD_SGYOED				
			        , T25.TM_SGYOED				
			        , T10.MJ_RTMEMO             --来店者メモ				
			        , T10.CD_STAFF              --担当スタッフコード				
			        --担当店舗コード				
			        , CASE WHEN T10.KB_KYAKUZOKUSEI IN ('14','17') THEN '' ELSE NVL(T10.CD_STAFFTEN,'')   END  CD_STAFFTEN 				
			        --リスト＆ウォッチ用担当者/社				
			        , REPLACE(CASE T10.KB_KYAKUZOKUSEI WHEN '14' THEN '他社ｵｰﾅｰ' WHEN '17' THEN '' ELSE				
			                CASE WHEN T10.CD_STAFFTEN = T25.CD_TENPO THEN V224.SYAINSEIYAKU ELSE NVL(M0201.KJ_TENTANMS,'') END				
			          END ,'　','') MJ_WTANTO				
			        --代車情報				
			        ,   NVL2(T101P.CD_RTT, T101P.MJ_DAISYAME     ,V107.MJ_DAISYAME   ) MJ_DAISYAME				
			        --外出戻り日時				
			        , T25.DT_GMODORI				
			    FROM        --来店通知				
			     TVWL225T T25				
			    LEFT JOIN   --顧客基本				
			     TVWL010T T10				
			    ON   T25.CD_HANBAITEN = T10.CD_HANBAITEN				
			    AND  T25.CD_CSTMR = T10.CD_CSTMR				
			    AND  T10.CD_STAFFTEN IS NOT NULL            --※NULL値の結合があると速度がでないので重要				
			    LEFT JOIN   --共通店舗				
			      TBV0201M M0201				
			    ON   M0201.CD_HANBAITEN = T10.CD_HANBAITEN				
			    AND  M0201.CD_KAISYA = T10.CD_KAISYA				
			    AND  M0201.CD_TENPO  = T10.CD_STAFFTEN				
			    LEFT JOIN   --社員View				
							
			(				
			  SELECT				
			      T.CD_HANBAITEN				
			    , T.CD_KAISYA				
			    , T.CD_TENPO				
			    , T.CD_SYAIN				
			    , T.KJ_SYAINMEI				
			    , M223.CD_YAKUSYOKU				
			    , M231.MJ_YAKUSYOKU				
			    , T.DD_TAISYOKU				
			    , M223.MJ_MAIL				
			    , M223.CD_PEASYAIN				
			    , M223.KB_KMAILUMU				
			    , M223.CD_VLAYOUT				
			    , T.KB_SAKUSEISYS				
			    , M223.NO_GROUP				
			    , M223.NO_DISPODR				
			    , CASE M003.MJ_SETVALUE				
			       WHEN '1' THEN  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')				
			       WHEN '0' THEN REGEXP_REPLACE(T.KJ_SYAINMEI , '　','')				
			       ELSE  REGEXP_REPLACE(T.KJ_SYAINMEI , '[ 　].*$','')||NVL(M231.MJ_YAKUSYOKU, '')				
			      END SYAINSEIYAKU				
			    FROM				
			     (				
			       SELECT				
			         S244.CD_HANBAITEN				
			       , S244.CD_KAISYA				
			       , S244.CD_SYOZOTEN AS CD_TENPO				
			       , S244.CD_SYAIN				
			       , S244.KJ_SYAINMEI				
			       , S244.DD_TAISYOKU				
			       , '0' KB_SAKUSEISYS				
			       FROM				
			        TBV0214M S244				
			       UNION				
			       SELECT				
			         M222.CD_HANBAITEN				
			       , M222.CD_KAISYA				
			       , M222.CD_TENPO				
			       , M222.CD_SYAIN				
			       , M222.KJ_SYAINMEI				
			       , M222.DD_TAISYOKU				
			       , '1' KB_SAKUSEISYS				
			       FROM				
			        TVWL222M M222				
			       WHERE NOT EXISTS				
			        (				
			          SELECT *				
			          FROM				
			            TBV0214M S244				
			          WHERE				
			          S244.CD_HANBAITEN = M222.CD_HANBAITEN				
			          AND S244.CD_KAISYA = M222.CD_KAISYA				
			          AND S244.CD_SYAIN = M222.CD_SYAIN				
			          AND S244.CD_SYOZOTEN = M222.CD_TENPO -- 店舗違いは重複に含めない				
			        )				
			     ) T				
			    LEFT JOIN				
			     TVWL223M M223				
			    ON				
			        T.CD_HANBAITEN = M223.CD_HANBAITEN				
			    AND T.CD_KAISYA = M223.CD_KAISYA				
			    AND T.CD_TENPO = M223.CD_TENPO				
			    AND T.CD_SYAIN = M223.CD_SYAIN				
			    LEFT JOIN				
			     TVWL231M M231				
			    ON				
			        M223.CD_HANBAITEN = M231.CD_HANBAITEN				
			    AND M223.CD_KAISYA = M231.CD_KAISYA				
			    AND M223.CD_TENPO  = M231.CD_TENPO				
			    AND M223.CD_YAKUSYOKU = M231.CD_YAKUSYOKU				
			    LEFT JOIN 				
			     TVWL003M M003				
			    ON				
			        M231.CD_HANBAITEN = M003.CD_HANBAITEN				
			    AND M231.CD_KAISYA = M003.CD_KAISYA				
			    AND M231.CD_TENPO  = M003.CD_TENPO				
			    AND M003.CD_SETTING='0049'				
			) V224	
                ON   V224.CD_HANBAITEN = T25.CD_HANBAITEN			
                AND  V224.CD_KAISYA = T25.CD_KAISYA			
			    AND  V224.CD_TENPO  = T25.CD_TENPO			
			    AND  V224.CD_SYAIN  = T10.CD_STAFF			
			    LEFT JOIN			
			     TVWL101T T01 --予約リスト			
			    ON  T25.CD_HANBAITEN = T01.CD_HANBAITEN			
			    AND T25.CD_YOYAKU = T01.CD_YOYAKU			
			    AND T25.CD_KAISYA = T01.CD_KAISYA			
			    AND T25.CD_TENPO = T01.CD_TENPO			
			    /****　ご用命リスト ******/			
			    --予約時のご用命の集計			
			    LEFT JOIN TVWL042T T21Y			
			    ON  T21Y.CD_HANBAITEN = T01.CD_HANBAITEN			
			    AND T21Y.CD_KAISYA  = T01.CD_KAISYA			
			    AND T21Y.CD_TENPO   = T01.CD_TENPO			
			    AND T21Y.CD_VCL     = T01.CD_VCL			
			    AND T21Y.CD_CSTMR   = T01.CD_CSTMR			
			    AND T21Y.DT_YOYAKU  = T01.DT_YOYAKU			
			    AND T21Y.TM_YOTEI   = T01.TM_YOTEI			
			    --来店から受付完了前のご用命の集計			
			    LEFT JOIN TVWL043T T21R			
			    ON  T21R.CD_HANBAITEN = T25.CD_HANBAITEN			
			    AND T21R.CD_KAISYA  = T25.CD_KAISYA			
			    AND T21R.CD_TENPO   = T25.CD_TENPO			
			    AND T21R.CD_CSTMR   = T25.CD_CSTMR			
			    AND T21R.CD_VCL     = T25.CD_VCL 			
			    AND T25.DT_KENTI BETWEEN T21R.DD_SAKUSEI AND T21R.DD_SAKUSEI + 1			
			    --受付完了後のご用命の集計			
			    LEFT JOIN TVWL044T T21T			
			    ON  T25.CD_HANBAITEN = T21T.CD_HANBAITEN			
			    AND T25.CD_RTT = T21T.CD_RTUKE			
						
						
			    /****************************************			
			    　来店目的 			
			        受付前後の判定：予定リスト(101T)の来店通知IDは受付後に設定される			
			        受付前はViewから取得する			
			    *****************************************/			
			    LEFT JOIN --受付後の来店目的			
			        (			
			            SELECT			
			                  T101.CD_HANBAITEN			
			                , T101.CD_RTT			
			                --最優先目的の決定			
			                , MIN( T101.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI , TO_NUMBER(T101.CD_MOKUTEKI),T101.CD_YOYAKU )    CD_MOKUTEKI			
			                --目的名称の結合			
			                , LISTAGG(T101.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI , TO_NUMBER(T101.CD_MOKUTEKI),T101.CD_YOYAKU )           MJ_MOKUP			
			                --目的コードの結合			
			                , LISTAGG(T101.CD_MOKUTEKI,',') WITHIN GROUP( order by M.KB_MOKUTEKI, TO_NUMBER(T101.CD_MOKUTEKI) ,T101.CD_YOYAKU)         CD_MOKUTEKI_ALL			
			                --目的件数の集計（98：予約無しは除く・・・予定テーブルには98登録されない前提）			
			                , COUNT( CASE WHEN T101.CD_MOKUTEKI <> '98' THEN T101.CD_MOKUTEKI ELSE NULL END ) NO_MOKUTEKI			
			                --引渡し時間			
			                , MAX( T101.DD_HKYOTEI ) DD_HKYOTEI			
			                , MAX( T101.TM_HKYOTEI ) TM_HKYOTEI			
			                , MIN( T101.MJ_DAISYAME ) KEEP ( DENSE_RANK FIRST ORDER BY CASE WHEN T101.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , T101.CD_YOYAKU ) MJ_DAISYAME			
			            FROM    TVWL101T T101			
			                LEFT JOIN			
			                        TVWL221M M			
			                ON      T101.CD_HANBAITEN   = M.CD_HANBAITEN 			
			                AND     T101.CD_KAISYA      = M.CD_KAISYA 			
			                AND     T101.CD_TENPO       = M.CD_TENPO			
			                AND     T101.CD_MOKUTEKI    = M.CD_MOKUTEKI			
			            WHERE   T101.CD_STATUS      <> '01' --来店済み・退店			
			            AND     T101.KB_DELETE      <> '1'  --削除されていない			
			            AND     T101.CD_RTT         > 0			
			            GROUP BY 			
			                  T101.CD_HANBAITEN			
			                , T101.CD_RTT			
			        ) T101P			
			    ON  T25.CD_HANBAITEN = T101P.CD_HANBAITEN			
			    AND T25.CD_RTT = T101P.CD_RTT			
			    LEFT JOIN --今日の受付前目的			
			        (			
			            SELECT			
			                    V107.CD_HANBAITEN			
			                ,   V107.CD_KAISYA			
			                ,   V107.CD_TENPO			
			                ,   V107.CD_VCL			
			                ,   V107.CD_CSTMR			
			                ,   V107.DT_RAITEN			
			                --最優先目的の決定			
			                , MIN( V107.CD_MOKUTEKI ) KEEP ( DENSE_RANK FIRST ORDER BY M.KB_MOKUTEKI, TO_NUMBER(V107.CD_MOKUTEKI) ,V107.CD_YOYAKU) CD_MOKUTEKI			
			                --目的名称の結合			
			                ,   LISTAGG(V107.MJ_MOKUP,'/') WITHIN GROUP( order by M.KB_MOKUTEKI, TO_NUMBER(V107.CD_MOKUTEKI) ,V107.CD_YOYAKU) MJ_MOKUP			
			                --目的コードの結合			
			                ,   LISTAGG(V107.CD_MOKUTEKI,',') WITHIN GROUP( order by M.KB_MOKUTEKI, TO_NUMBER(V107.CD_MOKUTEKI) ,V107.CD_YOYAKU) CD_MOKUTEKI_ALL			
			                --目的件数の集計（98：予約無しは除く・・・予定テーブルには98登録されない前提）			
			                ,   COUNT(V107.CD_MOKUTEKI) NO_MOKUTEKI			
			                --引渡し時間			
			                , MAX( V107.DD_HKYOTEI ) DD_HKYOTEI			
			                , MAX( V107.TM_HKYOTEI ) TM_HKYOTEI			
			                , MIN( V107.MJ_DAISYAME ) KEEP ( DENSE_RANK FIRST ORDER BY CASE WHEN V107.CD_DNORIKUSI IS NULL THEN 1 ELSE 0 END , V107.CD_YOYAKU ) MJ_DAISYAME			
			            FROM			
			      (			
			SELECT			
			        T101.CD_HANBAITEN			
			    ,   T101.CD_KAISYA			
			    ,   T101.CD_TENPO			
			    ,   T101.CD_VCL			
			    ,   T101.CD_CSTMR			
			    ,   T101.DT_YOYAKU  DT_RAITEN			
			    ,   T101.CD_YOYAKU			
			    ,   T101.DT_YOYAKU			
			    ,   T101.TM_YOTEI			
			    ,   T101.CD_SMBYOYAKU			
			    ,   T101.CD_MOKUTEKI			
			    ,   T101.MJ_MOKUA			
			    ,   T101.MJ_MOKUP			
			    ,   T101.CD_NYUSYUKKO			
			    ,   T101.MJ_DAISYAME			
			    ,   T101.KJ_MEKA			
			    ,   T101.MJ_SNTAGYME			
			    ,   T101.MJ_MEM			
			    ,   T101.CD_STATUS			
			    ,   T101.CD_RTT			
			    ,   T101.DD_SGYOED			
			    ,   T101.TM_SGYOED			
			    ,   T101.DD_HKYOTEI			
			    ,   T101.TM_HKYOTEI			
			    ,   T101.KB_LYOYAKU			
			    ,   T101.KB_DELETE			
			    ,   T101.CD_DNORIKUSI			
			    ,   T101.KJ_DRIKUSIM			
			    ,   T101.KB_DNOSYASYU			
			    ,   T101.CD_DNOGYOTAI			
			    ,   T101.CD_DNOGYOTAID			
			    ,   T101.NO_DNOSEIRI			
			    ,   T101.DT_SYUKOYT			
			FROM			
			    TVWL101T T101			
			INNER JOIN  --当日直近の来店予定に絞り込む			
			(			
			    SELECT			
			            T101.CD_HANBAITEN			
			        ,   T101.CD_KAISYA			
			        ,   T101.CD_TENPO			
			        ,   T101.CD_VCL			
			        ,   T101.CD_CSTMR			
			        ,   T101.DT_YOYAKU  DT_RAITEN			
			        ,   MIN(T101.TM_YOTEI)  TM_RAITEN			
			        ,   MIN(T101.DT_SAKUSEI ) DT_SAKUSEI			
			    FROM			
			        TVWL101T T101			
			    WHERE			
			        T101.DT_YOYAKU = TO_CHAR(SYSDATE,'YYYYMMDD')			
			    AND T101.CD_STATUS = '01'			
			    AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)			
			    GROUP BY			
			            T101.CD_HANBAITEN			
			        ,   T101.CD_KAISYA			
			        ,   T101.CD_TENPO			
			        ,   T101.CD_VCL			
			        ,   T101.CD_CSTMR			
			        ,   T101.DT_YOYAKU			
			) TGT			
			ON  T101.CD_HANBAITEN   = TGT.CD_HANBAITEN			
			AND T101.CD_KAISYA      = TGT.CD_KAISYA			
			AND T101.CD_TENPO       = TGT.CD_TENPO			
			AND T101.CD_VCL         = TGT.CD_VCL			
			AND T101.CD_CSTMR       = TGT.CD_CSTMR			
			AND T101.DT_YOYAKU      = TGT.DT_RAITEN			
			AND T101.TM_YOTEI       = TGT.TM_RAITEN			
			WHERE   --ワークに無いものに絞る			
			    NOT EXISTS(			
			        SELECT 1 FROM TVWL106T TW
                    WHERE TW.CD_HANBAITEN = T101.CD_HANBAITEN
                      AND TW.CD_YOYAKU = T101.CD_YOYAKU)			
			    AND NOT EXISTS(			
			            SELECT 1 FROM TVWL225T T25			
			            WHERE   T25.CD_HANBAITEN = T101.CD_HANBAITEN			
			             AND    T25.CD_KAISYA   = T101.CD_KAISYA			
			             AND    T25.CD_TENPO    = T101.CD_TENPO			
			             AND    T25.CD_VCL      = T101.CD_VCL			
			             AND    T25.CD_CSTMR    = T101.CD_CSTMR			
			             AND    T25.DT_KENTI    BETWEEN TRUNC(SYSDATE) AND SYSDATE			
			             AND    TGT.DT_SAKUSEI > T25.DT_SAKUSEI			
			             AND    T25.CD_UKEST    IN( '00','10','20' )			
			        )			
			    AND (T101.KB_DELETE = '0' OR T101.KB_DELETE IS NULL)			
			    AND T101.CD_STATUS <> '04'			
			UNION ALL			
			SELECT			
			        T106.CD_HANBAITEN			
			    ,   T106.CD_KAISYA			
			    ,   T106.CD_TENPO			
			    ,   T106.CD_VCL			
			    ,   T106.CD_CSTMR			
			    ,   T106.DT_RAITEN			
			    ,   T106.CD_YOYAKU			
			    ,   T106.DT_YOYAKU			
			    ,   T106.TM_YOTEI			
			    ,   T106.CD_SMBYOYAKU			
			    ,   T106.CD_MOKUTEKI			
			    ,   T106.MJ_MOKUA			
			    ,   T106.MJ_MOKUP			
			    ,   T106.CD_NYUSYUKKO			
			    ,   T106.MJ_DAISYAME			
			    ,   T106.KJ_MEKA			
			    ,   T106.MJ_SNTAGYME			
			    ,   T106.MJ_MEM			
			    ,   T106.CD_STATUS			
			    ,   T106.CD_RTT			
			    ,   T106.DD_SGYOED			
			    ,   T106.TM_SGYOED			
			    ,   T106.DD_HKYOTEI			
			    ,   T106.TM_HKYOTEI			
			    ,   T106.KB_LYOYAKU			
			    ,   T106.KB_DELETE			
			    ,   '' CD_DNORIKUSI			
			    ,   '' KJ_DRIKUSIM			
			    ,   '' KB_DNOSYASYU			
			    ,   '' CD_DNOGYOTAI			
			    ,   '' CD_DNOGYOTAID			
			    ,   '' NO_DNOSEIRI			
			    ,   NULL DT_SYUKOYT			
			FROM			
			    TVWL106T T106			
			WHERE			
			    T106.DT_RAITEN = TO_CHAR(SYSDATE,'YYYYMMDD')			
			AND (T106.KB_DELETE = '0' OR T106.KB_DELETE IS NULL)			
						
			) V107			
 			            LEFT JOIN				
			                    TVWL221M M				
			            ON      V107.CD_HANBAITEN   = M.CD_HANBAITEN 				
			            AND     V107.CD_KAISYA      = M.CD_KAISYA 				
			            AND     V107.CD_TENPO       = M.CD_TENPO				
			            AND     V107.CD_MOKUTEKI    = M.CD_MOKUTEKI				
			            GROUP BY				
			                    V107.CD_HANBAITEN				
			                ,   V107.CD_KAISYA				
			                ,   V107.CD_TENPO				
			                ,   V107.CD_VCL				
			                ,   V107.CD_CSTMR				
			                ,   V107.DT_RAITEN				
			        )  V107				
			    ON  T25.CD_HANBAITEN = V107.CD_HANBAITEN				
			    AND T25.CD_KAISYA   = V107.CD_KAISYA				
			    AND T25.CD_TENPO    = V107.CD_TENPO				
			    AND T25.CD_VCL      = V107.CD_VCL				
			    AND T25.CD_CSTMR    = V107.CD_CSTMR				
			    AND T25.DT_KENTI    BETWEEN TO_DATE(V107.DT_RAITEN,'YYYYMMDD') AND TO_DATE(V107.DT_RAITEN || '235959','YYYYMMDDHH24MISS') 											
			    /**** 申し送り ******/			
             LEFT JOIN			
         (			
            SELECT  T22.CD_HANBAITEN
                ,   CASE WHEN COUNT(T22.CD_MSOKLIST) > 0 THEN 1 ELSE 0 END CNT --申し送り有無（※旧TODOリストID）			
                ,   LISTAGG( REPLACE(T22.MJ_VALUE,',','&#44;') , ',' ) WITHIN GROUP( 
                        ORDER BY 
                            CASE
                                WHEN  T22.CD_MOUSI IS NOT NULL
                                    THEN 0
                                ELSE 1
                                END
                            , T22.DT_KOSIN DESC
                            , T22.DT_SAKUSEI DESC
                            , T22.CD_MSOKLIST 
                )  MJ_MOUSI --申し送り事項（カンマ区切り）			
                , NVL(MAX(CASE WHEN T22.CD_MOUSI = '90' THEN 1 ELSE 0 END), 0) AS -- 通知禁止フラグ 			
            ,     T25.CD_RTT			
            FROM    TVWL022T T22			
            INNER JOIN 			
                    TVWL225T T25			
            ON      T22.CD_HANBAITEN = T25.CD_HANBAITEN 			
            AND     T22.CD_RTT = T25.CD_RTT 			
            AND     T25.DT_KENTI >=  TRUNC(SYSDATE-90)			
            AND     (			
                        (   			
                            T25.CD_UKEST IN ('00','10','20')    --来店通知?受付完了していない場合			
                        AND T22.CD_STATUS = '00'    --有効※期間指定の場合は、通知期間内			
                        AND (			
                                T22.KB_TUTI <> '20' 			
                            OR (T22.KB_TUTI = '20'  AND TO_CHAR(T25.DT_KENTI ,'YYYYMMDD') BETWEEN TO_CHAR(T22.DT_SAKUSEI,'YYYYMMDD') AND T22.DD_TUTIED)			
                            )			
                        )			
                        OR (			
                            T25.CD_UKEST = '30'         --受付完了の場合			
                        AND T25.CD_RTT = T22.CD_RTUKE   --退店時の来店通知ID			
                        AND T22.CD_STATUS = '00'    --有効※店内管理で剥がしたものは対象外			
                            )			
                        OR (			
                            T25.CD_UKEST = '60'         --退店している場合			
                        AND T25.CD_RTT = T22.CD_RTUKE   --退店時の来店通知ID			
                        AND T22.CD_STATUS IN ('00', '90')    --有効、完了※店内管理で剥がしたものは対象外			
                            )			
                        )			
            GROUP BY			
                    T22.CD_HANBAITEN			
                ,   T25.CD_RTT			
         ) T22			
            ON      T22.CD_HANBAITEN = T25.CD_HANBAITEN 			
            AND     T22.CD_RTT    = T25.CD_RTT 			
			
			
            )L240V			
				
                             ON  L310T.CD_HANBAITEN = L240V.CD_HANBAITEN
                             AND L310T.CD_RTT   =  L240V.CD_RTT
                             AND L310T.CD_KAISYA = L240V.CD_KAISYA
                             AND L310T.CD_TENPO =  L240V.CD_TENPO
                       INNER JOIN TVWL301M L301M
                             ON  L310T.CD_HANBAITEN = L301M.CD_HANBAITEN
                             AND L310T.CD_KAISYA  = L301M.CD_KAISYA
                             AND L310T.CD_TENPO  = L301M.CD_TENPO
                             AND L310T.CD_TAREA  = L301M.CD_TAREA
                             AND L301M.KB_TAREA  = :TENPO_OUT
                        LEFT JOIN TVWL313T L313T
                             ON  L240V.CD_HANBAITEN = L313T.CD_HANBAITEN 
                             AND L240V.CD_KAISYA = L313T.CD_KAISYA 
                             AND L240V.CD_TENPO  = L313T.CD_TENPO
                             AND L240V.CD_VCL    = L313T.CD_VCL
                             AND L240V.CD_RTT    = L313T.CD_RTT
                        LEFT JOIN TVWL315T L315T
                             ON  L313T.CD_HANBAITEN = L315T.CD_HANBAITEN 
                             AND L313T.CD_KAISYA   = L315T.CD_KAISYA 
                             AND L313T.CD_TENPO    = L315T.CD_TENPO
                             AND L313T.DD_WASHPLAN = L315T.DD_WASHPLAN
                             AND L313T.NO_WASH     = L315T.NO_WASH
                             AND L315T.KB_DELETE   = :KB_DELETE
                        LEFT JOIN TVWL306T L306T
                             ON  L240V.CD_HANBAITEN = L306T.CD_HANBAITEN 
                             AND L240V.CD_KAISYA  = L306T.CD_KAISYA 
                             AND L240V.CD_TENPO  = L306T.CD_TENPO
                             AND L240V.CD_RTT    = L306T.CD_RTT
                        LEFT JOIN TVWL319M L319M
                             ON  L306T.CD_HANBAITEN = L319M.CD_HANBAITEN 
                             AND L306T.CD_KAISYA  = L319M.CD_KAISYA 
                             AND L306T.CD_TENPO  = L319M.CD_TENPO
                             AND L306T.CD_PAREA  = L319M.CD_PAREA
                        LEFT JOIN 
			(				
			    SELECT				
			      T27.CD_HANBAITEN				
			     ,T27.CD_RTT				
			     ,T27.CD_KAOTUTI				
			     ,T27.CD_CSTMR				
			     ,T27.KN_OKYAKUSE				
			     ,T27.KN_OKYAKUME				
			     ,T27.KJ_OKYAKUM				
			     ,T27.KB_ZOKUGARA				
			     ,T25.CD_KAISYA				
			     ,T25.CD_TENPO				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.DT_KAOTUTI   ELSE M23.DT_SAKUSEI  END AS DT_KAOTUTI				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_KAOTOROKU ELSE 0               END AS CD_KAOTOROKU				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_SKAOIMG   ELSE M23.MJ_SKAOIMG  END AS MJ_SKAOIMG				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_LKAOIMG   ELSE M23.MJ_LKAOIMG  END AS MJ_LKAOIMG				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.MJ_SSKAOIMG  ELSE M23.MJ_SSKAOIMG END AS MJ_SSKAOIMG				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.KB_ZYOUTAI   ELSE '0'             END AS KB_ZYOUTAI				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.KB_SAKUJYO   ELSE '0'             END AS KB_SAKUJYO				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_KCAMERA   ELSE NULL            END AS CD_KCAMERA				
			     ,CASE WHEN M23.CD_KAOTUTI IS NULL THEN T26.CD_GROUP     ELSE NULL            END AS CD_GROUP				
			     ,T25.DT_KENTI DT_SAKUSEI				
			    FROM				
			     TVWL227T T27				
			    LEFT JOIN				
			     TVWL225T T25				
			    ON  T27.CD_HANBAITEN = T25.CD_HANBAITEN				
			    AND T27.CD_RTT = T25.CD_RTT				
			    LEFT JOIN				
			     TVWL226T T26				
			    ON  T27.CD_HANBAITEN = T26.CD_HANBAITEN				
			    AND T27.CD_KAOTUTI = T26.CD_KAOTUTI				
			    LEFT JOIN				
			     TVWL233M M23				
			     ON T25.CD_HANBAITEN = M23.CD_HANBAITEN				
			    AND T25.CD_KAISYA = M23.CD_KAISYA				
			    AND T25.CD_TENPO = M23.CD_TENPO				
			    AND T27.CD_KAOTUTI = M23.CD_KAOTUTI				
			) L241V				
                             ON  L240V.CD_HANBAITEN = L241V.CD_HANBAITEN
                             AND L240V.CD_RTT = L241V.CD_RTT
                             AND L240V.CD_CSTMR = L241V.CD_CSTMR
                       WHERE L310T.CD_HANBAITEN   = :CD_HANBAITEN
                             AND L310T.CD_KAISYA  = :CD_KAISYA
                             AND L310T.CD_TENPO   = :CD_TENPO
                             AND L310T.KB_RCHIP   = :KB_PARENT_CHIP
                             AND L310T.KB_DELETE  = :KB_DELETE           
                             AND L310T.DD_TAITEN IS NULL
                        " + condition + @"
                       ORDER BY NVL(L240V.DD_UMODORI,'00000000')
                              , NVL(L240V.TM_UMODORI,'-999')
                              , L240V.CD_RTT";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":TENPO_OUT", L3Constant.DB.KB_TAREA.TENPO_OUT);

                if (!string.IsNullOrEmpty(word) && isKanji != null)
                {
                    //検索条件を持っている場合
                    switch (target)
                    {
                        case (int)sMode.cstmrName:
                            //名前検索の場合
                            cmd.Add(":WORD", word + "%");
                            break;
                        case (int)sMode.noSeiri:
                            //車番検索の場合
                            cmd.Add(":WORD", word);
                            break;
                        default:
                            cmd.Add(":WORD", word);
                            break;
                    }
                }
                if (rttId != null)
                {
                    //来店通知IDを持っている場合
                    cmd.Add(":CD_RTT", rttId);
                }
                if (chipNo != null)
                {
                    //チップ番号を持っている場合
                    cmd.Add(":NO_RCHIP", chipNo);
                }

                this.Fill(dt, cmd);

                var list = new List<SC9L30341_Visitor_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L30341_Visitor_DTO>(list, dt);

                return list;
            }
        }



        /// <summary>
        /// 外出エリア情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public SC9L30341_TENPO_OUT_DTO GetOutTenpo(string kaisyaCd, string tenpoCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 外出エリアコード(AC9L30312) ");
            sb.AppendLine("    SELECT L301M.CD_TAREA,                       ");
            sb.AppendLine("           L301M.CD_TFLOOR                       ");
            sb.AppendLine("      FROM TVWL301M L301M                        ");
            sb.AppendLine("  WHERE                                          ");
            sb.AppendLine("        L301M.CD_HANBAITEN = :CD_HANBAITEN       ");
            sb.AppendLine("    AND L301M.CD_KAISYA = :CD_KAISYA             ");
            sb.AppendLine("    AND L301M.CD_TENPO  = :CD_TENPO              ");
            sb.AppendLine("    AND L301M.KB_TAREA  = :KB_TAREA              ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":KB_TAREA", L3Constant.DB.KB_TAREA.TENPO_OUT);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    SC9L30341_TENPO_OUT_DTO data = new SC9L30341_TENPO_OUT_DTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                }
            }
        }

        /// <summary>
        /// 戻り先エリア情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="tAreaCd"></param>
        /// <returns></returns>
        public SC9L30341_TENPO_OUT_DTO GetReturnTFloorCd(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 入口エリアコード(AC9L30312)                               ");
            sb.AppendLine("SELECT L301M.CD_TFLOOR                                        ");
            sb.AppendLine("  FROM TVWL301M L301M                                         ");
            sb.AppendLine(" WHERE L301M.CD_HANBAITEN = :CD_HANBAITEN                     ");
            sb.AppendLine("   AND L301M.CD_KAISYA = :CD_KAISYA                           ");
            sb.AppendLine("   AND L301M.CD_TENPO  = :CD_TENPO                            ");
            sb.AppendLine("   AND L301M.CD_TAREA  = :CD_TAREA                            ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":CD_TAREA", tAreaCd);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    SC9L30341_TENPO_OUT_DTO data = new SC9L30341_TENPO_OUT_DTO();
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                    return data;
                }
            }
        }


        /// <summary>
        /// 駐車エリアマスタ取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<SC9L30341_PAREA_DTO> GetPAreaMaster(string kaisyaCd, string tenpoCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" -- 駐車エリアマスタ取得(SC9L30341)                           ");
            sb.AppendLine("SELECT L319M.CD_PAREA,                                        ");
            sb.AppendLine("       L319M.MJ_PANAMEP                                       ");
            sb.AppendLine("  FROM TVWL319M L319M                                         ");
            sb.AppendLine(" WHERE L319M.CD_HANBAITEN = :CD_HANBAITEN                     ");
            sb.AppendLine("   AND L319M.CD_KAISYA   = :CD_KAISYA                         ");
            sb.AppendLine("   AND L319M.CD_TENPO    = :CD_TENPO                          ");
            sb.AppendLine("   AND L319M.FL_OUTAREA  = :DISP                              ");
            sb.AppendLine(" ORDER BY NO_OUTAREA ASC                                      ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
                cmd.Add(":DISP", L3Constant.DB.FL_OUTAREA.DISP);

                using (DataTable dt = new DataTable())
                {
                    Fill(dt, cmd);

                    if (0 == dt.Rows.Count)
                        return null;

                    if (dt.Rows[0][0] == DBNull.Value)
                        return null;

                    List<SC9L30341_PAREA_DTO> dataList = new List<SC9L30341_PAREA_DTO>();
                    CommonUtil.SetDTOListValueFromDataTable<SC9L30341_PAREA_DTO>(dataList, dt);

                    return dataList;
                }
            }
        }

        #endregion

        #region カギ、駐車エリアコード更新
        /// <summary>
        /// 車両ステータスデータ存在確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <returns></returns>
        public decimal SelectVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- カギ、駐車エリアコード更新(SC9L30341) --");
            sb.AppendLine(" SELECT CD_RTT                              ");
            sb.AppendLine("   FROM TVWL306T L306T                      ");
            sb.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN        ");
            sb.AppendLine("    AND CD_KAISYA   = :CD_KAISYA            ");
            sb.AppendLine("    AND CD_VCL      = :CD_VCL               ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                decimal rttId = 0;
                if (0 == dt.Rows.Count)
                {
                    rttId = -1;
                }
                else if (dt.Rows[0][0] == DBNull.Value)
                {
                    rttId = 0;
                }
                else
                {
                    rttId = decimal.Parse(dt.Rows[0][0].ToString());
                }


                return rttId;
            }
        }

        /// <summary>
        /// カギ、駐車エリアコード更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象区分</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        public int UpdateVehicleData(string kaisyaCd, string tenpoCd, decimal rttId, int updateClm, string param)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- カギ、駐車エリアコード更新(SC9L30341) --");
            sb.AppendLine(" UPDATE TVWL306T");
            sb.AppendLine("   SET");
            switch (updateClm)
            {
                case 0:
                    //鍵区分を更新
                    sb.AppendLine("    KB_VEKEY   = :VALUE");
                    break;
                case 1:
                    //駐車エリアコード
                    sb.AppendLine("    CD_PAREA   = :VALUE");
                    break;
                default:
                    break;
            }
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND CD_KAISYA   = :CD_KAISYA ");
            sb.AppendLine("   AND CD_TENPO    = :CD_TENPO");
            sb.AppendLine("   AND CD_RTT      = :CD_RTT");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":VALUE", param);

                int count = ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 車両ステータス作成
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="setClm">設定対象区分</param>
        /// <param name="param">設定値</param>
        /// <returns></returns>
        public int InsertVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd, decimal rttId, int setClm, string param)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス追加(AC9L30312) ");
            sb.AppendLine(" INSERT INTO TVWL306T                              ");
            sb.AppendLine("   (                                               ");
            sb.AppendLine("     CD_HANBAITEN,                                 ");
            sb.AppendLine("     CD_KAISYA,                                    ");
            sb.AppendLine("     CD_VCL,                                       ");
            sb.AppendLine("     CD_TENPO,                                     ");
            sb.AppendLine("     CD_RTT,                                       ");
            sb.AppendLine("     KB_KAISOST,                                   ");
            sb.AppendLine("     DT_DELIVERY,                                  ");
            sb.AppendLine("     DT_KSIJI,                                     ");
            sb.AppendLine("     CD_ORGPAREA,                                  ");
            sb.AppendLine("     CD_DSTPAREA,                                  ");
            sb.AppendLine("     CD_KASYAIN,                                   ");
            sb.AppendLine("     KB_SMBLINK,                                   ");
            sb.AppendLine("     NO_WORKACT,                                   ");
            sb.AppendLine("     CD_PAREA,                                     ");
            sb.AppendLine("     KB_VEKEY,                                     ");
            sb.AppendLine("     DT_SAKUSEI,                                   ");
            sb.AppendLine("     DT_KOSIN,                                     ");
            sb.AppendLine("     CD_SKSISYA,                                   ");
            sb.AppendLine("     CD_KSNSYA,                                    ");
            sb.AppendLine("     CD_SKSIKINO,                                  ");
            sb.AppendLine("     CD_KSNKINO                                    ");
            sb.AppendLine("   )                                               ");
            sb.AppendLine(" VALUES                                            ");
            sb.AppendLine("   (                                               ");
            sb.AppendLine("     :CD_HANBAITEN,                                ");
            sb.AppendLine("     :CD_KAISYA,                                   ");
            sb.AppendLine("     :CD_VCL,                                      ");
            sb.AppendLine("     :CD_TENPO,                                    ");
            sb.AppendLine("     :CD_RTT,                                      ");
            sb.AppendLine("     :KB_KAISOST,                                  ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     NULL,                                         ");
            sb.AppendLine("     :KB_SMBLINK,                                  ");
            sb.AppendLine("     '0',                                          ");

            switch (setClm)
            {
                case 0: // 鍵区分を更新
                    sb.AppendLine("    NULL,                     ");       // 駐車エリアコードにNULL
                    sb.AppendLine("    :VALUE,                   ");       // 鍵区分に設定値
                    break;
                case 1:
                    //駐車エリアコード
                    sb.AppendLine("    :VALUE,                   ");       // 駐車エリアコードに設定値
                    sb.AppendLine("    :NONE,                    ");       // 鍵区分にNULL
                    break;
                default:
                    break;
            }

            sb.AppendLine("     SYSTIMESTAMP,                                 ");
            sb.AppendLine("     SYSTIMESTAMP,                                 ");
            sb.AppendLine("     :USER_ID,                                     ");
            sb.AppendLine("     :USER_ID,                                     ");
            sb.AppendLine("     :PROGRAM_ID,                                  ");
            sb.AppendLine("     :PROGRAM_ID                                   ");
            sb.AppendLine("   )                                               ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":CD_RTT", rttId);
                switch (setClm)
                {
                    case 0:
                        //鍵区分を更新
                        break;
                    case 1:
                        //駐車エリアコード
                        cmd.Add(":NONE", L3Constant.DB.KB_VEKEY.NONE);
                        break;
                    default:
                        break;
                }
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);
                cmd.Add(":VALUE", param);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 車両ステータス初期化
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象区分</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        public int ReSetVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd, decimal rttId, int updateClm, string param)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 初期ステータス登録　車両ステータス更新(AC9L30312) ");
            sb.AppendLine(" UPDATE                                             ");
            sb.AppendLine("   TVWL306T                                         ");
            sb.AppendLine(" SET                                                ");
            sb.AppendLine("   CD_TENPO    = :CD_TENPO,                         ");
            sb.AppendLine("   CD_RTT      = :CD_RTT,                           ");
            sb.AppendLine("   KB_KAISOST  = :KB_KAISOST,                       ");
            sb.AppendLine("   DT_DELIVERY = NULL,                              ");
            sb.AppendLine("   DT_KSIJI    = NULL,                              ");
            sb.AppendLine("   CD_KASYAIN  = NULL,                              ");
            sb.AppendLine("   CD_ORGPAREA = NULL,                              ");
            sb.AppendLine("   CD_DSTPAREA = NULL,                              ");
            sb.AppendLine("   KB_SMBLINK  = :KB_SMBLINK,                       ");
            sb.AppendLine("   NO_WORKACT  = '0',                               ");
            switch (updateClm)
            {
                case 0:
                    //鍵区分を更新
                    sb.AppendLine("    KB_VEKEY   = :VALUE,                    ");
                    sb.AppendLine("    CD_PAREA   = NULL,                      ");
                    break;
                case 1:
                    //駐車エリアコード
                    sb.AppendLine("    KB_VEKEY   = :NONE,                     ");
                    sb.AppendLine("    CD_PAREA   = :VALUE,                    ");
                    break;
                default:
                    break;
            }
            sb.AppendLine("   DT_KOSIN    = SYSTIMESTAMP,                      ");
            sb.AppendLine("   CD_KSNSYA   = :USER_ID,                          ");
            sb.AppendLine("   CD_KSNKINO  = :PROGRAM_ID                        ");
            sb.AppendLine(" WHERE                                              ");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN                 ");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA                       ");
            sb.AppendLine("   AND CD_VCL    = :CD_VCL                          ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":CD_RTT", rttId);
                cmd.Add(":KB_KAISOST", L3Constant.DB.KB_KAISOST.NONE);
                cmd.Add(":KB_SMBLINK", L3Constant.DB.KB_SMBLINK.NONE);
                switch (updateClm)
                {
                    case 0:
                        //鍵区分を更新
                        break;
                    case 1:
                        //駐車エリアコード
                        cmd.Add(":NONE", L3Constant.DB.KB_VEKEY.NONE);
                        break;
                    default:
                        break;
                }
                cmd.Add(":VALUE", param);
                cmd.Add(":USER_ID", UserId);
                cmd.Add(":PROGRAM_ID", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }

        #endregion
    }
}
