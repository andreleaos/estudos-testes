using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarrinhoCompra
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public double Preco { get; set; }
        public DateTime DataCadastro { get; set; }

        public Produto() { }

        public Produto(int id, string nome, double preco, DateTime dataCadastro)
        {
            this.Id = id;
            this.Nome = nome;
            this.Preco = preco;
            this.DataCadastro = dataCadastro;
        }

        public bool Validar()
        {
            if (Id == 0 || string.IsNullOrEmpty(Nome) || Preco <= 0)
            {
                return false;
            }

            return true;
        }
        
        public void Validacao()
        {
            if (string.IsNullOrEmpty(Nome))
                throw new ProdutoException("Nome do produto precisa ser informado");
        }
    }
}
