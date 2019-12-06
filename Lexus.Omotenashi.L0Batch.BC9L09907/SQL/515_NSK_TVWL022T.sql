------------------------------------------------------------------------------------------
--申し送りリスト_TVWL022T
--データ保存期間以外のデータを削除
--当日ではなく、翌日バッチを実行するので、実行のタイミングで昨日のデータも残るべき
------------------------------------------------------------------------------------------

DELETE FROM TVWL022T
WHERE CD_MSOKLIST IN (SELECT CD_MSOKLIST
					FROM TVWL022T T2
					INNER JOIN TVWL003M T3
					 ON T2.CD_KAISYA = T3.CD_KAISYA
					 AND T2.CD_TENPO = T3.CD_TENPO
					 AND T3.CD_GMBLOCK = 'L00'
					 AND T3.CD_SETTING = '0041'
					WHERE T2.CD_KAISYA = :CD_KAISYA
					AND T2.CD_TENPO = :CD_TENPO
					AND TO_CHAR(T2.DT_KOSIN,'YYYYMMDD') < TO_CHAR((SYSDATE - T3.MJ_SETVALUE),'YYYYMMDD'))