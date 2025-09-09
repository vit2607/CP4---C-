using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP4_FIAP.Models
{
    public class RM98667_Fornecedor
    {
        [Key]
        public int idFornecedor { get; set; } // PK
        public string nrCEP { get; set; }
        public string dsEndereco { get; set; }
        public string Estado { get; set; }
        public string Cidade { get; set; }
    }
}
