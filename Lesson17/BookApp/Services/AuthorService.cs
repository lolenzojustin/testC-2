using BookApp.Entities;
using BookApp.Models.Authors;
using BookApp.Repositories;
using BookApp.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Services
{
    public class AuthorService : IAuthorService
    {

        private readonly IGenericRepository<Author, Guid> _authorRepository;
        private readonly IUnitOfWork _unitOfWork;
        public AuthorService(
            IGenericRepository<Author, Guid> authorRepository,
            IUnitOfWork unitOfWork)
        {
            _authorRepository = authorRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task Create(CreateAuthorViewModel model)
        {
            var author = new Author { Name = model.Name, Id = new Guid() };

            _authorRepository.Create(author);
            await _unitOfWork.SaveChange();
        }

        public async Task Update(UpdateAuthorViewModel model)
        {

            var author = await _authorRepository.FindById(model.Id);
            if (author == null)
            {
                throw new Exception($"The author with id {model.Id} is not found");
            }
            author.Name = model.Name;
            _authorRepository.Update(author);
            await _unitOfWork.SaveChange();
        }

        public async Task Delete(Guid id)
        {
            var author = await _authorRepository.FindById(id);
            if (author == null)
            {
                throw new Exception($"The author with id {id} is not found");
            }
            _authorRepository.Delete(author);
            await _unitOfWork.SaveChange();
        }

        public async Task<List<AuthorViewModel>> GetAll()
        {
            var authors = _authorRepository.FindAll();
            var authorViewModels = authors.Select(s => new AuthorViewModel { Name = s.Name, Id = s.Id });
            return await authorViewModels.ToListAsync();

        }

        public async Task<List<AuthorViewModel>> GetAllAuthorAndBooks()
        {
            var authors = _authorRepository.FindAll(null, s => s.Books)
                .Select(a => new AuthorViewModel
                {
                    Id = a.Id,
                    Name = a.Name,
                    Books = a.Books.Select(b => b.Name).ToList()
                });
            return await authors.ToListAsync();

        }

        public async Task<AuthorViewModel> GetById(Guid id)
        {
            var author = await _authorRepository.FindById(id);
            if (author == null)
            {
                throw new Exception("Author not found");
            }

            var result = new AuthorViewModel()
            {
                Id = author.Id,
                Name = author.Name,
            };
            return result;
        }
    }
}
