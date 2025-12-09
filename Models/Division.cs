using System;
using System.Collections.Generic;

#nullable disable

namespace MYSC.Models
{
    public class Division
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public string Photo { get; set; }
        public string FacebookUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string LinkedinUrl { get; set; }
        public string YoutubeURL { get; set; }
        public string InstagramUrl { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Tell { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<DivisionDetail> sliders { get; set; }
    }
}
