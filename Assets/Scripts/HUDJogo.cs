
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HUDJogo : MonoBehaviour
{
    [Header("Referências")]
    public TextMeshProUGUI textoSaldo;
    public Image iconeMoeda;

    [Header("Ícones das moedas")]
    // Ordem: Limão, Lima, Laranja, Tomate, Cebola
    public Sprite[] iconesMoedas = new Sprite[5];

    private void Start()
    {
        if (GerenciadorMoeda.Instancia == null)
        {
            Debug.LogError("GerenciadorMoeda não encontrado!");
            return;
        }

        AtualizarSaldo(GerenciadorMoeda.Instancia.saldoAtual);
        AtualizarIconeMoeda();
    }

    public void AtualizarSaldo(int saldo)
    {
        if (textoSaldo != null)
            textoSaldo.text = saldo.ToString("N0");
    }

    public void AtualizarIconeMoeda()
    {
        if (GerenciadorMoeda.Instancia == null || iconeMoeda == null)
            return;

        int nivel = GerenciadorMoeda.Instancia.nivelMoedaDesbloqueado;

        if (iconesMoedas != null &&
            nivel >= 0 &&
            nivel < iconesMoedas.Length &&
            iconesMoedas[nivel] != null)
        {
            iconeMoeda.sprite = iconesMoedas[nivel];
        }
    }
}
