using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Compilation;
using System.Web.Http;

namespace WebApiService1.Controllers
{
    public class TestController : ApiController
    {
         static List<String> Colors = new List<String>()
        { 
            "Red","Green","Blue","Orange","Purple"
        };

        public  IEnumerable<String> GetColors()
        {
            return Colors;
        }
        public string Get(int id)
        {
            return Colors[id];
        }
        public void Post([FromBody]string Color)
        {
            Colors.Add(Color);
        }
        public void Put(int id,[FromBody]string Color)
        {
            Colors[id] = Color;
        }
        public void Delete(int id)
        {
            Colors.RemoveAt(id);
        }

    }
}
