using System.ComponentModel.DataAnnotations;

namespace WMS.Models;
public class Users
{
        [Key]
        public Guid Userid { get; set; }
        public string Usercode { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Passwordhash { get; set; }
        public string Role { get; set; }
        public Guid? Departmentid { get; set; }
        public bool? Isactive { get; set; }
        public DateTime? Lastloginat { get; set; }
        public DateTime? Createdat { get; set; }
        public DateTime? Updatedat { get; set; }
}
