using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    public interface IBC9L20140Service
    {
        /// <summary>
        /// 顔画像削除バッチ
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="facePicturePath">顔画像のルートパス</param>
        /// <param name="jyogaiJikan">除外時間</param>
        /// <returns></returns>
        /// <remarks></remarks>
        void DelFaceImgBatch(string kaisyaCd, string tenpoCd, string facePicturePath, decimal jyogaiJikan);
    }
}
