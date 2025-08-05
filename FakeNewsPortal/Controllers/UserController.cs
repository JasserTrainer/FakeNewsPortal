using FakeNewsPortal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using static System.Net.Mime.MediaTypeNames;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;
using Newtonsoft.Json.Linq;

namespace FakeNewsPortal.Controllers
{
    public class UserController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DataSicenceContext _dataSicenceContext;
        public readonly IWebHostEnvironment _webHostEnvironment;

        public UserController(ILogger<HomeController> logger,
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
            int session = (int)HttpContext.Session.GetInt32("UserId");
            if(session != 0)
            {
            var category = _dataSicenceContext.Category.ToList();
            var classification = _dataSicenceContext.Classofocation.ToList();
            var news = _dataSicenceContext.News.ToList();
            var users = _dataSicenceContext.User.ToList();

            ViewBag.category = category;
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
                int count = newDTOs.Count() >= 1 ? 1 : newDTOs.Count();
                return View(Tuple.Create(newDTOs.Take(count), newDTOs.Skip(count), category));
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Category()
        {
            ViewData["Page"] = "Category";
            int session = (int)HttpContext.Session.GetInt32("UserId");
            if (session != 0)
            {
                return View(_dataSicenceContext.Category.ToList());
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        public IActionResult GetNewsByCategory(int id)
        {
            ViewData["Page"] = "Category";
            int session = (int)HttpContext.Session.GetInt32("UserId");
            if (session != 0)
            {
                var category = _dataSicenceContext.Category.Where(x => x.CategoryId == id).ToList();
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
            return RedirectToAction("Index", "Home");
        }
        public IActionResult NewsById(int id = 1)
        {
            ViewData["Page"] = "Category";
            int session = (int)HttpContext.Session.GetInt32("UserId");
            if (session != 0)
            {
                var category = _dataSicenceContext.Category.ToList();
            var classification = _dataSicenceContext.Classofocation.ToList();
            var news = _dataSicenceContext.News.Where(x => x.NewsId == id).ToList();
            var users = _dataSicenceContext.User.ToList();

            ViewBag.category = category;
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
                var comme = _dataSicenceContext.Comments.Where(x => x.NewsId == id).ToList();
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
            return View(newDTOs.ElementAt(0));
        }
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public IActionResult InsertComments(int newsId,string comment)
        {

            Comments comments = new Comments();
            comments.NewsId = newsId;
            comments.Comment = comment;
            comments.UserId = HttpContext.Session.GetInt32("UserId"); 
            comments.Date = DateTime.Now;
            _dataSicenceContext.Add(comments);
            _dataSicenceContext.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult InsertNewNews()
        {
            ViewData["Page"] = "InsertNewNews";
            //return View(_dataSicenceContext.Category.ToList());
            int session = (int)HttpContext.Session.GetInt32("UserId");
            if (session != 0)
            {
                return View(_dataSicenceContext.Category.ToList());
            }
            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public async Task<IActionResult> InsertNewNews(int categoryId,IFormFile image, 
             string title
            ,string descripton)
        {
            News breakingNews = new News(); 
            breakingNews.CategoryId = categoryId;
            breakingNews.Title = title;
            breakingNews.Description = descripton;
            breakingNews.PostedAt = DateTime.Now;
            breakingNews.ClassificationId = null;
            breakingNews.UserId = HttpContext.Session.GetInt32("UserId");
            if (image != null)
            {
                String wRootPath = _webHostEnvironment.WebRootPath;
                String fileName = Guid.NewGuid().ToString() + "_" + image.FileName;
                var path1 = Path.Combine(wRootPath + "/uploads", fileName);

                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await image.CopyToAsync(filestream);
                }
              breakingNews.Image = fileName;

            }
            _dataSicenceContext.Add(breakingNews);
            await _dataSicenceContext.SaveChangesAsync();
            return RedirectToAction("Classified");
        }
        [HttpPost]
        public IActionResult Subscribe(string email)
        {
            Subscriber subscriber = new Subscriber();
            subscriber.Email = email;
            subscriber.StartingAt = DateTime.Now;

            _dataSicenceContext.Add(subscriber);
            _dataSicenceContext.SaveChanges();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Classified()
        {
            int session = (int)HttpContext.Session.GetInt32("UserId");
            if (session != 0)
            {
                var newId = _dataSicenceContext.News.OrderByDescending(x => x.NewsId).First().NewsId;
                var news = _dataSicenceContext.News.Where(x => x.NewsId == newId).SingleOrDefault();
                if (news != null)
                {
                    string url = $"https://api.uclassify.com/v1/AhmadGoNews/News/classify?readkey=Gpxk4kf5ww1s&text={news.Title}";

                    using (HttpClient client = new HttpClient())
                    {
                        // Making the HTTP request
                        HttpResponseMessage response = await client.GetAsync(url);

                        if (response.IsSuccessStatusCode)
                        {
                            // Reading and parsing the response
                            string responseBody = await response.Content.ReadAsStringAsync();
                            var obj = JsonConvert.DeserializeObject<Response>(responseBody);
                            //JObject jsonObject = JObject.Parse(obj);
                            double fk = Math.Round(obj.FakeNews * 100);
                            double tr = Math.Round(obj.TrueNews * 100);
                            double un = Math.Round(obj.UnSpecific * 100);
                            double largestValue = Math.Max(Math.Max(fk, tr), un);
                            if (largestValue == fk)
                            {
                                news.ClassificationId = 1;
                            }
                            else if (largestValue == tr)
                            {
                                news.ClassificationId = 3;
                            }
                            else
                            {
                                news.ClassificationId = 2;
                            }
                            _dataSicenceContext.Update(news);
                            _dataSicenceContext.SaveChanges();
                            return RedirectToAction("Index");
                        }
                    }
                   
                }
                else
                {
                    return NotFound();
                }
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult ClassifiedLocal(int newId)
        {
            int session = (int)HttpContext.Session.GetInt32("UserId");
            if (session != 0)
            {
             var news = _dataSicenceContext.News.Where(x=>x.NewsId == newId).SingleOrDefault();
            if(news != null)
            {
                   double percen = 0.0;
                   var fake = _dataSicenceContext.FakeNewSet.Where(x=> x.News.Contains(news.Title) ).ToList();
                   var fake1 = _dataSicenceContext.FakeNewSet.Where(x => x.News.Equals(news.Title)).ToList();
                   var fake2 = _dataSicenceContext.FakeNewSet.Where(x => x.News.StartsWith(news.Title)).ToList();
                   var fake3 = _dataSicenceContext.FakeNewSet.Where(x => x.News.EndsWith(news.Title) ).ToList();
                   var fake4 = _dataSicenceContext.FakeNewSet.Where(x => x.News.Equals(news.Title,StringComparison.OrdinalIgnoreCase) ).ToList();

                    if(fake.Count > 500)
                    {
                        percen += 10;
                    }
                    if(fake1.Count > 500)
                    {
                        percen += 30;
                    }
                    if (fake2.Count > 500)
                    {
                        percen += 20;
                    }
                    if (fake3.Count > 500)
                    {
                        percen += 20;
                    }
                    if (fake4.Count > 500)
                    {
                        percen += 20;
                    }

                    if(percen < 50)
                    {
                        news.ClassificationId = 2;
                    }
                    else
                    {
                        news.ClassificationId = 1;
                    }
                    _dataSicenceContext.Update(news);
                    _dataSicenceContext.SaveChanges();
                    return RedirectToAction("Index");
                }
            else
            {
                    return NotFound();  
            }
            _dataSicenceContext.Update(news);
            _dataSicenceContext.SaveChanges();
            return RedirectToAction("Index");
            }
            return RedirectToAction("Index", "Home");
        }

    }
}
