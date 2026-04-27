using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class Role
    {
        public int Id { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; } = null!;

        public virtual ObservableCollectionListSource<UserRole> UserRoles { get; set; } = new();
    }

}
