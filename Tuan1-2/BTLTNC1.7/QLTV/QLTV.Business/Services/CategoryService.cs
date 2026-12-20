using System.Collections.Generic;
using System.Linq;
using QLTV.DataAccess.Entities;
using QLTV.DataAccess.Repositories;

namespace QLTV.Business.Services
{
    public interface ICategoryService
    {
        List<Category> GetAll();
        void Add(Category category);
        void Update(Category category);
        void Delete(string categoryId);
    }

    /// <summary>Quan ly loai sach / nganh dao tao.</summary>
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork uow;

        public CategoryService(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public List<Category> GetAll()
        {
            return uow.Categories.Query().OrderBy(c => c.CategoryId).ToList();
        }

        public void Add(Category category)
        {
            Validate(category);
            if (uow.Categories.Find(category.CategoryId) != null)
                throw new BusinessException("Mã loại đã tồn tại.", "CategoryId");

            uow.Categories.Add(category);
            uow.SaveChanges();
        }

        public void Update(Category category)
        {
            Validate(category);
            Category old = uow.Categories.Find(category.CategoryId);
            if (old == null) throw new BusinessException("Không tìm thấy loại sách cần sửa.", "CategoryId");

            old.Description = category.Description;
            uow.Categories.Update(old);
            uow.SaveChanges();
        }

        public void Delete(string categoryId)
        {
            Category old = uow.Categories.Find(categoryId);
            if (old == null) throw new BusinessException("Không tìm thấy loại sách cần xóa.", "CategoryId");
            if (uow.Books.Query().Any(b => b.CategoryId == categoryId))
                throw new BusinessException("Không thể xóa: loại này đang có đầu sách.");

            uow.Categories.Remove(old);
            uow.SaveChanges();
        }

        private static void Validate(Category c)
        {
            if (c == null) throw new BusinessException("Chưa có thông tin loại sách.");
            c.CategoryId = (c.CategoryId ?? "").Trim().ToUpper();
            c.Description = (c.Description ?? "").Trim();
            if (c.CategoryId.Length == 0 || c.CategoryId.Length > 10)
                throw new BusinessException("Mã loại không được trống và tối đa 10 ký tự.", "CategoryId");
            if (c.Description.Length == 0)
                throw new BusinessException("Mô tả không được để trống.", "Description");
        }
    }
}
