--ご用命リスト_TVWL021T
--削除条件：テータ更新日時(DT_KOSIN)が過去(指定日数より前)のデータを削除

DELETE 
FROM
    TVWL021T 
WHERE
    CD_HANBAITEN = :CD_HANBAITEN
    AND CD_GYMELIST IN ( 
        SELECT
            CD_GYMELIST 
        FROM
            TVWL021T T2 
            INNER JOIN TVWL003M T3 
                ON T2.CD_HANBAITEN = T3.CD_HANBAITEN
                AND T2.CD_KAISYA = T3.CD_KAISYA 
                AND T2.CD_TENPO = T3.CD_TENPO 
                AND T3.CD_GMBLOCK = 'L00' 
                AND T3.CD_SETTING = '0038' 
            LEFT JOIN TVWL101T T4 
                ON T2.CD_HANBAITEN = T4.CD_HANBAITEN
                AND T2.CD_YOYAKU = T4.CD_YOYAKU 
            LEFT JOIN TVWL225T T5 
                ON T2.CD_HANBAITEN = T5.CD_HANBAITEN
                AND T2.CD_RTUKE = T5.CD_RTT 
        WHERE
            T2.CD_HANBAITEN = :CD_HANBAITEN
            AND T2.CD_KAISYA = :CD_KAISYA 
            AND T2.CD_TENPO = :CD_TENPO 
            AND ( 
                ( 
                    T4.CD_YOYAKU IS NOT NULL 
                    AND T4.DT_YOYAKU < TO_CHAR((SYSDATE - T3.MJ_SETVALUE), 'YYYYMMDD')
                ) 
                OR ( 
                    T5.CD_RTT IS NOT NULL 
                    AND T5.DT_KENTI < TRUNC(SYSDATE - T3.MJ_SETVALUE)
                ) 
                OR ( 
                    T4.CD_YOYAKU IS NULL 
                    AND T5.CD_RTT IS NULL 
                    AND TO_CHAR(T2.DT_KOSIN, 'YYYYMMDD') < TO_CHAR((SYSDATE - T3.MJ_SETVALUE), 'YYYYMMDD')
                )
            )
    )