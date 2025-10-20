--TVWL310T (来店者_店内情報テーブル)
--削除条件：来店テーブル(225T)の退店済み(受付ステータス = 60)で且つ退店日が指定日以前の来店通知IDをKeyとして来店者_店内情報テーブル(310T)のデータを削除
DELETE FROM TVWL310T 
WHERE CD_KAISYA = :CD_KAISYA 
AND CD_TENPO = :CD_TENPO 
AND CD_RTT IN (SELECT CD_RTT 
                 FROM TVWL225T 
                WHERE CD_KAISYA = :CD_KAISYA 
                  AND CD_TENPO  = :CD_TENPO 
                  AND (
                            ( CD_UKEST  = '60' AND TO_CHAR(DT_TAITEN,'YYYYMMDD') <= TO_CHAR(SYSDATE - (SELECT MJ_SETVALUE FROM TVWL003M WHERE CD_KAISYA = :CD_KAISYA AND CD_TENPO = :CD_TENPO AND CD_GMBLOCK = 'L03' AND CD_SETTING = '0037'),'YYYYMMDD'))
                         OR (                      TO_CHAR(DT_KENTI ,'YYYYMMDD') < TO_CHAR(SYSDATE - (SELECT MJ_SETVALUE FROM TVWL003M WHERE CD_KAISYA = :CD_KAISYA AND CD_TENPO = :CD_TENPO AND CD_GMBLOCK = 'L00' AND CD_SETTING = '0035'),'YYYYMMDD'))
                      )
              )

