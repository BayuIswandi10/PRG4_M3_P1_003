using System.ComponentModel.DataAnnotations;

namespace PRG4_M3_P1_003.Models
{
    public class Anggota
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Nama Wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
        [RegularExpression("^[a-zA-Z ]*$", ErrorMessage = "Nama hanya boleh berisi huruf.")]
        public string? nama { get; set; }

        [Required(ErrorMessage = "No Wajib diisi.")]
        [MaxLength(13, ErrorMessage = "No Telp maksimal 13 karakter")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "No Telp hanya boleh berisi Angka.")]
        public string? no { get; set; }

        [Required(ErrorMessage = "Umur Wajib diisi.")]
        [MaxLength(3, ErrorMessage = "Umur maksimal 3 karakter")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Umur hanya boleh berisi Angka.")]
        public string? umur { get; set; }

        [Required(ErrorMessage = "Nama Wajib diisi.")]
        public string? alamat { get; set; }
    }
}
