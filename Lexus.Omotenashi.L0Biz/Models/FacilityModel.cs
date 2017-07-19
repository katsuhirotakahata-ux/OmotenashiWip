using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 施設
    /// </summary>
    public class FacilityModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public FacilityModel()
        {
        }

        /// <summary>
        /// 施設情報DTOで初期化
        /// </summary>
        /// <param name="dto"></param>
        public FacilityModel(FacilityDTO dto)
        {
            Id = dto.Id;
            Name = dto.Name;
            NameHtml = CreateNameHtml(dto.Name, dto.Sub1, dto.Sub2);
        }

        /// <summary>
        /// 施設コード
        /// </summary>
        public decimal Id { get; set; }

        /// <summary>
        /// 施設名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 施設名表示用HTML
        /// </summary>
        public string NameHtml { get; set; }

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
                return name + "<span>" + sub1 + "<br>" + sub2 + "</span>";
            }
            if (!string.IsNullOrEmpty(sub1))
            {
                return name + "<span>" + sub1 + "</span>";
            }
            if (!string.IsNullOrEmpty(sub2))
            {
                return name + "<span>" + sub2 + "</span>";
            }
            return name;
        }
    }
}
