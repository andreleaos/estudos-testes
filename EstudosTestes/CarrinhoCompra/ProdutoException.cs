using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarrinhoCompra
{
    public class ProdutoException : Exception
    {
        public ProdutoException(string message) : base(message) 
        { }

    }
}
