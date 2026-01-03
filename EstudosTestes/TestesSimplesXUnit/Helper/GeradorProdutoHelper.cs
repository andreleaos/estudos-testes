using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarrinhoCompra;

namespace TestesSimplesXUnit.Helper
{
    public static class GeradorProdutoHelper
    {
        public static Produto CriarProdutoValido()
        {
            var produto = new Produto();
            produto.Id = 1;
            produto.Nome = "Mouse Gamer";
            produto.Preco = 59.90;
            produto.DataCadastro = new DateTime(2026, 1, 2);

            return produto;
        }
    }
}
