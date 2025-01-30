using Newtonsoft.Json;
using System;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 重要メモ情報Model
    /// </summary>
    public class ZyuyoMemoModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ZyuyoMemoModel()
        {
        }

        /// <summary>
        /// 重要メモで初期化
        /// </summary>
        /// <param name="dto">重要メモDTO</param>
        public ZyuyoMemoModel(ZyuyoMemoDTO dto)
        {
            CdZyuyoMemt = dto.CdZyuyoMem;
            MjZyuyoMem = dto.MjZyuyoMem;
            JymtkyMd = dto.JymtkyMd;
        }

        /// <summary>
        /// 重要メモID
        /// </summary>
        [JsonProperty(PropertyName = "CdZyuyoMemt")]
        public decimal CdZyuyoMemt { get; set; }

        public decimal CdCstmr { get; set; }
        /// <summary>
        /// 重要メモ内容
        /// </summary>
        [JsonProperty(PropertyName = "MjZyuyoMem")]
        public string MjZyuyoMem { get; set; }

        /// <summary>
        /// 重要メモ登録年月日
        /// </summary>
        [JsonProperty(PropertyName = "JymtkyMd")]
        public string JymtkyMd { get; set; }

    }
}
