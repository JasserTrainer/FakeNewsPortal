using FakeNewsPortal.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FakeNewsPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DataSicenceContext _dataSicenceContext;
        public readonly IWebHostEnvironment _webHostEnvironment;

        public HomeController(ILogger<HomeController> logger,
             IWebHostEnvironment hostEnvironment
            , DataSicenceContext context)
        {
            _logger = logger;
            _dataSicenceContext = context;
            _webHostEnvironment = hostEnvironment;
        }

        public IActionResult Index()
        {
            ViewData["Page"] = "Index";
            var category = _dataSicenceContext.Category.ToList();
            var classification=_dataSicenceContext.Classofocation.ToList();
            var news=_dataSicenceContext.News.ToList(); 
            var users =_dataSicenceContext.User.ToList();
            var innerJoin = from n in news
                            join c in classification
                            on n.ClassificationId equals c.ClassificationId
                            join cat in category on n.CategoryId equals cat.CategoryId
                            join u in users on n.UserId equals u.UserId
                            select new NewsVM
                            {
                                User=u,
                                Category=cat,
                                Classofocation=c,
                                News=n

                            };
            List<NewDTO> newDTOs = new List<NewDTO>();
            foreach (var item in innerJoin)
            {
                NewDTO obj = new NewDTO();
                obj.News = item;
                var comme= _dataSicenceContext.Comments.Where(x=>x.NewsId==item.News.NewsId).ToList();
                var usr  = _dataSicenceContext.User.ToList();
                var commentJoin = from u in usr
                                  join c in comme
                                  on u.UserId equals c.UserId
                                  select new CommentsDTO
                                  {
                                      Comments=c,
                                      User=u
                                  };
                obj.Comments = commentJoin;
                newDTOs.Add(obj);
            }
            int count = newDTOs.Count()>=1?1: newDTOs.Count();
            return View(Tuple.Create(newDTOs.Take(count), newDTOs.Skip(count), category));
        }

        public IActionResult Category()
        {
            ViewData["Page"] = "Category";
            return View(_dataSicenceContext.Category.ToList());
        }

        public IActionResult GetNewsByCategory(int id)
        {
            var category = _dataSicenceContext.Category.Where(x=>x.CategoryId==id).ToList();
            var classification = _dataSicenceContext.Classofocation.ToList();
            var news = _dataSicenceContext.News.ToList();
            var users = _dataSicenceContext.User.ToList();
            var innerJoin = from n in news
                            join c in classification
                            on n.ClassificationId equals c.ClassificationId
                            join cat in category on n.CategoryId equals cat.CategoryId
                            join u in users on n.UserId equals u.UserId
                            select new NewsVM
                            {
                                User = u,
                                Category = cat,
                                Classofocation = c,
                                News = n

                            };
            List<NewDTO> newDTOs = new List<NewDTO>();
            foreach (var item in innerJoin)
            {
                NewDTO obj = new NewDTO();
                obj.News = item;
                var comme = _dataSicenceContext.Comments.Where(x => x.NewsId == item.News.NewsId).ToList();
                var usr = _dataSicenceContext.User.ToList();
                var commentJoin = from u in usr
                                  join c in comme
                                  on u.UserId equals c.UserId
                                  select new CommentsDTO
                                  {
                                      Comments = c,
                                      User = u
                                  };
                obj.Comments = commentJoin;
                newDTOs.Add(obj);
            }
            ViewBag.CategoryName = category.FirstOrDefault().Name;
            return View(Tuple.Create(newDTOs, category));
        }
        public IActionResult NewsById(int id)
        {
            return RedirectToAction("Login");
        }
        public IActionResult Login()
        {
            ViewData["Page"] = "Login";
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email,string password)
        {
            var client = _dataSicenceContext.User.Where(x => x.Email == email
            && x.Password == password).SingleOrDefault();
            if(client != null)
            {
                HttpContext.Session.SetInt32("UserId", client.UserId);
                return RedirectToAction("Index", "User");
            }
            return Login();  
        }

        public IActionResult Register()
        {
            ViewData["Page"] = "Login";
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(string email, string password,string fullName
            ,string phone,IFormFile image,DateTime date)
        {
            User user = new User();
            user.Email = email;
            user.Password = password;
            user.FullName = fullName;
            user.PhoneNumber = phone;
            user.DateofBirth = date;
            if (image != null)
            {
                String wRootPath = _webHostEnvironment.WebRootPath;
                String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                var path1 = Path.Combine(wRootPath + "/uploads", fileName);

                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await image.CopyToAsync(filestream);
                }
                user.ProfileImage = fileName;

            }
            else
            {
                user.ProfileImage = "/uploads/profile";
            }
            _dataSicenceContext.Add(user);
            await _dataSicenceContext.SaveChangesAsync(); 
            return RedirectToAction("Login");
        }

    }
}
