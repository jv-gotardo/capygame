
using UnityEngine;

public class GerenciadorMoeda : MonoBehaviour
{
    public static GerenciadorMoeda Instancia { get; private set; }

    [Header("Saldo")]
    public int saldoAtual = 0;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }


    public void AdicionarMoedas(int quantidade)
    {
        saldoAtual += quantidade;

        HUDJogo hud = FindObjectOfType<HUDJogo>();

        if (hud != null)
            hud.AtualizarSaldo(saldoAtual);
    }

}
