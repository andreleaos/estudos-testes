namespace TestesSimplesXUnit
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            // Arrange
            var msgRecebida = "Teste Simples";

            // Act
            string msgEsperada = "Teste Simples";

            //Assert
            Assert.Equal(msgEsperada, msgRecebida);
        }
    }
}