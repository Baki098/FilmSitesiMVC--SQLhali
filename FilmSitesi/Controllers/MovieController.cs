using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using FilmSitesi.Models;



namespace FilmSitesi.Controllers
{
    
    public class MovieController : Controller
    {
        public static List<Movie> movies = new List<Movie>();
      

        public MovieController()
        {   
            if(!movies.Any())
            {
                movies.Add(new Movie{Id=1,Ad="yüzüklerin efendisi",Yil="1999",Foto="/img/yüzük.jpg"});
                movies.Add(new Movie{Id=2,Ad="Hızlı ve öfkeli",Yil="2005",Foto="/img/hizliveÖfkeli.jpg"});
                movies.Add(new Movie{Id=3,Ad="Çok film haraketler bunlar",Yil="2011",Foto="/img/cokfilmHaraketler.jpg"});
                movies.Add(new Movie{Id=4,Ad="Çığlık",Yil="2019",Foto="/img/ciglik.jpg"});
            }
            
        }

        public IActionResult Index()
        {
            //movies.Clear();//
            return View(movies);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Movie movie)
        {
            var id =movies.Count()+1;
            movie.Id=id;
            movie.Foto="img/ornek.jpg";
            movies.Add(movie);
            return RedirectToAction("Index","Movie");
        }

        public IActionResult Delete(int id)
        {
            
            var movie=movies.FirstOrDefault(x=>x.Id==id);
            if (movie != null)
            {
              movies.Remove(movie);

              TempData["mesaj"]="Seçilen Film/filmler silindi";  
            }
            else
            {
                TempData["mesaj"]="İşlem Başarısız";
            }
            

            return RedirectToAction("Index","Movie");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}