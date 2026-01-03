using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calculos;

namespace TestesSimplesXUnit
{
    public class CalculadoraTest
    {
        private Calculadora calc = new Calculadora();

        [Fact]
        public void DeveEfetuarASomaDedoisValoresDeModoValido() 
        {
            // Arrange
            int a = 6;
            int b = 3;

            // Act
            var somaObtida = calc.Soma(a, b);
            var somaEsperada = 9;

            //Asserts
            Assert.Equal(somaEsperada, somaObtida);
        }

        [Fact]
        public void DeveEfetuarASomaDedoisValoresDeModoInvalido()
        {
            // Arrange
            int a = 6;
            int b = 3;

            // Act
            var somaObtida = calc.Soma(a, b);
            var somaEsperada = 8;

            //Asserts
            Assert.NotEqual(somaEsperada, somaObtida);
        }

        [Fact]
        public void DeveEfetuarASubtracaoDedoisValoresDeModoValido()
        {
            // Arrange
            int a = 6;
            int b = 3;

            // Act
            var subtObtida = calc.Subtracao(a, b);
            var subtEsperada = 3;

            //Asserts
            Assert.Equal(subtEsperada, subtObtida);
        }

        [Fact]
        public void DeveEfetuarASubtracaoDedoisValoresDeModoInvalido()
        {
            // Arrange
            int a = 6;
            int b = 3;

            // Act
            var subtObtida = calc.Subtracao(a, b);
            var subtEsperada = 5;

            //Asserts
            Assert.NotEqual(subtEsperada, subtObtida);
        }

        [Fact]
        public void DeveEfetuarAMutiplicacaoDedoisValoresDeModoValido()
        {
            // Arrange
            int a = 6;
            int b = 3;

            // Act
            var subtObtida = calc.Multiplicacao(a, b);
            var subtEsperada = 18;

            //Asserts
            Assert.Equal(subtEsperada, subtObtida);
        }

        [Fact]
        public void DeveEfetuarAMultiplicacaoDedoisValoresDeModoInvalido()
        {
            // Arrange
            int a = 6;
            int b = 3;

            // Act
            var subtObtida = calc.Subtracao(a, b);
            var subtEsperada = 19;

            //Asserts
            Assert.NotEqual(subtEsperada, subtObtida);
        }

        [Fact]
        public void DeveEfetuarADivisaoDedoisValoresDeModoValido()
        {
            // Arrange
            int a = 6;
            int b = 3;

            // Act
            var resultObtida = calc.Divisao(a, b);
            var resultEsperada = 2;

            //Asserts
            Assert.Equal(resultEsperada, resultObtida);
        }

        [Fact]
        public void DeveEfetuarADivisaoDedoisValoresDeModoInvalido()
        {
            // Arrange
            int a = 6;
            int b = 3;

            // Act
            var resultEsperada = calc.Divisao(a, b);
            var resultObtida = 5;

            //Asserts
            Assert.NotEqual(resultEsperada, resultObtida);

        }

    }
}
