
namespace OmotenashiPortalSite.Model
{
    public class UserInfo
    {
        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaiten { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        public string CdSyain { get; set; }

        /// <summary>
        /// 販売店利用フラグ
        /// </summary>
        public string FlgHanbaiten { get; set; }

        /// <summary>
        /// ディーラーコード
        /// </summary>
        public string CdDealer { get; set; }
    }
}