using UnityEngine;
using TMPro;

public class LojaMoedas : MonoBehaviour
{
    [Header("Saldo")]
    public TextMeshProUGUI textoSaldo;

    [Header("Status das moedas")]
    // Ordem: Limão, Lima, Laranja, Tomate, Cebola
    public TextMeshProUGUI[] textosStatus = new TextMeshProUGUI[5];

    private readonly int[] custos =
    {
        0, 5000, 8000, 12000, 20000
    };

    private readonly string[] nomes =
    {
        "Limão", "Lima", "Laranja", "Tomate", "Cebola"
    };

    public void AtualizarLoja()    
    {        
        Debug.Log("ATUALIZANDO LOJA!");
        
        if (GerenciadorMoeda.Instancia == null)
            return;

        GerenciadorMoeda gerenciador = GerenciadorMoeda.Instancia;

        if (textoSaldo != null)
            textoSaldo.text = gerenciador.saldoAtual.ToString("N0");

        int nivel = gerenciador.nivelMoedaDesbloqueado;

        for (int i = 0; i < textosStatus.Length; i++)
        {
            if (textosStatus[i] == null)
                continue;

            if (i <= nivel)
            {
                textosStatus[i].text = "DESBLOQUEADA";
            }
            else
            {
                textosStatus[i].text =
                    $"BLOQUEADA — {custos[i]:N0} moedas";
            }
        }
    }
}