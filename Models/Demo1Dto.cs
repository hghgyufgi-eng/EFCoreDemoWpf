using System;

namespace EFCoreDemoWpf.Models
{
    public class Demo1Dto
    {
        public string Name { get; set; }
        public string Pasword { get; set; }
        public int? Age { get; set; }
        public string Email { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;//创建时间
    }
}