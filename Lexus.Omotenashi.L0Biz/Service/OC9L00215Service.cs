using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class OC9L00215Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00215Service
    {
        public OC9L00215Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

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
            OC9L00215Model model = new OC9L00215Model();

            // 必須項目チェック
            IsCommonParameter(CdKaisya, CdTenpo);

            // チップ情報を取得
            model.chipInfo = GetChipInfo(CdKaisya, CdTenpo, rttId, chipNo);

            // テーブル情報を取得
            model.tableInfo = GetTableInfo(CdKaisya, CdTenpo);

            // 来店者情報を取得
            model.visitorInfo = GetVisitorInfo(CdKaisya, CdTenpo, CstmrId);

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
            // 必須項目チェック
            IsCommonParameter(cdKaisya, cdTenpo);

            OC9L00215ChipInfo wChipData = new OC9L00215ChipInfo();
            OC9L00215ChipInfoDTO wchipDto = this.DbContext.OC9L00215.GetChipInfo(cdKaisya, cdTenpo, rttId, chipNo);
            wChipData.ChipNo = chipNo;
            wChipData.CdTArea = wchipDto.cdTArea;
            wChipData.CdTableNo = wchipDto.cdTableNo;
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

            List<OC9L00215TableInfoDTO> wTableDto = this.DbContext.OC9L00215.GetTableInfo(cdKaisya, cdTenpo);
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
            // 必須項目チェック
            IsCommonParameter(cdKaisya, cdTenpo);

            // 来店者情報を取得
            OC9L00215VisitorInfo wVstData = new OC9L00215VisitorInfo();
            OC9L00215VisitorInfoDTO wVstDto = this.DbContext.OC9L00215.GetVisitorInfo(cdKaisya, cdTenpo, cstmrId);
            wVstData.cstmrId = wVstDto.cstmrId;
            if (wVstDto.mjRtMemo != null)
                wVstData.MjRtMemo = wVstDto.mjRtMemo.Replace("\\n", "\n");
            if (wVstDto.dtTJisseki.HasValue)
                wVstData.BeforTeicya = wVstDto.dtTJisseki.Value.ToString("HH:mm");
            wVstData.BeforTeicya = wVstData.BeforTeicya + " " + wVstDto.mjDrink;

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

            // 変更されたメモを登録する
            for (int i = 0; i < visitorMemo.Count; i++) 
            {
                // 来店者メモを送信する
                ret += this.DbContext.OC9L00215.SetVisitorMemo(visitorMemo[i].cstmrId, visitorMemo[i].MjRtMemo);
            }

            return ret;
        } 
    }
}
