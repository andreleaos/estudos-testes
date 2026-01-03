using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarrinhoCompra;
using TestesSimplesXUnit.Helper;

namespace TestesSimplesXUnit
{
    public class ProdutoTest
    {
        [Fact]
        public void DeveValidarACriacaoDeUmProdutoValido()
        {
            // Arrange
            var produto = GeradorProdutoHelper.CriarProdutoValido();
 
            // Act
            string nomeProdutoEsperado = "Mouse Gamer";
            DateTime dataCadastroEsperada = new DateTime(2026, 1, 2);

            // Assert
            Assert.Equal(nomeProdutoEsperado, produto.Nome);
            Assert.Equal(dataCadastroEsperada, produto.DataCadastro);
        }

        [Fact]
        public void DeveValidarProdutoInvalidoNulo()
        {
            Produto produto = null;

            Assert.Null(produto);
        }

        [Fact]
        public void DeveValidarSeOIdDoProdutoEhValido()
        {
            // Arrange
            var produto = GeradorProdutoHelper.CriarProdutoValido();

            // Act
            var produtoEhValido = produto.Validar();

            // Assert
            Assert.True(produtoEhValido);
        }

        [Fact]
        public void DeveValidarSeOIdDoProdutoNaoEhValido()
        {
            // Arrange
            var produto = GeradorProdutoHelper.CriarProdutoValido();
            produto.Id = 0;

            // Act
            var produtoEhValido = produto.Validar();

            // Assert
            Assert.False(produtoEhValido);
        }

        [Fact]
        public void DeveValidarSeNomeDoProdutoForValido()
        {
            // Arrange
            var produto = GeradorProdutoHelper.CriarProdutoValido();

            // Act
            var produtoEhValido = produto.Validar();

            // Assert
            Assert.True(produtoEhValido);
        }

        [Fact]
        public void DeveValidarSeNomeDoProdutoForInvalido()
        {
            // Arrange
            var produto = GeradorProdutoHelper.CriarProdutoValido();
            produto.Nome = string.Empty;

            // Act
            var produtoEhValido = produto.Validar();

            // Assert
            Assert.False(produtoEhValido);
        }

        [Fact]
        public void DeveValidarSePrecoDoProdutoForValido()
        {
            // Arrange
            var produto = GeradorProdutoHelper.CriarProdutoValido();

            // Act
            var produtoEhValido = produto.Validar();

            // Assert
            Assert.True(produtoEhValido);
        }

        [Fact]
        public void DeveValidarSePrecoDoProdutoForInvalido()
        {
            // Arrange
            var produto = GeradorProdutoHelper.CriarProdutoValido();
            produto.Preco = 0.0;

            // Act
            var produtoEhValido = produto.Validar();

            // Assert
            Assert.False(produtoEhValido);
        }

        [Fact]
        public void DeveLancarUmaExcecaqQuandoNomedoProdutoForVazio()
        {
            // Arrange
            var produto = GeradorProdutoHelper.CriarProdutoValido();
            produto.Nome = string.Empty;

            // Act
            var exception = Assert.Throws<ProdutoException>(() => produto.Validacao());
            var msgExcecaoObtida = exception.Message;
            var msgExcecaoEsperada = "Nome do produto precisa ser informado";

            // Assert
            Assert.Equal(msgExcecaoEsperada, msgExcecaoObtida);
        }
    }
}
