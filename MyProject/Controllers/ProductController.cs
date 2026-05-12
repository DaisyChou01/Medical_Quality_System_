using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Models;

namespace MyProject.Controllers
{
    [Permission(Role = "Admin")]
    public class ProductController(MyProjectContext context) : BaseController
    {
        private readonly MyProjectContext _context = context;
        
        public IActionResult Index()
        {
            var productList = _context.Products.ToList();
            return View(productList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product model, IFormFile file)
        {
            //1.把上傳檔案的檔名回寫到ViewModel
            model.Image = file.FileName;

            //2.圖片存檔
            //建立上傳檔案存檔的路徑(在wwwroot\bookload下)
            var filePath = Path.Combine(this.wwwrootPath + "\\bookloads", file.FileName);

            //存檔
            //建立FileStream,提供參數1.要存檔的檔案路徑 2.處裡檔案的方式=>建立檔案
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                //將file內的二進位資料提供給fileStream,讓他去存檔
                file.CopyTo(stream);
            }


            //3.資料存DB
            _context.Products.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int? id)
        {
            var model = _context.Products.FirstOrDefault(x => x.Pid == id);

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(Product model, IFormFile file)
        {
            //如果file是null,代表沿用舊圖(舊圖檔名在View的隱藏欄位,會帶回來)
            //不是null,就代表要更新圖片(1.改model的檔案名稱 2.重新上傳檔案)

            if (file != null)
            {
                //有改圖,才需要存檔

                //1.把上傳檔案的檔名回寫到ViewModel
                model.Image = file.FileName;

                //2.圖片存檔
                //建立上傳檔案存檔的路徑(在wwwroot\bookload下)
                var filePath = Path.Combine(this.wwwrootPath + "\\bookloads", file.FileName);

                //存檔
                //建立FileStream,提供參數1.要存檔的檔案路徑 2.處裡檔案的方式=>建立檔案
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    //將file內的二進位資料提供給fileStream,讓他去存檔
                    file.CopyTo(stream);
                }
            }


            //3.資料存DB
            _context.Update(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            var model = _context.Products.FirstOrDefault(x => x.Pid == id);
            _context.Products.Remove(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult ShopList()
        {
            var shopList = _context.Carts
                          .Include(x=>x.PidNavigation)
                          .Include(x=>x.Member)
                          .OrderBy(m=>m.Memberid)
                          .ToList();
            return View(shopList);
        }
    }
}
