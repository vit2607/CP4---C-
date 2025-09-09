using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP4_FIAP.Models
{
    public class RM98667_Produto
    {
        [Key]
        public int idProduto { get; set; }
        public string nmProduto { get; set; }
        public decimal preco { get; set; }
    }
}
