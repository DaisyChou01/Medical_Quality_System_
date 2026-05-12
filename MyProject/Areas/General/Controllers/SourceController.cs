using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Controllers;
using MyProject.Models;

namespace MyProject.Areas.General.Controllers
{
    [Area("General")]
    public class SourceController(MyProjectContext context) : BaseController
    {
        private readonly MyProjectContext _context = context;
        public IActionResult Index()
        {
            var model = _context.Products.ToList();
            return View(model);
        }

        [HttpPost]
        [IsLogin]
        public IActionResult AddToCart(int pid, int amount)
        {
            
            
            //登入就拿使者資訊跟畫面送回來的訊息組成cart
            Cart newCart = new Cart() { Pid = pid, Amount = amount, Memberid = this.User.Empid};

            //根據使用者ID與產品ID,取回購物車資訊
            Cart oldCart = _context.Carts.FirstOrDefault(x => x.Pid == pid && x.Memberid == this.User.Empid);

            if (oldCart == null)
            {
                //1.還沒加入,新增一筆資料
                _context.Carts.Add(newCart);
            }
            else
            {
                //2.有加入購物車了,拿回DB那筆資料,去疊加商品數量
                oldCart.Amount += amount;
            }

            _context.SaveChanges();

            return RedirectToAction("Index", "Source");
            //return View();
        }

        [IsLogin]
        public IActionResult Cart()
        {
            //查回登入使用者(this.user.id)的購物車資訊
            //搭配Include取回關聯的產品資料表內容
            var model = _context.Carts.Where(x => x.Memberid == this.User.Empid).Include(x => x.PidNavigation).ToList();
            return View(model);
        }

        public IActionResult ChangeAmount(int id, int amount)
        {

            //取得要變更數量的購物車商品
            var cart = _context.Carts.FirstOrDefault(x => x.Pid == id);

            //進行數量累加(+1 或 -1)
            cart.Amount += amount;

            //累計完數量為0的時候,該購物車商品應該要變成刪除
            if (cart.Amount == 0)
            {
                _context.Carts.Remove(cart);
            }

            _context.SaveChanges();

            //送回購物車頁面,重新讀取DB資料
            return RedirectToAction("Cart");
        }

        public IActionResult DeleteCart(int id)
        {
            //取得要刪除的購物車商品
            var cart = _context.Carts.FirstOrDefault(x => x.Pid == id);
            //刪掉
            _context.Carts.Remove(cart);
            _context.SaveChanges();

            //送回購物車頁面,重新讀取DB資料
            return RedirectToAction("Cart");

        }
    }
}
