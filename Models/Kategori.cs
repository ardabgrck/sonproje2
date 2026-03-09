using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace sonproje.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı boş bırakılamaz")]
        [StringLength(50)]
        [Display(Name = "Kategori Adı")]
        public string? Ad { get; set; }

        [StringLength(200)]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime? OlusturmaTarihi { get; set; }

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? GuncellemeTarihi { get; set; }

        [Display(Name = "Aktif Mi?")]
        public bool AktifMi { get; set; } = true;

        public List<Kitap>? Kitaplar { get; set; }
    }
}