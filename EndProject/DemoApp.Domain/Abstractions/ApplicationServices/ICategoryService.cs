using DemoApp.Domain.Models.Categories;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Users;

namespace DemoApp.Domain.Abstractions.ApplicationServices
{
    public interface ICategoryService
    {
        Task<ResponseResult> CreateCategory(CreateCategoryViewModel model, UserProfileModel currentUser);
        Task<ResponseResult> UpdateCategory(UpdateCategoryViewModel model, UserProfileModel currentUser);
        Task<ResponseResult> DeleteCategory(Guid categoryId);
        Task<CategoryViewModel> GetCategoryById(Guid categoryId);
        Task<PageResult<CategoryViewModel>> GetCategories(CategorySearchQuery query);
        Task<ResponseResult> UpdateStatus(UpdateStatusViewModel model);

    }
}
