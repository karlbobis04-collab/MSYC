using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class GalleryDetail
    {
        public int Id { get; set; }
        public string Photo { get; set; }
        public int GalleryId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
