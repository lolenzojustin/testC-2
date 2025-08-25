using DemoApp.Domain.Abstractions;
using DemoApp.Domain.Entities;
using DemoApp.Domain.Exceptions;
using DemoApp.Domain.Models.Commons;
using DemoApp.Domain.Models.Reviews;
using DemoApp.Domain.Models.Users;
using Microsoft.Extensions.Logging;

namespace Demo.Application.Services
{
    public class ReviewService
    {
        private readonly IGenericRepository<Review, Guid> _reviewRepository;
        private readonly IUnitOfWork _unitOfWork;
        private  readonly  ILogger<ReviewService> _logger;
        public ReviewService(
            IGenericRepository<Review, Guid> reviewRepository,
            IUnitOfWork unitOfWork, ILogger<ReviewService> logger)
        {
            _reviewRepository = reviewRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseResult> CreateReview(CreateReviewViewModel model, UserProfileModel currentUser)
        {
            var review = new Review()
            {
                ReviewerName = currentUser.UserName,
                Content = model.Content,
                Rating = model.Rating,
                CreatedBy = currentUser.UserId,
                CreatedDate = DateTime.Now,
                ProductId = model.ProductId,
            };
            try
            {
                _reviewRepository.Add(review);
                await _unitOfWork.SaveChangesAsync();
                return ResponseResult.Success("Create review successfully");
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message, e);
                throw new BadRequestException("something went wrong");
            }

        }
    }
}
