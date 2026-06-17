using Calculadora_IMC_WEB.Services;
namespace TesteIMC_MSTeste;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void CalcularIMC()
    {
        var servico = new ImcCalculatorService();
        double peso = 50.0;
        double altura = 1.60;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.AreEqual(19.53, resultado.Imc);
    }
    
    [TestMethod]
    public void ObterClassificacao()
    {
        var servico = new ImcCalculatorService();
        double imcTeste = 27.5;

        string classificacao = servico.ObterClassificacao(imcTeste);
        Assert.AreEqual("Sobrepeso", classificacao);
    }
}
