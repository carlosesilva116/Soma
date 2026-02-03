namespace SomaTest
{
    public class SomaTests
    {
        [Fact(DisplayName = "Dados numeros validos, quando ha soma, retorna resultado.")]
        //GXT: Given When Then
        //Dado um cenário específico, quando uma ação é executada, então um resultado esperado deve ocorrer.
        public void DadosNumerosValidos_QuandoSoma_RetornaResultado()
        {
            // Arrange 
            int primeiroNumero = 5;
            int segundoNumero = 10;
            int resultadoEsperado = 15;

            // Act
            int resultadoAtual = Soma.Soma.Calculo(primeiroNumero, segundoNumero);

            // Assert
            Assert.Equal(resultadoEsperado, resultadoAtual);

        }
    }
}
