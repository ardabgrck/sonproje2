using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sonproje.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public string? Ad { get; set; }
        public string? Yazar { get; set; }
        public int sayfaSayisi { get; set; }
        public Kategori? Kategori { get; set; }
    }
}