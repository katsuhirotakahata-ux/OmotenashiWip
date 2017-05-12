using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L00242Model : BaseModel
    {
        /// <summary>
        /// 顔認証エリア情報
        /// </summary>
        public SC9L00242FaceAreaData FaceAreaData { get; set; }

        /// <summary>
        /// 顔チップリスト(紐付済み)
        /// </summary>
        public List<FaceChipData> LinkedFaceChipDataList { get; set; }

        /// <summary>
        /// 店舗フロアリスト
        /// </summary>
        public List<TenpoFloorModel> TenpoFloorList { get; set; }

        /// <summary>
        /// アバターアイコンリスト
        /// </summary>
        public List<FaceChipData> AvatarIconList { get; set; }

        /// <summary>
        /// 画面表示モード
        /// </summary>
        public string displayMode { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 画面表示モード
        /// </summary>
        public string tAreaCd { get; set; }

        /// <summary>
        /// 画面表示モード
        /// </summary>
        public string tFloorCd { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// グルーピング表示可
        /// </summary>
        public bool HasFaceGroup(string GroupId)
        {
            if (string.IsNullOrWhiteSpace(GroupId))
            {
                return false;
            }

            L0ServiceContext l0SvcCon = new L0ServiceContext(this.PushUserId);
            return l0SvcCon.SC9L00242Service.HasGroupFace(CdKaisya, CdTenpo, GroupId);
        }
    }


    /// <summary>
    /// SC9L20115の顔認証エリア情報を保持するクラス
    /// </summary>
    public class SC9L00242FaceAreaData
    {
        /// <summary>
        /// 顔認証情報リスト
        /// </summary>
        public List<FaceChipData> FaceChipList { get; set; }

        /// <summary>
        /// 続柄区分より続柄名称を取得します。
        /// </summary>
        /// <param name="KbZokugara">続柄区分</param>
        /// <returns></returns>
        public string GetZokugaraName(string KbZokugara)
        {
            string name = "";
            switch (KbZokugara)
            {
                case "0":
                    name = "ご本人";
                    break;
                case "1":
                    name = "配偶者";
                    break;
                case "2":
                    name = "お子様";
                    break;
                case "3":
                    name = "ご両親";
                    break;
                case "4":
                    name = "ご友人";
                    break;
                case "9":
                    name = "お連れ様";
                    break;
                default:
                    break;
            }
            return name;
        }
    }
}
