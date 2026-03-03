using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanHang.Data
{
    public  class HangSanXuat
    {
        public int ID { get; set; }
        public String TenHangSanXuat { get; set; } = null!;

        public virtual ObservableCollectionListSource<SanPham> SanPham { get; } = new();
    }
}
