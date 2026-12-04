using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciadorMoeda : MonoBehaviour
{
    public static GerenciadorMoeda Instancia { get; private set; }

    private const string CHAVE_SALDO = "SaldoGlobal";
    private const string CHAVE_NIVEL = "NivelMoedaDesbloqueado";

    [Header("Saldo")]
    public int saldoAtual { get; private set; }

    [Header("Progressão")]
    public int nivelMoedaDesbloqueado { get; private set; }

    // Ordem: Lima, Laranja, Tomate, Cebola
    private readonly int[] custosDesbloqueio =
    {
        5000, 8000, 12000, 20000
    };

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        saldoAtual = PlayerPrefs.GetInt(CHAVE_SALDO, 0);
        nivelMoedaDesbloqueado = PlayerPrefs.GetInt(CHAVE_NIVEL, 0);

        nivelMoedaDesbloqueado = Mathf.Clamp(
            nivelMoedaDesbloqueado, 0, 4
        );
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        AtualizarHUD();
    }

    public void AdicionarMoedas(int quantidade)
    {
        if (quantidade <= 0)
            return;

        saldoAtual += quantidade;

        VerificarDesbloqueios();

        SalvarDados();
        AtualizarHUD();

        Debug.Log(
            $"Saldo: {saldoAtual} | " +
            $"Nível desbloqueado: {nivelMoedaDesbloqueado}"
        );
    }

    private void VerificarDesbloqueios()
    {
        while (nivelMoedaDesbloqueado < 4)
        {
            int custo = custosDesbloqueio[nivelMoedaDesbloqueado];

            if (saldoAtual < custo)
                break;

            saldoAtual -= custo;
            nivelMoedaDesbloqueado++;

            Debug.Log(
                $"Moeda desbloqueada! Nível: {nivelMoedaDesbloqueado}"
            );
        }
    }

    public bool GastarMoedas(int quantidade)
    {
        if (quantidade <= 0 || saldoAtual < quantidade)
            return false;

        saldoAtual -= quantidade;

        SalvarDados();
        AtualizarHUD();

        return true;
    }

    public int ObterCustoProximaMoeda()
    {
        if (nivelMoedaDesbloqueado >= 4)
            return 0;

        return custosDesbloqueio[nivelMoedaDesbloqueado];
    }

    private void SalvarDados()
    {
        PlayerPrefs.SetInt(CHAVE_SALDO, saldoAtual);
        PlayerPrefs.SetInt(CHAVE_NIVEL, nivelMoedaDesbloqueado);
        PlayerPrefs.Save();
    }

    private void AtualizarHUD()
    {
        HUDJogo hud = FindObjectOfType<HUDJogo>();

        if (hud != null)
        {
            hud.AtualizarSaldo(saldoAtual);
            hud.AtualizarIconeMoeda();
        }
    }
}