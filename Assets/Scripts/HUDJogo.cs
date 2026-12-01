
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

    [Header("Gerenciador")]
    private GeradorMoedas geradorMoedas;

    private void Start()
    {
        if (GerenciadorMoeda.Instancia == null)
        {
            Debug.LogError("GerenciadorMoeda não encontrado!");
            return;
        }

        if (geradorMoedas == null)
            geradorMoedas = FindObjectOfType<GeradorMoedas>();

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
        if (geradorMoedas == null)
            geradorMoedas = FindObjectOfType<GeradorMoedas>();

        if (iconeMoeda == null)
            return;

        int nivel = Mathf.Clamp(
            geradorMoedas.nivelMoedaDesbloqueado,
            0,
            4
        );

        if (iconesMoedas[nivel] != null)
            iconeMoeda.sprite = iconesMoedas[nivel];
    }
}
