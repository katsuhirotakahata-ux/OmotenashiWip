------------------------------------------------------------------------------------------
--来店_客リスト_TVWL227T
--データ保存期間以外のデータを削除
--当日ではなく、翌日バッチを実行するので、実行のタイミングで昨日のデータも残るべき
------------------------------------------------------------------------------------------

DELETE FROM TVWL227T
WHERE CD_KAOTUTI in (SELECT CD_KAOTUTI
						FROM TVWL226T T2
						INNER JOIN TVWL003M T3
						 ON T2.CD_KAISYA = T3.CD_KAISYA
						 AND T2.CD_TENPO = T3.CD_TENPO
						 AND T3.CD_GMBLOCK = 'L00'
						 AND T3.CD_SETTING = '0031'
						INNER JOIN TVWL003M T4 ON T2.CD_KAISYA = T4.CD_KAISYA
						 AND T2.CD_TENPO = T4.CD_TENPO
						 AND T4.CD_GMBLOCK = 'L00'
						 AND T4.CD_SETTING = '0032'
						WHERE T2.CD_KAISYA = :CD_KAISYA
						AND T2.CD_TENPO = :CD_TENPO
 						AND ((T2.KB_ZYOUTAI = '8' AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T3.MJ_SETVALUE),'YYYYMMDD'))
 							OR (T2.KB_ZYOUTAI <> '8' AND TO_CHAR(T2.DT_KAOTUTI,'YYYYMMDD') < TO_CHAR((SYSDATE - T4.MJ_SETVALUE),'YYYYMMDD'))))