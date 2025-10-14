using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.Common.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lexus.Omotenashi.L2Biz.Service
{
	class BC9L20154Service : BaseService<L2ServiceContext, L2DbAccessContext>, IBC9L20154Service
	{
		#region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public BC9L20154Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開関数

		/// <summary>
		/// ゲートカメラ画像削除バッチ
		/// </summary>
		/// <param name="kaisyaCd">会社コード</param>
		/// <param name="tenpoCd">店舗コード</param>
		/// <param name="gCameraPicturePath">ゲートカメラ画像のルートパス</param>
		/// <param name="dateSeparation">保存基準日付</param>
		/// <returns></returns>
		/// <remarks></remarks>
		public void DelGCameraImgBatch(string kaisyaCd, string tenpoCd, string gCameraPicturePath, string dateSeparation){

			//ディレクトリ一覧
			string[] directories = null;

			try
			{
				//ディレクトリ一覧を取得
				directories = Directory.GetDirectories(Path.Combine(gCameraPicturePath, this.ServiceContext.HanbaitenCd , kaisyaCd, tenpoCd), "*");
				foreach (var directory in directories)
				{
					//保存基準日付と比較。同じor古い:true
					if (dateSeparation.CompareTo(directory.Substring(directory.Length-8)) >= 0)
					{
						try
						{
							//ディレクトリを削除
							Directory.Delete(directory, true);
							Log.Info(string.Format("Successfully deleted: " + directory));
						}
						catch(Exception e)
						{
							Log.Error(string.Format("Failed to delete " + directory));
							Log.Error(e.Message, e.StackTrace);
						}
					}
				}
			}
			//ディレクトリが一つもない場合
			catch(DirectoryNotFoundException e)
			{
				Log.Info(string.Format("No Directory Found"));
			}
			catch(Exception e)
			{
				Log.Error(e.Message, e.StackTrace);
			}
		}
		
		#endregion
	}
}
