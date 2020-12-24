using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    public interface IBC9L20140Repository
    {
        /// <summary>
        /// 削除対象データの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="jyogaiJikan">除外時間</param>
        /// <param name="faceImgSaveFlg">顔画像保存フラグ</param>
        /// <returns></returns>
        DataTable GetDelFaceImgs(string kaisyaCd, string tenpoCd, decimal jyogaiJikan, string faceImgSaveFlg);

        /// <summary>
        /// 顔通知履歴のファイル削除フラグを更新する
        /// </summary>
        /// <param name="kaotutiCd">会社コード</param>
        /// <returns></returns>
        int UpdateFaceNotifyHistory(decimal kaotutiCd);

        //おもてなし-1029 a.yoneda 2018/11/19 ST
        /// <summary>
        /// 顔通知履歴のデータを削除する
        /// </summary>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <returns></returns>
        int DeleteFaceNotifyHistory(decimal kaotutiCd);
        //おもてなし-1029 a.yoneda 2018/11/19 ED
    }
}
