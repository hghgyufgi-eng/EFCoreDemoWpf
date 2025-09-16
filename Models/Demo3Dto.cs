using System;

namespace EFCoreDemoWpf.Models
{
    public class Demo3Dto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Age { get; set; }
        public string Email { get; set; }
        public DateTime CreateAt { get; set; }=DateTime.Now;
    }
}