using System.ComponentModel.DataAnnotations;

namespace WebAppCoreMVCCodeFirst._24._03._2023_22.Models
{
    public class Student
    {

        [Key]
        public int StudentdsID { get; set; }
        public string StudentdsNo { get; set; }
        public string StudentdsName { get; set; }
        public string StudentdsSurname { get; set; }
        public string EMail { get; set; }
        // 1. Kutucuğa yazacağın sayıyı (1, 2 vb.) bu tutacak.
        public int DepartmentID { get; set; }

        // 2. Veritabanı bağlantısını (Foreign Key) koparmamak için bu satır da kalacak.
        public Department Department { get; set; }


    }
}
