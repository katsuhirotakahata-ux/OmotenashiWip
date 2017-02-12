using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IVehicleWorkStatusSerive
    {
        /// <summary>
        /// 作業状況登録
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        int SetWorkStatus(CommonKey commonKey);

#if false
        /// <summary>
        /// 作業状況登録
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        bool CheckChangedWorkStatus(MC9L30501WorkStatusDTO checkDTO);


        /// <summary>
        /// 引渡予定日時更新処理
        /// </summary>
        void UpdateHikiwatashiDate();

        /// <summary>
        /// 作業実績更新処理
        /// </summary>
        void UpdateWorkStatus();
#endif
    }
}
