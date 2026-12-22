using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using ThanNgocHuan_2023606980_De2.Models;

namespace ThanNgocHuan_2023606980_De2.Controllers
{
    public class TruongHocController : ApiController
    {
        TruongHocContext db = new TruongHocContext();

        [HttpGet]
        [Route("api/th/ds")]
        public List<sinhvien> DanhsachSV()
        {
            return db.sinhviens.ToList();
        }

        [HttpPost]
        [Route("api/th/themsv")]
        public bool Themsinhvien([FromBody] sinhvien sinhvien)
        {
            try
            {
                db.sinhviens.Add(sinhvien);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [HttpDelete]
        [Route("api/th/xoasv")]
        public bool Xoasinhvien(int masv)
        {
            sinhvien sv = db.sinhviens.SingleOrDefault(x => x.masv == masv);
            if (sv != null)
            {
                db.sinhviens.Remove(sv);
                db.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
