using DA_Coffee.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA_Coffee.BUS
{
    // Nơi này chứa mọi dịch vụ liên quan đến danh mục món uống
    public class CategoryService
    {
        private Model1 model = new Model1();

        // Lấy tất cả danh mục món uống
        public List<DanhMuc> GetAllCategories()
        {
            return model.DanhMucs.ToList();
        }
    }
}
