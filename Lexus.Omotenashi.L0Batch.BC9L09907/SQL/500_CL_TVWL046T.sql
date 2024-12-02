--TVWL046T (CSV出力ログテーブル)
--削除条件：指示日時が過去(指定期間以前)のデータを削除
DELETE 
FROM
    TVWL046T 
WHERE
    CD_KAISYA = :CD_KAISYA 
    AND CD_TENPO = :CD_TENPO 
    AND TO_CHAR(DT_SYUTURYOKU, 'YYYYMMDD') <= TO_CHAR( 
        SYSDATE - ( 
            SELECT
                MJ_SETVALUE 
            FROM
                TVWL003M 
            WHERE
                CD_KAISYA = :CD_KAISYA 
                AND CD_TENPO = :CD_TENPO 
                AND CD_GMBLOCK = 'L00' 
                AND CD_SETTING = '0052'
        ) 
        , 'YYYYMMDD'
    )