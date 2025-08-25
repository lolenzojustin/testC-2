using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Users;
using DemoApp.Domain.Models.Variants;

namespace DemoApp.Domain.Abstractions.ApplicationServices
{
    public interface IVariantService
    {
        Task<ResponseResult> CreateVariant(CreateVariantViewModel model, UserProfileModel currentUser);
        Task<ResponseResult> UpdateVariant(UpdateVariantViewModel model, UserProfileModel currentUser);
        Task<ResponseResult> DeleteVariant(Guid variantId);
        Task<VariantViewModel> GetVariantById(Guid variantId);

        Task<ResponseResult> UpdateStatus(UpdateStatusViewModel model);
    }
}
