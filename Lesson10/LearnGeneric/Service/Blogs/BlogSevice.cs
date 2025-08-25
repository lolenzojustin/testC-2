using LearnGeneric.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnGeneric.Service.Blogs
{
    public class BlogService : BaseService<CreateBlogViewModel, UpdateBlogViewModel, Blog, string>
    {
        private List<Blog> blogs;
        public override void Add(CreateBlogViewModel model)
        {
            throw new NotImplementedException();
        }
        public override List<Blog> Search(string keyWord)
        {
            throw new NotImplementedException();
        }
        public override void Update(UpdateBlogViewModel model)
        {
            throw new NotImplementedException();
        }
        public override void Delete(string id)
        {
            throw new NotImplementedException();
        }
        private Blog ValidateBlog(string id)
        {
            var blog = blogs.FirstOrDefault(s => s.Id == id);
            if (blog != null)
            {
                return blog;
            }
            else
            {
                throw new Exception($"Blog with id {id} is not found");
            }
        }
    }
}
