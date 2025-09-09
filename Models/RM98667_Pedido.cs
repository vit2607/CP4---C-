using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP4_FIAP.Models
{
    public class RM98667_Pedido
    {
        [Key]
        public int idPedido { get; set; }
        public DateTime dataPedido { get; set; }
        public decimal valorTotal { get; set; }
    }
}
