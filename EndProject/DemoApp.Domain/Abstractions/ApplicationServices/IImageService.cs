using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Images;
using DemoApp.Domain.Models.Users;
using Microsoft.AspNetCore.Http;

namespace DemoApp.Domain.Abstractions.ApplicationServices
{
    public interface IImageService
    {
        Task<PageResult<ImageViewModel>> GetImages(ImageSearchQuery query);
        Task<ResponseResult> UploadImages(UploadImageViewModel model, UserProfileModel? currentUser = null);

        Task<ResponseResult> UpdateImage(UpdateImageViewModel model, UserProfileModel? currentUser = null);
        Task<ResponseResult> DeleteImage(Guid imageId);

        Task<ResponseResult> UpdateStatus(UpdateStatusViewModel model);
    }
}
