using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public class Article
    {
        public int Id { get; set; }
        public int Prix { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }

        public string UserId { get; set; }

        public int Quantite { get; set; }
    }
}
