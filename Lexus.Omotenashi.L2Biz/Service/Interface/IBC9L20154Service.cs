using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
	public interface IBC9L20154Service
	{
		/// <summary>
		/// ゲートカメラ画像削除バッチ
		/// </summary>
		/// <param name="kaisyaCd">会社コード</param>
		/// <param name="tenpoCd">店舗コード</param>
		/// <param name="gCameraPicturePath">ゲートカメラ画像のルートパス</param>
		/// <param name="dateSeparation">最終保存日付</param>
		/// <returns></returns>
		/// <remarks></remarks>
		void DelGCameraImgBatch(string kaisyaCd, string tenpoCd, string gCameraPicturePath, string dateSeparation);
	}
}
