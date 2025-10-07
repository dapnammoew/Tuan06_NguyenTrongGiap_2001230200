using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Tuan06_NguyenTrongGiap_2001230200.Models;

namespace Tuan06_NguyenTrongGiap_2001230200.ViewModels
{
    public class SanPham_Loai_ViewModel
    {
        public List<SanPham> sanPhams { get; set; }
        public List<Loai> loais { get; set; }
    }
}