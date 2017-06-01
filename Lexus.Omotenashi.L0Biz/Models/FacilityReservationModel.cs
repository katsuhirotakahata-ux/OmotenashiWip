using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class FacilityReservationModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public FacilityReservationModel()
        {
        }

        /// <summary>
        /// 施設予約情報DTOで初期化
        /// </summary>
        /// <param name="dto"></param>
        public FacilityReservationModel(FacilityReservationDTO dto)
        {
            FacilityId = dto.FacilityId;
            FacilityName = dto.FacilityName;
            FacilitySub1 = dto.FacilitySub1;
            FacilitySub2 = dto.FacilitySub2;
            FacilityNameHtml = CreateNameHtml(dto.FacilityName, dto.FacilitySub1, dto.FacilitySub2);
            YoyakuId = dto.YoyakuId;
            SeqNo = dto.SeqNo;
            DdKaisi = dto.DdKaisi;
            TmKaisi = dto.TmKaisi;
            DdSyuryo = dto.DdSyuryo;
            TmSyuryo = dto.TmSyuryo;
        }

        /// <summary>
        /// 施設コード
        /// </summary>
        public decimal FacilityId { get; set; }

        /// <summary>
        /// 施設名称
        /// </summary>
        public string FacilityName { get; set; }

        /// <summary>
        /// 施設備考１
        /// </summary>
        public string FacilitySub1 { get; set; }

        /// <summary>
        /// 施設備考２
        /// </summary>
        public string FacilitySub2 { get; set; }

        /// <summary>
        /// 施設名表示用HTML
        /// </summary>
        public string FacilityNameHtml { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal YoyakuId { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        public int SeqNo { get; set; }

        /// <summary>
        /// 利用開始日
        /// </summary>
        public string DdKaisi { get; set; }

        /// <summary>
        /// 利用開始時刻
        /// </summary>
        public string TmKaisi { get; set; }

        /// <summary>
        /// 利用終了日
        /// </summary>
        public string DdSyuryo { get; set; }

        /// <summary>
        /// 利用終了時刻
        /// </summary>
        public string TmSyuryo { get; set; }

        /// <summary>
        /// 施設名表示用HTMLを生成します。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="sub1"></param>
        /// <param name="sub2"></param>
        /// <returns></returns>
        private string CreateNameHtml(string name, string sub1, string sub2)
        {
            if (!string.IsNullOrEmpty(sub1) && !string.IsNullOrEmpty(sub2))
            {
                return name + "\r\n" + sub1 + "\r\n" + sub2;
            }
            if (!string.IsNullOrEmpty(sub1))
            {
                return name + "\r\n" + sub1;
            }
            if (!string.IsNullOrEmpty(sub2))
            {
                return name + "\r\n" + sub2;
            }
            return name;
        }
    }
}
