using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class User
    {
        
            public int Id { get; set; }
            public int UserID { get; set; }
            public string Username { get; set; } = null!;
            public string PasswordHash { get; set; } = null!;

            public ObservableCollectionListSource<UserRole> UserRoles { get; set; } = new();
        

    }
}

