using DemoApp.Api.Controllers.Base;
using DemoApp.Api.Filters;
using DemoApp.Domain.Abstractions.ApplicationServices;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Images;
using DemoApp.Domain.Utility;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Api.Controllers.Management
{

    public class AdminImageController : AuthorizeController
    {
        private readonly IImageService _imageService;
        public AdminImageController(IImageService imageService)
        {
            _imageService = imageService;
        }

        [Permission(CommonConstants.Permissions.ADD_IMAGE_PERMISSION)]
        [HttpPost]
        [Route("upload-images")]
        public async Task<ResponseResult> UploadImages([FromForm] UploadImageViewModel model)
        {
            var result = await _imageService.UploadImages(model);
            return result;
        }

        [Permission(CommonConstants.Permissions.UPDATE_IMAGE_PERMISSION)]
        [HttpPut]
        [Route("update-image")]
        public async Task<ResponseResult> UpdateImage([FromBody] UpdateImageViewModel model)
        {
            var result = await _imageService.UpdateImage(model);
            return result;
        }

        [Permission(CommonConstants.Permissions.DELETE_IMAGE_PERMISSION)]
        [HttpDelete]
        [Route("delete-image")]
        public async Task<ResponseResult> DeleteImage(Guid imageId)
        {
            var result = await _imageService.DeleteImage(imageId);
            return result;
        }
    }
}
