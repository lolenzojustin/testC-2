using BookApp.Entities;
using BookApp.Models;
using BookApp.Models.Books;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookApp.Repositories;
using BookApp.UnitOfWork;

namespace BookApp.Services
{
    public class BookService : IBookService
    {
        private readonly IGenericRepository<Book, Guid> _bookRepository;
        private readonly IGenericRepository<Author, Guid> _authorRepository;
        private readonly IUnitOfWork _unitOfWork;
        public BookService(
            DemoDbContext context,
            IGenericRepository<Book, Guid> bookRepository,
            IUnitOfWork unitOfWork,
            IGenericRepository<Author, Guid> authorRepository)
        {
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
            _authorRepository = authorRepository;
        }

        public async Task Add(CreateBookViewModel model)
        {
            var book = new Book();
            book.AuthorId = model.AuthorId;
            book.Name = model.Name;
            book.Id = new Guid();
            _bookRepository.Create(book);
            await _unitOfWork.SaveChange();
        }

        public async Task<List<BookViewModel>> GetAll()
        {
            var books = _bookRepository.FindAll(null, s => s.Author)
                        .Select(b => new BookViewModel
                        {
                            Id = b.Id,
                            Name = b.Name,
                            AuthorId = b.AuthorId,
                            AuthorName = b.Author.Name
                        });
            var result = await books.ToListAsync();
            return result;
        }

        public async Task<List<BookViewModel>> GetAll1()
        {
            var books = _bookRepository.FindAll();
            var authors = _authorRepository.FindAll();
            //select * from book as b inner join author as a on ...
            var bookViewModels = from b in books
                                 join a in authors
                                 on b.AuthorId equals a.Id
                                 select new BookViewModel
                                 {
                                     Id = b.Id,
                                     Name = b.Name,
                                     AuthorId = b.AuthorId,
                                     AuthorName = a.Name
                                 };
            var result = await bookViewModels.ToListAsync();
            return result;

        }
        public async Task<Pagination<BookViewModel>> GetPagination(BookSearchQuery query)
        {
            var page = new Pagination<BookViewModel>();
            var books = _bookRepository.FindAll(null, s => s.Author)
                        .Select(b => new BookViewModel
                        {
                            Id = b.Id,
                            Name = b.Name,
                            AuthorId = b.AuthorId,
                            AuthorName = b.Author.Name
                        });
            if (!string.IsNullOrEmpty(query.Keyword))
            {
                books = books.Where(s => s.Name.Equals(query.Keyword)
                || s.AuthorName.Equals(query.Keyword));
            }

            if (query.AuthorId.HasValue)
            {
                books = books.Where(s => s.AuthorId == query.AuthorId.Value);
            }

            page.Total = await books.CountAsync();
            page.Data = await books.Skip(query.SkipNo).Take(query.PageSize).ToListAsync();
            return page;
        }

        public async Task<BookViewModel> GetById(Guid id)
        {
            var query = _bookRepository.FindAll(null, s => s.Author);
            var book = await query.FirstOrDefaultAsync(s => s.Id == id);
            if (book == null)
            {
                throw new Exception("Book not found");
            }

            var result = new BookViewModel()
            {
                Id = book.Id,
                Name = book.Name,
                AuthorName = book.Author.Name,
                AuthorId = book.AuthorId
            };
            return result;
        }

        public async Task Update(UpdateBookViewModel model)
        {
            var book = await _bookRepository.FindById(model.Id);
            if (book == null)
            {
                throw new Exception("Book not found");
            }
            book.Name = model.Name;
            book.AuthorId = model.AuthorId;
            _bookRepository.Update(book);
            await _unitOfWork.SaveChange();
        }

        public async Task Delete(Guid id)
        {
            var book = await _bookRepository.FindById(id);
            if (book == null)
            {
                throw new Exception("Book not found");
            }

            _bookRepository.Delete(book);
            await _unitOfWork.SaveChange();
        }

    }
}
