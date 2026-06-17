using Xunit;
using Calculadora_IMC_WEB.Services;

namespace Teste_IMC_xUnit;

public class UnitTest1
{
    [Fact]
    public void CalcularIMC()
    {
        //ARRANGE (Criar)
        var servico = new ImcCalculatorService();
        double peso = 50.0;
        double altura = 1.60;

        //ACT (Testar)
        var resultado = servico.CalcularImc(peso, altura);

        //ASSERT (Verificar)
        Assert.Equal(19.53, resultado.Imc);
        if (19.53 == resultado.Imc)
        {
            Console.WriteLine("=================================================");
            Console.WriteLine($"O valor esperado era 19.53, o resultado foi {resultado.Imc}");
            Console.WriteLine("=================================================");
        }
        else
        {
            Console.WriteLine("=================================================");
            Console.WriteLine($"O valor está errado! O certo era {resultado.Imc}");
            Console.WriteLine("=================================================");
        }
    }

    [Fact]
    public void ObterClassificacao()
    {
        var servico = new ImcCalculatorService();
        
        double imcTeste = 27.5;
        
        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.Equal("Sobrepeso", classificacao);
        
    }
}


