using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class OC9L00215Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00215Service
    {
        public OC9L00215Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #region 定数
        public const string funcId = "OC9L00215";
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }
        #endregion

        /// <summary>
        /// 共通パラメータの入力をチェック
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        private void IsCommonParameter(string CdKaisya, string CdTenpo) 
        {
            // 会社コードエラー
            if (String.IsNullOrEmpty(CdKaisya))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 店舗コードエラー
            if (String.IsNullOrEmpty(CdTenpo))
                throw new ArgumentException("Argment Err (kaisyaCd)");
        }

        /// <summary>
        /// チップ/来店者/情報を取得する
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="CstmrId"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public OC9L00215Model GetVisitorChipInfo(string CdKaisya, string CdTenpo, decimal CstmrId, decimal rttId, decimal chipNo)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, rttId:{2}, CstmrId:{3} ", CdKaisya, CdTenpo, rttId, CstmrId));

            OC9L00215Model model = new OC9L00215Model();

            // 必須項目チェック
            IsCommonParameter(CdKaisya, CdTenpo);

            // チップ情報を取得
            model.chipInfo = GetChipInfo(CdKaisya, CdTenpo, rttId, chipNo);

            // テーブル情報を取得
            model.tableInfo = GetTableInfo(CdKaisya, CdTenpo);

            // 来店者情報を取得
            model.visitorInfo = GetVisitorInfo(CdKaisya, CdTenpo, CstmrId);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return model;
        }

        /// <summary>
        /// チップ情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public OC9L00215ChipInfo GetChipInfo(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, rttId:{2}, chipNo:{3} ", cdKaisya, cdTenpo, rttId, chipNo));

            // 必須項目チェック
            IsCommonParameter(cdKaisya, cdTenpo);

            OC9L00215ChipInfo wChipData = new OC9L00215ChipInfo();

            string dbaccess = "GetChipInfo";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            OC9L00215ChipInfoDTO wchipDto = this.DbContext.OC9L00215.GetChipInfo(cdKaisya, cdTenpo, rttId, chipNo);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            wChipData.ChipNo = chipNo;
            wChipData.CdTArea = wchipDto.cdTArea;
            wChipData.CdTableNo = wchipDto.cdTableNo;
            wChipData.KaotutiId = wchipDto.KaotutiId;

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return wChipData;
        }

        /// <summary>
        /// テーブル情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<OC9L00215TableInfo> GetTableInfo(string cdKaisya, string cdTenpo)
        {
            // 必須項目チェック
            IsCommonParameter(cdKaisya, cdTenpo);

            string dbaccess = "GetTableInfo";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            List<OC9L00215TableInfoDTO> wTableDto = this.DbContext.OC9L00215.GetTableInfo(cdKaisya, cdTenpo);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            List<OC9L00215TableInfo> Tarea = new List<OC9L00215TableInfo>();
            for (int i = 0; i < wTableDto.Count; i++)
            {
                bool IsExsit = false;
                for (int j = 0; j < Tarea.Count; j++)
                {
                    // 店内エリアコードがあるか
                    if (Tarea[j].cdTArea == wTableDto[i].cdTArea)
                        IsExsit = true;
                }

                // エリアがない
                if (IsExsit == false)
                {
                    OC9L00215TableInfo wArea = new OC9L00215TableInfo();
                    wArea.cdTArea = wTableDto[i].cdTArea;
                    wArea.kbTArea = wTableDto[i].kbTArea;
                    wArea.mjTAreaName = wTableDto[i].mjTAreaName;
                    wArea.cdTableNo = new List<string> { };
                    Tarea.Add(wArea);
                }
            }

            for (int i = 0; i < wTableDto.Count; i++)
            {
                for (int j = 0; j < Tarea.Count; j++)
                {
                    // 店内エリアコードが一緒でテーブルNoがnullではない
                    if (Tarea[j].cdTArea == wTableDto[i].cdTArea && wTableDto[i].cdTableNo != null)
                        Tarea[j].cdTableNo.Add(wTableDto[i].cdTableNo);
                }
            }
            return Tarea;
        }

        /// <summary>
        /// 来店者情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cstmrId"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public OC9L00215VisitorInfo GetVisitorInfo(string cdKaisya, string cdTenpo, decimal cstmrId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, cstmrId:{2} ", cdKaisya, cdTenpo, cstmrId));

            // 必須項目チェック
            IsCommonParameter(cdKaisya, cdTenpo);

            // 来店者情報を取得
            OC9L00215VisitorInfo wVstData = new OC9L00215VisitorInfo();

            string dbaccess = "GetVisitorInfo";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            OC9L00215VisitorInfoDTO wVstDto = this.DbContext.OC9L00215.GetVisitorInfo(cdKaisya, cdTenpo, cstmrId);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            wVstData.cstmrId = wVstDto.cstmrId;
            if (wVstDto.mjRtMemo != null)
                wVstData.MjRtMemo = wVstDto.mjRtMemo.Replace("\\n", "\n");
            if (wVstDto.dtTJisseki.HasValue)
                wVstData.BeforTeicya = wVstDto.dtTJisseki.Value.ToString("HH:mm");
            wVstData.BeforTeicya = wVstData.BeforTeicya + " " + wVstDto.mjDrink;

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return wVstData;
        }

        /// <summary>
        /// 来店者メモを更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="visitorMemo"></param>
        /// <returns></returns>
        public int SetVisitorMemoInfo(string cdKaisya, string cdTenpo, List<OC9L00215VisitorInfo> visitorMemo) 
        {
            int ret = 0;

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}", cdKaisya, cdTenpo));

            // 変更されたメモを登録する
            for (int i = 0; i < visitorMemo.Count; i++) 
            {
                // 来店者メモを更新する
                string dbaccess = "SetVisitorMemo";
                SqlTraceLog(LogDiv.SQL_START, dbaccess);
                int cnt = this.DbContext.OC9L00215.SetVisitorMemo(visitorMemo[i].cstmrId, visitorMemo[i].MjRtMemo);
                SqlTraceLog(LogDiv.SQL_END, dbaccess);
                
                // メモの更新が異常の時
                if (cnt <= 0 || 1 < cnt)
                {
                    Log.Error("DB Update Error :OC9L00215:SetVisitorMemo,UpdateCnt:" + cnt + ",cstmrid:" + visitorMemo[i].cstmrId + ",memo:" + visitorMemo[i].MjRtMemo);
                }
                ret += cnt; // 更新件数
            }
            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret;
        }

        /// <summary>
        /// 指定店内エリア内に同じ来店通知IDのチップの数
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="cdTare"></param>
        /// <returns></returns>
        public int GetSameTenpoAreaChipCnt(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo, string cdTare)
        {
            int cnt = 0;

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, rttId:{2}, chipNo:{3}, cdTare:{4}", cdKaisya, cdTenpo, rttId, chipNo, cdTare));

            // 必須項目チェック
            IsCommonParameter(cdKaisya, cdTenpo);

            // 店内エリアコード
            if (String.IsNullOrEmpty(cdTare))
                throw new ArgumentException("Argment Err (cdTare)");

            string dbaccess = "GetSameTenpoChipCnt";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            cnt = this.DbContext.OC9L00215.GetSameTenpoAreaChipCnt(cdKaisya, cdTenpo, rttId, chipNo, cdTare);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return cnt;
        }

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string sqlName)
        {
            // 共通メッセージ
            string msg = "機能ID:" + funcId + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
                    break;
            }
        }
        #endregion
    }
}
